using PasswordManager.Data.Services.Encryption;
using PasswordManager.Domain.DataAccess.Password;
using PasswordManager.Domain.DataAccess.Setting;
using PasswordManager.Domain.Models;
using System.IO;

namespace PasswordManager.Data.Services
{
    public sealed class VaultMigration
    {
        private readonly SettingDao _settings;
        private readonly PasswordDao _passwords;
        private readonly VaultSession _vault;

        public VaultMigration(SettingDao settings, PasswordDao passwords, VaultSession vault)
        {
            this._settings = settings;
            this._passwords = passwords;
            this._vault = vault;
        }

        public async Task<bool> Save(SettingModel previous, SettingModel next, byte[]? nextKey)
        {
            var oldSource = previous.SourceSettingDataModel;
            var newSource = next.SourceSettingDataModel;

            if (string.Equals(newSource.FileName, oldSource.FileName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(newSource.SelectedFileType, oldSource.SelectedFileType, StringComparison.OrdinalIgnoreCase))
            {
                newSource.FileName = oldSource.FileName;
                newSource.StorageRevision = oldSource.StorageRevision;
            }

            string previousPath = PasswordStorage.GetPath(previous);
            string nextPath = PasswordStorage.GetPath(next);
            bool samePath = string.Equals(Path.GetFullPath(previousPath), Path.GetFullPath(nextPath),
                StringComparison.OrdinalIgnoreCase);

            if (samePath && !EncryptionChanged(previous, next))
            {
                await _settings.AddSetting(next);

                return true;
            }

            if (samePath || File.Exists(nextPath))
            {
                newSource.StorageRevision = Guid.NewGuid().ToString("N");
                nextPath = PasswordStorage.GetPath(next);
            }

            // The active file and key remain available until the new settings are committed.
            try
            {
                if (nextKey is not null)
                {
                    _vault.Prepare(next.MasterPassword!, nextKey);
                }

                var entries = (await _passwords.GetAllItem(previous)).ToList();
                await _passwords.ChangeDataDueToChangedOfSetting(entries, next, previous);
                await _settings.AddSetting(next);
            }
            catch
            {
                _vault.CancelTransition();
                TryDelete(nextPath);
                throw;
            }

            if (nextKey is not null)
            {
                _vault.CommitTransition();
            }
            else if (next.MasterPassword is null)
            {
                _vault.Dispose();
            }

            if (string.Equals(oldSource.SelectedFileType, "SQLite", StringComparison.OrdinalIgnoreCase) &&
                newSource.SelectedFileType.ToLowerInvariant() is "json" or "txt")
            {
                if (!SqlitePasswordStorage.TryClearRetiredDatabase(previousPath))
                {
                    return false;
                }

                // The migration is complete even if an open handle prevents removal of the empty file.
                TryDelete(previousPath);

                return true;
            }

            return TryDelete(previousPath);
        }

        private static bool EncryptionChanged(SettingModel previous, SettingModel next)
        {
            var oldSource = previous.SourceSettingDataModel;
            var newSource = next.SourceSettingDataModel;

            return next.UseEncryption != previous.UseEncryption ||
                !ReferenceEquals(next.MasterPassword, previous.MasterPassword) ||
                next.UsesLegacyEncryption && (newSource.SelectedEncryptionType != oldSource.SelectedEncryptionType ||
                    newSource.SymetricKey != oldSource.SymetricKey);
        }

        private static bool TryDelete(string path)
        {
            try
            {
                File.Delete(path);

                return true;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
