
using PasswordManager.Commands;
using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.Domain.Models;
using System.Windows;
using System.Windows.Input;
using PasswordManager.Commands.DeleteCommands;
using PasswordManager.ViewModels.PopUpViewModels;

namespace PasswordManager.ViewModels.PasswordViewModels.Components
{
    public class PasswordListItemViewModel : PasswordViewModelBase
    {
        private bool isShowPassword;
        private PasswordModel passwordModel;


        public bool IsShowPassword
        {
            get => isShowPassword;

            set
            {
                isShowPassword = value;
                OnPropertyChanged(nameof(Password));
            }
        }
        
        public string Email => PasswordModel.Email;
        public string Site => PasswordModel.Site;
        public string UserName => PasswordModel.UserName;
        public string Description => PasswordModel.Description;
        public string ModificationDate => PasswordModel.CreationDate.ToString("d");
        public string FullModificationDate => PasswordModel.CreationDate.ToString("G");

        public PasswordModel PasswordModel
        {
            get => passwordModel;
            set
            {
                passwordModel = value;
                OnPropertyChanged(nameof(PasswordModel));
            }
        }

        public string Password => isShowPassword ? PasswordModel.Password : "●●●●●●●●";
        public ICommand PasswordToClipoardCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand ConformationCommand { get; }

        public PasswordListItemViewModel(PasswordModel passwordModel,
            INavigationService closeNavigationService,
            ModalNavigationStore modalNavigationStore,
            PasswordListStore passwordListStore,
            bool isShowPassword = false)
        {
            ErrorMessage = string.Empty;
            PasswordModel = passwordModel;
            this.isShowPassword = isShowPassword;

            var generatorNavigation = new NavigationModalService<PasswordGeneratorViewModel>(
                        modalNavigationStore,
                        () =>
                        {
                            modalNavigationStore.PreviousChildView = modalNavigationStore.CurrentChildView;
                            return new PasswordGeneratorViewModel(modalNavigationStore);
                        });


            var navigationService = new NavigationModalService<EditPasswordViewModel>(modalNavigationStore,
                () => new EditPasswordViewModel(passwordListStore, PasswordModel, closeNavigationService, generatorNavigation));
            PasswordToClipoardCommand = new RelayCommand(_ => Clipboard.SetText(PasswordModel.Password));
            EditCommand = new NavigateCommand(navigationService);

            var conformation = new ConformationViewModel(UiLanguage.Text("Delete"), UiLanguage.Text("DeleteConfirmation"));
            conformation.SetCommands(new DeletePasswordAsyncCommand(passwordListStore, this, closeNavigationService), new NavigateCommand(closeNavigationService));
            NavigationModalService<ConformationViewModel> conformationService = new NavigationModalService<ConformationViewModel>(modalNavigationStore, () => conformation);
            
            ConformationCommand = new NavigateCommand(conformationService);
        }

        public void Update(PasswordModel passwordModel)
        {
            PasswordModel = passwordModel;
            OnPropertyChanged(nameof(Email));
            OnPropertyChanged(nameof(Site));
            OnPropertyChanged(nameof(UserName));
            OnPropertyChanged(nameof(Description));
            OnPropertyChanged(nameof(Password));
        }
    }
}
