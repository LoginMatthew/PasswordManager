using PasswordManager.Domain.Models;
using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.ViewModels.PasswordViewModels.Components;

namespace PasswordManager.Commands.UpdateCommands
{
    public sealed class UpdatePasswordAsyncCommand : AsyncCommandBase
    {
        private readonly EditPasswordViewModel _viewModel;
        private readonly INavigationService _close;
        private readonly PasswordListStore _store;

        public UpdatePasswordAsyncCommand(
            EditPasswordViewModel viewModel,
            INavigationService close,
            PasswordListStore store)
        {
            this._viewModel = viewModel;
            this._close = close;
            this._store = store;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            var form = _viewModel.ContentPasswordDetailFormViewModel;
            form.IsSubmitting = true;
            form.ErrorMessage = "";

            try
            {
                var entry = new PasswordModel(form.Id, form.Site, form.Password, default, form.Email, form.UserName, form.Description);

                if (await _store.UpdatePassword(entry))
                    _close.Navigate();
                else
                    form.ErrorMessage = UiLanguage.Text("DuplicateEntry");
            }
            catch (Exception)
            {
                form.ErrorMessage = UiLanguage.Text("EditFailed");
            }
            finally
            {
                form.IsSubmitting = false;
            }
        }
    }
}
