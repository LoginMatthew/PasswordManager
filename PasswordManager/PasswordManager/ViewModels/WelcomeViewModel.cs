using PasswordManager.Commands;
using PasswordManager.Constants;
using PasswordManager.Data.Services;
using PasswordManager.Data.Services.Encryption;
using PasswordManager.Localization;
using PasswordManager.Services;
using PasswordManager.Stores;


namespace PasswordManager.ViewModels
{
    public sealed class WelcomeViewModel : ViewModelBase
    {
        private readonly SettingDataStore _settings;
        private readonly Language _words;
        private bool _ready;
        private bool _unlocking;
        private string? _messageKey;

        public bool RequiresPassword => _ready && _settings.Setting.MasterPassword is not null;
        public bool CanStart => _ready && !_unlocking;
        public StartCommand ShowDashBoardViewCommand { get; }

        public bool IsUnlocking
        {
            get => _unlocking;
            set
            {
                _unlocking = value;
                OnPropertyChanged(nameof(CanStart));
                OnPropertyChanged(nameof(StartLabel));
            }
        }

        public string? MessageKey
        {
            get => _messageKey;
            set
            {
                _messageKey = value;
                OnPropertyChanged(nameof(MessageKey));
                OnPropertyChanged(nameof(Message));
                OnPropertyChanged(nameof(StartLabel));
            }
        }

        public string Message => MessageKey is null ? "" : _words[MessageKey];
        public string StartLabel
        {
            get
            {
                if (!_ready && MessageKey is null)
                    return _words["Loading"];
                if (IsUnlocking)
                    return _words["Unlocking"];

                return _words[RequiresPassword ? "Unlock" : "Start"];
            }
        }

        public WelcomeViewModel(SettingDataStore settings, VaultSession vault, PasswordStorage storage, INavigationService navigation, Language words)
        {
            this._settings = settings;
            this._words = words;
            ShowDashBoardViewCommand = new StartCommand(this, settings, vault, storage, navigation);
        }

        public async Task Initialize()
        {
            _ready = false;
            MessageKey = null;
            OnPropertyChanged(nameof(CanStart));
            OnPropertyChanged(nameof(RequiresPassword));

            try
            {
                await _settings.Load();
                AppTheme.Apply(_settings.Setting.Theme);
                _words.Select(_settings.Setting.Language);
                _ready = true;
            }
            catch (Exception)
            {
                MessageKey = "SettingsLoadFailed";
            }
            finally
            {
                OnPropertyChanged(nameof(RequiresPassword));
                OnPropertyChanged(nameof(StartLabel));
                OnPropertyChanged(nameof(CanStart));
            }
        }
    }
}
