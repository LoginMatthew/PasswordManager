using PasswordManager.Stores;
using PasswordManager.ViewModels;

namespace PasswordManager.Commands
{
    public sealed class ExportDataCommand : AsyncCommandBase
    {
        private readonly SettingViewModel _viewModel;
        private readonly SettingDataStore _settings;

        public ExportDataCommand(SettingViewModel viewModel, SettingDataStore settings)
        {
            this._viewModel = viewModel;
            this._settings = settings;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            if (!_viewModel.CanExportCommand || _viewModel.IsBusy)
                return;

            _viewModel.IsBusy = true;

            try
            {
                if (await _settings.CompressData(_viewModel.ExportPath))
                {
                    _viewModel.ExportPath = "";
                    _viewModel.MessageKey = "ArchiveExported";
                }
            }
            catch (Exception)
            {
                _viewModel.MessageKey = "ArchiveExportFailed";
            }
            finally
            {
                _viewModel.IsBusy = false;
            }
        }
    }
}
