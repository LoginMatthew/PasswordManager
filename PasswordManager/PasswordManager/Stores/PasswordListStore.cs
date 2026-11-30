using PasswordManager.Data.Utilities;
using PasswordManager.Domain.DataAccess.Password;
using PasswordManager.Domain.Models;
using PasswordManager.ViewModels;

namespace PasswordManager.Stores
{
    public sealed class PasswordListStore : ViewModelBase
    {
        private readonly PasswordDao passwordDao;
        private readonly SettingDataStore _settings;
        private readonly IRandomGenerator _random;

        public PasswordListStore(PasswordDao passwordDao, SettingDataStore settings, IRandomGenerator random)
        {
            this.passwordDao = passwordDao;
            this._settings = settings;
            this._random = random;
        }

        private IEnumerable<PasswordModel> passwords = [];
        public event Action<PasswordModel>? PasswordAdded;
        public event Action<PasswordModel>? PasswordUpdatedAction;
        public event Action<int>? PasswordDeletedAction;
        public event Action<List<PasswordModel>>? PasswordSearch;
        public event Action? PasswordsLoaded;

        public SettingDataStore SettingDataStore => _settings;

        public IEnumerable<PasswordModel> Passwords
        {
            get => passwords;
            private set
            {
                passwords = value;
                OnPropertyChanged(nameof(Passwords));
            }
        }



        public async Task Load()
        {
            await GetAllItem();
            PasswordsLoaded?.Invoke();
        }

        public async Task<bool> AddedPassword(PasswordModel item)
        {
            await _settings.Operations.WaitAsync();

            try
            {
                var entries = await passwordDao.GetAllItem(_settings.Setting);

                if (HasDuplicate(entries, item))
                    return false;

                var setting = _settings.Setting;

                if (setting.UsesLegacyEncryption && string.IsNullOrEmpty(setting.SourceSettingDataModel.SymetricKey))
                {
                    string? key = setting.SourceSettingDataModel.SymetricKey;
                    setting.SourceSettingDataModel.SymetricKey = _random.GenerateLetters(16);

                    try
                    {
                        await _settings.UpdateSetting(setting);
                    }
                    catch
                    {
                        setting.SourceSettingDataModel.SymetricKey = key;
                        throw;
                    }
                }
                await passwordDao.AddItem(item, setting);
                await Reload();
                PasswordAdded?.Invoke(item);

                return true;
            }
            finally
            {
                _settings.Operations.Release();
            }
        }

        public Task SearchPassword(List<PasswordModel> searchItems)
        {
            Passwords = searchItems.OrderBy(entry => entry.Id).ToList();
            PasswordSearch?.Invoke(searchItems);

            return Task.CompletedTask;
        }

        public async Task GetAllItem()
        {
            await _settings.Operations.WaitAsync();

            try
            {
                await Reload();
            }
            finally
            {
                _settings.Operations.Release();
            }
        }

        public async Task<bool> UpdatePassword(PasswordModel item)
        {
            await _settings.Operations.WaitAsync();

            try
            {
                var entries = (await passwordDao.GetAllItem(_settings.Setting)).ToList();

                if (HasDuplicate(entries, item))
                    return false;

                item.CreationDate = entries.Single(entry => entry.Id == item.Id).CreationDate;
                await passwordDao.UpdatedItem(item, _settings.Setting);
                Passwords = Passwords.Select(entry => entry.Id == item.Id ? item : entry).ToList();
                PasswordUpdatedAction?.Invoke(item);

                return true;
            }
            finally
            {
                _settings.Operations.Release();
            }
        }

        public async Task DeletePassword(int id)
        {
            await _settings.Operations.WaitAsync();

            try
            {
                await passwordDao.DeletedItem(id, _settings.Setting);
                Passwords = Passwords.Where(entry => entry.Id != id).ToList();
                PasswordDeletedAction?.Invoke(id);
            }
            finally
            {
                _settings.Operations.Release();
            }
        }

        private async Task Reload()
        {
            var setting = _settings.Setting;
            var entries = (await passwordDao.GetAllItem(setting)).OrderBy(entry => entry.Id).ToList();

            if (setting.UsesLegacyEncryption)
            {
                foreach (var entry in entries)
                    entry.Password = await passwordDao.GetReversePassword(entry.Password, setting);
            }
            Passwords = entries;
        }

        private static bool HasDuplicate(IEnumerable<PasswordModel> entries, PasswordModel candidate)
            => entries.Any(entry => entry.Id != candidate.Id && entry.Site == candidate.Site && entry.Email == candidate.Email);
    }
}
