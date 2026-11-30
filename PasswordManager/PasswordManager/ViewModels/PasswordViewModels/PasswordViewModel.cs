using PasswordManager.Commands;
using PasswordManager.Commands.AddCommands;
using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.ViewModels.PasswordViewModels.Components;
using PasswordManager.ViewModels.PopUpViewModels;
using System.Windows.Input;

namespace PasswordManager.ViewModels.PasswordViewModels
{
    public class PasswordViewModel : ViewModelBase
    {
        //Fields
        private ViewModelBase passwordContent;
        private bool isShowPassword;
        private string numberOfItmes;

        public bool IsShowPassword
        {
            get => isShowPassword;
            set
            {
                isShowPassword = value;
                var method = PasswordContent.GetType().GetMethod("ChangePassword");
                method.Invoke(PasswordContent, new object[] { isShowPassword });
                OnPropertyChanged(nameof(IsShowPassword));
            }
        }

        public string NumberOfItmes
        {
            get => numberOfItmes;
            set
            {
                numberOfItmes = value;
                OnPropertyChanged("NumberOfItmes");
            }
        }

        public ViewModelBase PasswordContent
        {
            get => passwordContent;
            set
            {
                passwordContent = value;
                OnPropertyChanged(nameof(PasswordContent));
            }
        }

        public ICommand AddSiteCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ReloadCommand { get; }
        public ICommand ShowHelpCommand { get; }

        public PasswordViewModel(PasswordListStore passwordListStore, ViewModelBase passwordContentViewModel, INavigationService addSiteViewModel, ModalNavigationStore modalNavigationStore, INavigationService closeNavigationService)
        {
            this.PasswordContent = passwordContentViewModel;

            var search = new SearchPasswordViewModel();
            search.SetCommands(new SearchPasswordAsyncCommand(search, passwordListStore, closeNavigationService), new NavigateCommand(closeNavigationService));
            NavigationModalService<SearchPasswordViewModel> searchNavigationService = new NavigationModalService<SearchPasswordViewModel>(modalNavigationStore, () => search);

            ReloadCommand = new LoadPasswordViewModelCommand(passwordListStore, (PasswordListViewModel)passwordContentViewModel);
            SearchCommand = new NavigateCommand(searchNavigationService);
            AddSiteCommand = new NavigateCommand(addSiteViewModel);
            ShowHelpCommand = new NavigateCommand(new NavigationModalService<PageHelpViewModel>(modalNavigationStore,
                () => new PageHelpViewModel("Passwords", ["PasswordsHelpEntries", "PasswordsHelpSearch", "PasswordsHelpCopy"], closeNavigationService)));

            (PasswordContent as PasswordListViewModel).PasswordListCollectionChanged += ChangedPasswordListDisplayedItem;
        }

        public void ChangedPasswordListDisplayedItem()
        {
            NumberOfItmes = string.Format(UiLanguage.Text("EntryCount"), (PasswordContent as PasswordListViewModel).PasswordListItems.Count);
        }

        public override void Dispose()
        {
            (PasswordContent as PasswordListViewModel).PasswordListCollectionChanged -= ChangedPasswordListDisplayedItem;

            //Just call the base in any case
            base.Dispose();
        }
    }
}
