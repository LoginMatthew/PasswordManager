using System.Windows;
using PasswordManager.Stores;
using PasswordManager.ViewModels.PasswordViewModels.Components;
using PasswordManager.Services;

namespace PasswordManager.Commands
{
    public class LoadPasswordViewModelCommand : AsyncCommandBase
    {
        private readonly PasswordListStore passwordListStore;
        private readonly PasswordListViewModel viewModel;

        public LoadPasswordViewModelCommand(PasswordListStore passwordListStore, PasswordListViewModel viewModel)
        {
            this.passwordListStore = passwordListStore;
            this.viewModel = viewModel;
        }

        public override async Task ExecuteAsync(object paramter)
        {
            viewModel.IsLoading = true;
            viewModel.ErrorMessage = string.Empty;

            try
            {
                await passwordListStore.Load();
            }
            catch (Exception)
            {
                viewModel.ErrorMessage = UiLanguage.Text("LoadEntriesFailed");
            }

            //"finally" part can be skipped
            finally
            {
                viewModel.IsLoading = false;
            }
        }
    }

}

