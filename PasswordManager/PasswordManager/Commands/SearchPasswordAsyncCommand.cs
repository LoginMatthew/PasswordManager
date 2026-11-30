using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.ViewModels.PasswordViewModels.Components;
using System.Windows;

namespace PasswordManager.Commands.AddCommands
{
    public sealed class SearchPasswordAsyncCommand : AsyncCommandBase
    {
        private readonly SearchPasswordViewModel _viewModel;
        private readonly PasswordListStore _store;
        private readonly INavigationService _close;

        public SearchPasswordAsyncCommand(
            SearchPasswordViewModel viewModel,
            PasswordListStore store,
            INavigationService close)
        {
            this._viewModel = viewModel;
            this._store = store;
            this._close = close;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            try
            {
                await _store.GetAllItem();
                string query = _viewModel.SearchText ?? "";
                var matches = _store.Passwords.Where(entry => entry.Site.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
                await _store.SearchPassword(matches);
                _viewModel.SearchText = "";
                _close.Navigate();
            }
            catch (Exception)
            {
                MessageBox.Show(UiLanguage.Text("SearchFailed"), UiLanguage.Text("Error"));
            }
        }
    }
}
