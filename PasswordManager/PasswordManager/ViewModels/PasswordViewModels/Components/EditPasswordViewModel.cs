
using PasswordManager.Commands;
using PasswordManager.Commands.UpdateCommands;
using PasswordManager.Domain.Models;
using PasswordManager.Services;
using PasswordManager.Stores;
using System.Windows.Input;

namespace PasswordManager.ViewModels.PasswordViewModels.Components
{
    public class EditPasswordViewModel : ViewModelBase
    {
        public string PageHeader => "Edit Data";
        public PasswordDetailFormViewModel ContentPasswordDetailFormViewModel { get; set; }
        public override ICommand CancelCommand { get; }

        public EditPasswordViewModel(
            PasswordListStore passwordListStore,
            PasswordModel passwordModel,
            INavigationService closeNavigationService,
            INavigationService openPasswordGeneratorNavigation)
        {
            CancelCommand = new NavigateCommand(closeNavigationService);

            var form = new PasswordDetailFormViewModel("Modify");
            form.Id = passwordModel.Id;
            form.Site = passwordModel.Site;
            form.Email = passwordModel.Email;
            form.Description = passwordModel.Description;
            form.Password = passwordModel.Password;
            form.UserName = passwordModel.UserName;

            form.SetCommand(
                new UpdatePasswordAsyncCommand(this, closeNavigationService, passwordListStore),
                CancelCommand,
                new ReversePasswordCommand(passwordModel.Password, passwordListStore),
                new NavigateCommand(openPasswordGeneratorNavigation)
            );

            ContentPasswordDetailFormViewModel = form;
        }
    }
}
