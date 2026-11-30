using PasswordManager.Data.Services;
using PasswordManager.Domain.DataAccess.Setting;
using PasswordManager.Domain.Models;
using System.Collections.ObjectModel;

namespace PasswordManager.Stores
{
    public sealed class SettingDataStore
    {
        private readonly SettingDao _settings;
        private readonly VaultMigration _migration;

        public SettingDataStore(
            ObservableCollection<string> encryptionTypes,
            ObservableCollection<string> fileTypes,
            ObservableCollection<string> themes,
            SettingModel initialSetting,
            SettingDao settings,
            VaultMigration migration)
        {
            EncyptionDataList = encryptionTypes;
            FileTypeList = fileTypes;
            Themes = themes;
            Setting = initialSetting;
            this._settings = settings;
            this._migration = migration;
        }
        public SettingModel Setting { get; private set; }
        public ObservableCollection<string> FileTypeList { get; }
        public ObservableCollection<string> Themes { get; }
        public ObservableCollection<string> EncyptionDataList { get; }
        internal SemaphoreSlim Operations { get; } = new(1, 1);

        public async Task Load() => Setting = await _settings.GetSetting(Setting);

        public async Task UpdateSetting(SettingModel item) => Setting = await _settings.AddSetting(item);

        public async Task<bool> CompressData(string folder)
        {
            await Operations.WaitAsync();

            try
            {
                await UpdateSetting(Setting);

                return await _settings.CompressData(Setting, folder);
            }
            finally
            {
                Operations.Release();
            }
        }

        public async Task<ArchiveImportResult> DeCompressData(string archive, string? password = null)
        {
            await Operations.WaitAsync();

            try
            {
                return await _settings.DeCompressData(archive, Setting, password);
            }
            finally
            {
                Operations.Release();
            }
        }

        internal async Task<bool> Apply(SettingModel next, byte[]? nextKey)
        {
            bool removedPreviousFile = await _migration.Save(Setting, next, nextKey);
            Setting = next;

            return removedPreviousFile;
        }
    }
}
