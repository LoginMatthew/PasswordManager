using PasswordManager.Commands;
using PasswordManager.Commands.AddCommands;
using PasswordManager.Services;
using PasswordManager.Stores;
using System.Windows.Input;

namespace PasswordManager.ViewModels.PasswordViewModels.Components
{
    public class AddPasswordViewModel : ViewModelBase
    {
        public string PageHeader => "Add new Site";
        public PasswordDetailFormViewModel ContentPasswordDetailFormViewModel { get; set; }
        public override ICommand CancelCommand { get; }

        public AddPasswordViewModel(
            PasswordDetailFormViewModel passwordDetailFormViewModel,
            PasswordListStore passwordListStore,
            INavigationService closeNavigationService,
            INavigationService openPasswordGeneratorNavigation)
        {
            CancelCommand = new NavigateCommand(closeNavigationService);

            passwordDetailFormViewModel.SetCommand(
                new AddPasswordAsyncCommand(this, passwordListStore, closeNavigationService),
                CancelCommand,
                null,
                new NavigateCommand(openPasswordGeneratorNavigation)
            );

            ContentPasswordDetailFormViewModel = passwordDetailFormViewModel;
        }
    }
}
