using PasswordManager.Constants;
using PasswordManager.Localization;
using PasswordManager.Services;
using PasswordManager.ViewModels;
using System.Diagnostics;

namespace PasswordManager.Commands
{
    public sealed class MasterPasswordChange
    {
        public string Current { get; }
        public string NewPassword { get; }
        public string Confirmation { get; }

        public MasterPasswordChange(string current, string newPassword, string confirmation)
        {
            Current = current;
            NewPassword = newPassword;
            Confirmation = confirmation;
        }
    }

    internal sealed class ApplySettingChangeAsyncCommand : AsyncCommandBase
    {
        private readonly SettingViewModel _viewModel;
        private readonly VaultSettings _settings;
        private readonly Language _words;

        public ApplySettingChangeAsyncCommand(SettingViewModel viewModel, VaultSettings settings, Language words)
        {
            this._viewModel = viewModel;
            this._settings = settings;
            this._words = words;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            if (parameter is not MasterPasswordChange password)
            {
                return;
            }

            _viewModel.IsBusy = true;
            _viewModel.MessageKey = null;

            try
            {
                var change = new VaultSettingsChange(
                    _viewModel.SourceFileName, _viewModel.SelectedSourceFileType, _viewModel.EmbededDataSetting,
                    _viewModel.UseEncryption, _viewModel.SelectedSourceEncrpytionType, _viewModel.UseUniqueSymetricKey,
                    _viewModel.SymetricKey, _viewModel.UseMasterPassword, _viewModel.SelectedTheme, _viewModel.SelectedLanguage,
                    password.Current, password.NewPassword, password.Confirmation);
                var result = await _settings.Apply(change);

                if (result.Saved is { } saved)
                {
                    AppTheme.Apply(saved.Theme);
                    _words.Select(saved.Language);
                    _viewModel.ReadSettings(saved);
                }

                _viewModel.MessageKey = result.MessageKey;
            }
            catch (Exception error)
            {
                Trace.TraceWarning("Vault settings could not be saved ({0}).", error.GetType().Name);
                _viewModel.MessageKey = "SettingsSaveFailed";
            }
            finally
            {
                _viewModel.IsBusy = false;
            }
        }
    }
}
