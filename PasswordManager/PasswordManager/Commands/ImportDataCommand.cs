using PasswordManager.Domain.Models;
using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.ViewModels.PopUpViewModels;
using System.Windows;

namespace PasswordManager.Commands
{
    public sealed class ImportDataCommand : AsyncCommandBase
    {
        private readonly string _archivePath;
        private readonly SettingDataStore _settings;
        private readonly ImportConfirmationViewModel _viewModel;
        private readonly INavigationService _closeModal;

        public ImportDataCommand(
            string archivePath, SettingDataStore settings, ImportConfirmationViewModel viewModel, INavigationService closeModal)
        {
            this._archivePath = archivePath;
            this._settings = settings;
            this._viewModel = viewModel;
            this._closeModal = closeModal;
        }

        public override async Task ExecuteAsync(object? parameter)
        {
            if (_viewModel.IsBusy)
                return;

            _viewModel.IsBusy = true;
            _viewModel.MessageKey = null;

            try
            {
                var result = await _settings.DeCompressData(_archivePath, parameter as string);

                if (result == ArchiveImportResult.Restored)
                {
                    MessageBox.Show(UiLanguage.Text("ArchiveImported"), UiLanguage.Text("Import"));
                    _closeModal.Navigate();
                    Application.Current.Shutdown();

                    return;
                }

                _viewModel.RequiresPassword = true;
                _viewModel.MessageKey = result == ArchiveImportResult.PasswordRequired
                    ? "ArchiveEnterPassword"
                    : "ArchiveWrongPassword";
            }
            catch (Exception)
            {
                _viewModel.MessageKey = "ArchiveImportFailed";
            }
            finally
            {
                _viewModel.IsBusy = false;
            }
        }
    }
}
