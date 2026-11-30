using PasswordManager.Data.Services;
using PasswordManager.Data.Services.Encryption;
using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.ViewModels;

namespace PasswordManager.Commands
{
    public sealed class StartCommand : AsyncCommandBase
    {
        private readonly WelcomeViewModel _viewModel;
        private readonly SettingDataStore _settings;
        private readonly VaultSession _vault;
        private readonly PasswordStorage _storage;
        private readonly INavigationService _navigation;

        public StartCommand(
            WelcomeViewModel viewModel,
            SettingDataStore settings,
            VaultSession vault,
            PasswordStorage storage,
            INavigationService navigation)
        {
            this._viewModel = viewModel;
            this._settings = settings;
            this._vault = vault;
            this._storage = storage;
            this._navigation = navigation;
        }

        public override bool CanExecute(object? parameter)
            => _viewModel.CanStart && base.CanExecute(parameter!);

        public override async Task ExecuteAsync(object? parameter)
        {
            if (!_viewModel.CanStart)
                return;

            _viewModel.IsUnlocking = true;
            _viewModel.MessageKey = null;

            try
            {
                if (_settings.Setting.MasterPassword is { } protection)
                {
                    string password = parameter as string ?? "";

                    if (password.Length == 0)
                    {
                        _viewModel.MessageKey = "EnterMasterPassword";

                        return;
                    }

                    if (!await Task.Run(() => _vault.Unlock(password, protection)))
                    {
                        _viewModel.MessageKey = "WrongMasterPassword";

                        return;
                    }

                    // Check the encrypted data is readable before exposing the rest of the application.
                    await _storage.Read(_settings.Setting);
                }

                _navigation.Navigate();
            }
            catch (Exception)
            {
                _vault.Dispose();
                _viewModel.MessageKey = "VaultLoadFailed";
            }
            finally
            {
                _viewModel.IsUnlocking = false;
            }
        }
    }
}
