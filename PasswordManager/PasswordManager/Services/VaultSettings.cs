using PasswordManager.Data.Services;
using PasswordManager.Data.Services.Encryption;
using PasswordManager.Domain.Models;
using PasswordManager.Localization;
using PasswordManager.Stores;
using System.Globalization;
using System.Security.Cryptography;

namespace PasswordManager.Services
{
    internal sealed class VaultSettingsChange
    {
        public string? FileName { get; }
        public string Format { get; }
        public bool UseDefaultName { get; }
        public bool UseLegacyEncryption { get; }
        public string? LegacyEncryption { get; }
        public bool UseCustomKey { get; }
        public string? CustomKey { get; }
        public bool UseMasterPassword { get; }
        public string Theme { get; }
        public string LanguageCode { get; }
        public string CurrentPassword { get; }
        public string NewPassword { get; }
        public string PasswordConfirmation { get; }

        public VaultSettingsChange(
            string? fileName,
            string format,
            bool useDefaultName,
            bool useLegacyEncryption,
            string? legacyEncryption,
            bool useCustomKey,
            string? customKey,
            bool useMasterPassword,
            string theme,
            string languageCode,
            string currentPassword,
            string newPassword,
            string passwordConfirmation)
        {
            FileName = fileName;
            Format = format;
            UseDefaultName = useDefaultName;
            UseLegacyEncryption = useLegacyEncryption;
            LegacyEncryption = legacyEncryption;
            UseCustomKey = useCustomKey;
            CustomKey = customKey;
            UseMasterPassword = useMasterPassword;
            Theme = theme;
            LanguageCode = languageCode;
            CurrentPassword = currentPassword;
            NewPassword = newPassword;
            PasswordConfirmation = passwordConfirmation;
        }
    }

    internal sealed class VaultSettingsResult
    {
        public string MessageKey { get; }
        public SettingModel? Saved { get; }

        public VaultSettingsResult(string messageKey, SettingModel? saved = null)
        {
            MessageKey = messageKey;
            Saved = saved;
        }
    }

    internal sealed class VaultSettings
    {
        private const int MinimumMasterPasswordLength = 8;

        private readonly SettingDataStore _settings;
        private readonly VaultSession _vault;

        public VaultSettings(SettingDataStore settings, VaultSession vault)
        {
            this._settings = settings;
            this._vault = vault;
        }

        public async Task<VaultSettingsResult> Apply(VaultSettingsChange change)
        {
            byte[]? nextKey = null;
            await _settings.Operations.WaitAsync();

            try
            {
                var previous = _settings.Setting;
                var source = previous.SourceSettingDataModel;
                var protection = previous.MasterPassword;
                bool changingPassword = change.UseMasterPassword &&
                    (protection is null || change.NewPassword.Length > 0 || change.PasswordConfirmation.Length > 0);
                bool useLegacy = !change.UseMasterPassword && change.UseLegacyEncryption;
                string fileName = change.UseDefaultName ? "plainPasswords" : change.FileName?.Trim() ?? "";
                string? legacyType = useLegacy ? change.LegacyEncryption : null;
                string? legacyKey = useLegacy && previous.UsesLegacyEncryption ? source.SymetricKey : null;

                if (!PasswordStorage.IsValidFileName(fileName) || !_settings.FileTypeList.Contains(change.Format))
                {
                    return new("InvalidFileSettings");
                }

                if (useLegacy && (legacyType is null || !_settings.EncyptionDataList.Contains(legacyType)))
                {
                    return new("SelectLegacyEncryption");
                }

                if (useLegacy && change.UseCustomKey)
                {
                    legacyKey = change.CustomKey?.ToUpperInvariant();

                    if (legacyKey is null || legacyKey.Length != 16 || legacyKey.Any(letter => letter is < 'A' or > 'Z'))
                    {
                        return new("InvalidLegacyKey");
                    }
                }

                if (changingPassword && (string.IsNullOrWhiteSpace(change.NewPassword) ||
                    new StringInfo(change.NewPassword).LengthInTextElements < MinimumMasterPasswordLength))
                {
                    return new("MasterPasswordLength");
                }

                if (changingPassword && change.NewPassword != change.PasswordConfirmation)
                {
                    return new("MasterPasswordMismatch");
                }

                if (protection is not null && (!change.UseMasterPassword || changingPassword) &&
                    (change.CurrentPassword.Length == 0 || !await Task.Run(() => _vault.Unlock(change.CurrentPassword, protection))))
                {
                    return new("WrongCurrentPassword");
                }

                if (changingPassword)
                {
                    (protection, nextKey) = await Task.Run(() => VaultSession.Create(change.NewPassword));
                }
                else if (!change.UseMasterPassword)
                {
                    protection = null;
                }

                var next = new SettingModel(new SettingDataModel
                {
                    FileName = fileName,
                    SelectedFileType = change.Format,
                    FolderPath = source.FolderPath,
                    SelectedEncryptionType = legacyType,
                    SymetricKey = legacyKey
                })
                {
                    MasterPassword = protection,
                    UseEncryption = change.UseMasterPassword || useLegacy,
                    UseEmbeddedDefaultDataSetting = change.UseDefaultName,
                    Theme = change.Theme,
                    Language = Language.Normalize(change.LanguageCode)
                };

                bool removed = await _settings.Apply(next, nextKey);

                return new(removed ? "SettingsSaved" : "PreviousFileRemains", next);
            }
            finally
            {
                if (nextKey is not null)
                {
                    CryptographicOperations.ZeroMemory(nextKey);
                }

                _settings.Operations.Release();
            }
        }
    }
}
