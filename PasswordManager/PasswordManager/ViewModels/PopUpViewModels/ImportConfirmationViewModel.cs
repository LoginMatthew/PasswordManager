using PasswordManager.Commands;
using PasswordManager.Localization;
using PasswordManager.Services;
using PasswordManager.Stores;
using System.Windows.Input;

namespace PasswordManager.ViewModels.PopUpViewModels
{
    public sealed class ImportConfirmationViewModel : ViewModelBase
    {
        private readonly Language _words;
        private readonly RelayCommand _cancelCommand;
        private bool _isBusy;
        private bool _requiresPassword;
        private string? _messageKey;

        public ImportConfirmationViewModel(
            string archivePath, SettingDataStore settings, Language words, INavigationService closeModal)
        {
            this._words = words;
            ImportCommand = new ImportDataCommand(archivePath, settings, this, closeModal);
            _cancelCommand = new RelayCommand(_ =>
            {
                if (!IsBusy)
                    closeModal.Navigate();
            }, _ => !IsBusy);
        }

        public ImportDataCommand ImportCommand { get; }
        public override ICommand CancelCommand => _cancelCommand;

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged(nameof(IsBusy));
                OnPropertyChanged(nameof(CanContinue));
                OnPropertyChanged(nameof(ImportLabel));
                _cancelCommand.RaiseCanExecuteChanged();
            }
        }

        public bool CanContinue => !IsBusy;

        public bool RequiresPassword
        {
            get => _requiresPassword;
            set
            {
                _requiresPassword = value;
                OnPropertyChanged(nameof(RequiresPassword));
            }
        }

        public string? MessageKey
        {
            get => _messageKey;
            set
            {
                _messageKey = value;
                OnPropertyChanged(nameof(MessageText));
            }
        }

        public string MessageText => MessageKey is null ? "" : _words[MessageKey];
        public string ImportLabel => _words[IsBusy ? "ArchiveVerifying" : "Import"];
    }
}
