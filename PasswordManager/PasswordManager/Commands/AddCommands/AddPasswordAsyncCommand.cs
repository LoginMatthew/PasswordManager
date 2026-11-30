using PasswordManager.Domain.Models;
using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.ViewModels.PasswordViewModels.Components;

namespace PasswordManager.Commands.AddCommands
{
    public sealed class AddPasswordAsyncCommand : AsyncCommandBase
    {
        private readonly AddPasswordViewModel _viewModel;
        private readonly PasswordListStore _store;
        private readonly INavigationService _close;

        public AddPasswordAsyncCommand(
            AddPasswordViewModel viewModel,
            PasswordListStore store,
            INavigationService close)
        {
            this._viewModel = viewModel;
            this._store = store;
            this._close = close;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            var form = _viewModel.ContentPasswordDetailFormViewModel;
            form.IsSubmitting = true;
            form.ErrorMessage = "";

            try
            {
                var entry = new PasswordModel(form.Site, form.Password, DateTime.Now, form.Email, form.UserName, form.Description);

                if (await _store.AddedPassword(entry))
                    _close.Navigate();
                else
                    form.ErrorMessage = UiLanguage.Text("DuplicateEntry");
            }
            catch (Exception)
            {
                form.ErrorMessage = UiLanguage.Text("AddFailed");
            }
            finally
            {
                form.IsSubmitting = false;
            }
        }
    }
}
