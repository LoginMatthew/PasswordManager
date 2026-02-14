using Microsoft.Windows.Themes;
using PasswordManager.Commands;
using PasswordManager.Domain.Models;
using PasswordManager.Services;
using PasswordManager.Stores;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.DirectoryServices;
using System.Windows.Input;

namespace PasswordManager.ViewModels.PasswordViewModels.Components
{
    public class PasswordListViewModel : PasswordViewModelBase
    {
        private ObservableCollection<PasswordListItemViewModel> passwordListItems;
        private readonly PasswordListStore passwordListStore;
        private PasswordListItemViewModel selectedPasswordListItemViewModel;
        private readonly ModalNavigationStore modalNavigationStore;
        private readonly INavigationService closeNavigationService;
        private bool isShowPassword;
        private Dictionary<string, bool> sortDirections = new Dictionary<string, bool>();
        public event Action PasswordListCollectionChanged;

        public void ChangePassword(bool isShowPassword)
        {
            this.isShowPassword = isShowPassword;
            foreach (var item in passwordListItems)
            {
                item.IsShowPassword = isShowPassword;
            }
        }

        public ObservableCollection<string> ErrorMessageList { get; set; }
        public bool HasErrorMessage { get; }
        public string ErrorMessage { get; set; }

        public bool HasSelectedPassword => SelectedPasswordListItemViewModel != null;
        public ICommand LoadPasswordCommand { get; }
        public ICommand SortCommand { get; }


        public PasswordListItemViewModel SelectedPasswordListItemViewModel
        {
            get => selectedPasswordListItemViewModel;
            set
            {
                selectedPasswordListItemViewModel = value;
                OnPropertyChanged(nameof(SelectedPasswordListItemViewModel));
            }
        }

        public ObservableCollection<PasswordListItemViewModel> PasswordListItems
        {
            get => passwordListItems;
            set
            {
                passwordListItems = value;
                PasswordListCollectionChanged?.Invoke();
                OnPropertyChanged(nameof(PasswordListItems));
            }
        }


        public PasswordListViewModel(PasswordListStore passwordListStore,
            ModalNavigationStore modalNavigationStore,
            INavigationService closeNavigationService)
        {
            this.passwordListStore = passwordListStore;
            this.modalNavigationStore = modalNavigationStore;
            this.closeNavigationService = closeNavigationService;
            this.passwordListItems = new ObservableCollection<PasswordListItemViewModel>();

            this.LoadPasswordCommand = new LoadPasswordViewModelCommand(passwordListStore, this);

            SortCommand = new RelayCommand(SortList);

            passwordListStore.PasswordAdded += AddedItemList;
            passwordListStore.PasswordsLoaded += LoadedPasswordListItemViewModelList;
            passwordListStore.PasswordUpdatedAction += UpdatedItemList;
            passwordListStore.PasswordDeletedAction += DeletedItem;
            passwordListStore.PasswordSearch += SearchItemList;
            passwordListItems.CollectionChanged += PasswordCollectionChanged;
        }

        //This is a  static Factory Method and it is called to load this class's contents
        public static PasswordListViewModel LoadPasswordListViewModel(PasswordListStore passwordListStore, ModalNavigationStore modalNavigationStore,
            INavigationService closeNavigationService)
        {
            PasswordListViewModel viewModel = new PasswordListViewModel(passwordListStore, modalNavigationStore, closeNavigationService);
            viewModel.LoadPasswordCommand.Execute(null);
            return viewModel;
        }

        private void AddedItemList(PasswordModel passwordModel) => LoadedPasswordListItemViewModelList();
        private void SearchItemList(List<PasswordModel> searchItems) => LoadedPasswordListItemViewModelList();
        private void PasswordCollectionChanged(object sender, NotifyCollectionChangedEventArgs e) => OnPropertyChanged(nameof(SelectedPasswordListItemViewModel));

        private void DeletedItem(int id)
        {
            PasswordListItemViewModel passwordListItemViewModel = passwordListItems.FirstOrDefault(x => x.PasswordModel.Id == id);

            if (passwordListItemViewModel != null)
            {
                passwordListItems.Remove(passwordListItemViewModel);
                SelectedPasswordListItemViewModel = null;
            }
        }

        private PasswordListItemViewModel CreatePasswordListItemViewModel(PasswordModel passwordModel) =>
         new PasswordListItemViewModel(passwordModel, closeNavigationService, modalNavigationStore, passwordListStore, isShowPassword);

        private void UpdatedItemList(PasswordModel item, bool isEncryption)
        {
            PasswordListItemViewModel passwordListItemViewModel = passwordListItems.FirstOrDefault(x => x.PasswordModel.Id == item.Id);

            if (passwordListItemViewModel != null)
            {
                passwordListItems.Remove(passwordListItemViewModel);

                if (isEncryption)
                    passwordListItemViewModel.PasswordModel.Password = passwordListStore.Passwords.FirstOrDefault(x => x.Id == passwordListItemViewModel.PasswordModel.Id).Password;

                passwordListItemViewModel.Update(item);
                passwordListItemViewModel.IsShowPassword = isShowPassword;
                passwordListItems.Add(passwordListItemViewModel);

                SelectedPasswordListItemViewModel = passwordListItemViewModel;
                UpdateOrderOfTheList();
            }
        }

        private void UpdateOrderOfTheList()
        {
            var newList = passwordListItems.OrderBy(x => x.PasswordModel.Site).ToList();
            passwordListItems.Clear();
            foreach (PasswordListItemViewModel item in newList)
            {
                item.IsShowPassword = isShowPassword;
                passwordListItems.Add(item);
            }
        }

        /// <summary>
        /// Order List by site name
        /// </summary>
        public void LoadedPasswordListItemViewModelList()
        {
            passwordListItems.Clear();
            foreach (PasswordModel item in passwordListStore.Passwords.OrderBy(x => x.Site).ToList())
                passwordListItems.Add(CreatePasswordListItemViewModel(item));
            PasswordListCollectionChanged?.Invoke();
        }

        private void SortList(object parameter)
        {
            string sortBy = parameter as string;
            if (string.IsNullOrEmpty(sortBy))
                return;

            if (!sortDirections.ContainsKey(sortBy))
                sortDirections[sortBy] = true;

            bool ascending = sortDirections[sortBy];

            IEnumerable<PasswordListItemViewModel> sorted;

            switch (sortBy)
            {
                case "Site":
                    sorted = ascending
                        ? passwordListItems.OrderBy(x => x.PasswordModel.Site)
                        : passwordListItems.OrderByDescending(x => x.PasswordModel.Site);
                    break;

                case "Email":
                    sorted = ascending
                        ? passwordListItems.OrderBy(x => x.PasswordModel.Email)
                        : passwordListItems.OrderByDescending(x => x.PasswordModel.Email);
                    break;

                case "UserName":
                    sorted = ascending
                        ? passwordListItems.OrderBy(x => x.PasswordModel.UserName)
                        : passwordListItems.OrderByDescending(x => x.PasswordModel.UserName);
                    break;

                case "Date":
                    sorted = ascending
                        ? passwordListItems.OrderBy(x => x.PasswordModel.CreationDate)
                        : passwordListItems.OrderByDescending(x => x.PasswordModel.CreationDate);
                    break;

                default:
                    return;
            }

            sortDirections[sortBy] = !ascending;

            PasswordListItems = new ObservableCollection<PasswordListItemViewModel>(
                sorted.Select(x =>
                {
                    x.IsShowPassword = isShowPassword;
                    return x;
                }));
        }



        //Unsubsribe from the event
        //Avoid memory lake
        public override void Dispose()
        {
            passwordListStore.PasswordAdded -= AddedItemList;
            passwordListStore.PasswordsLoaded -= LoadedPasswordListItemViewModelList;
            passwordListStore.PasswordUpdatedAction -= UpdatedItemList;
            passwordListStore.PasswordDeletedAction -= DeletedItem;
            passwordListStore.PasswordSearch -= SearchItemList;
            passwordListItems.CollectionChanged -= PasswordCollectionChanged;
            //Just call the base in any case
            base.Dispose();
        }
    }
}
