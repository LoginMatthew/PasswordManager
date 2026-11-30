using PasswordManager.Data.Constants;
using PasswordManager.Data.Services.Encryption;
using PasswordManager.Domain.Models;
using System.IO;
using System.IO.Compression;
using System.Text.Json;

namespace PasswordManager.Data.Services
{
    public sealed class ZIPService : IZIPService
    {
        private const string SettingsEntry = "Setting/Setting.json";
        private const string DataFolder = "Pwd Files";

        private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        private readonly PasswordStorage _storage;
        private readonly IFileJSONService<SettingModel> _settings;

        public ZIPService(PasswordStorage storage, IFileJSONService<SettingModel> settings)
        {
            this._storage = storage;
            this._settings = settings;
        }

        public async Task<bool> CompressDataFile(string selectedFolder, SettingModel setting)
        {
            await _storage.EnsureExists(setting);
            string source = PasswordStorage.GetPath(setting);
            string name = $"{GlobalConstant.FileZipName}-{DateTime.Now:yyyy.MM.dd.HH.mm.ss}-{Guid.NewGuid():N}.zip";
            await AtomicFile.Write(Path.Combine(selectedFolder, name), async stream =>
            {
                using var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
                await AddFile(archive, SettingsEntry, Path.Combine(GlobalConstant.SettingFolderName, GlobalConstant.SettingFileName));
                await AddFile(archive, DataFolder + "/" + Path.GetFileName(source), source);
            });

            return true;
        }

        public async Task<ArchiveImportResult> DeCompressData(string filePath, SettingModel current, string? password = null)
        {
            using var archive = ZipFile.OpenRead(filePath);

            if (archive.Entries.Count != 2)
                throw new InvalidDataException("Unexpected files in the archive.");

            var entry = FindEntry(archive, SettingsEntry);

            if (entry.Length > 64 * 1024)
                throw new InvalidDataException("The settings entry is too large.");

            SettingModel imported;
            using (var input = entry.Open())
            {
                var models = await JsonSerializer.DeserializeAsync<List<SettingModel>>(input, _jsonOptions);

                if (models?.Count != 1 || models[0] is null)
                    throw new InvalidDataException("Invalid archive settings.");

                imported = models[0];
            }
            PasswordStorage.ValidateSettings(imported);

            if (current.MasterPassword is not null && imported.MasterPassword is null)
                throw new InvalidDataException("A protected profile requires a protected archive.");

            var source = imported.SourceSettingDataModel;
            var dataEntry = FindEntry(archive, DataFolder + "/" + source.GetFileNameWithExtention());
            // Validate the backup with its own key while the current vault stays unlocked.
            using var backupSession = new VaultSession();

            if (imported.MasterPassword is { } protection)
            {
                if (string.IsNullOrEmpty(password))
                    return ArchiveImportResult.PasswordRequired;

                if (!await Task.Run(() => backupSession.Unlock(password, protection)))
                    return ArchiveImportResult.WrongPassword;
            }

            source.FolderPath = DataFolder;
            source.StorageRevision = Guid.NewGuid().ToString("N");
            string nextPath = PasswordStorage.GetPath(imported);

            try
            {
                using (var input = dataEntry.Open())
                    await AtomicFile.Write(nextPath, stream => input.CopyToAsync(stream));

                await _storage.ValidateRestoredArchive(imported, backupSession);

                await _settings.WriteOutADataRow(GlobalConstant.SettingFolderName, GlobalConstant.SettingFileName, imported, true);
            }
            catch
            {
                File.Delete(nextPath);
                throw;
            }

            return ArchiveImportResult.Restored;
        }

        private static ZipArchiveEntry FindEntry(ZipArchive archive, string name)
            => archive.Entries.SingleOrDefault(entry => entry.FullName.Replace('\\', '/') == name)
                ?? throw new InvalidDataException("A required archive entry is missing.");

        private static async Task AddFile(ZipArchive archive, string entryName, string path)
        {
            using var input = File.OpenRead(path);
            using var output = archive.CreateEntry(entryName, CompressionLevel.Optimal).Open();
            await input.CopyToAsync(output);
        }
    }
}
