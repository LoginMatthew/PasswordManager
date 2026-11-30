using PasswordManager.ViewModels.PopUpViewModels;
using System.Windows;
using System.Windows.Controls;

namespace PasswordManager.Views.PopUpsViews
{
    public partial class ImportConfirmationView : UserControl
    {
        public ImportConfirmationView()
        {
            InitializeComponent();
        }

        private async void Confirm(object sender, RoutedEventArgs e)
        {
            if (DataContext is not ImportConfirmationViewModel viewModel || !viewModel.CanContinue)
                return;

            string password = BackupPassword.Password;
            BackupPassword.Clear();
            await viewModel.ImportCommand.ExecuteAsync(password);

            if (IsLoaded && viewModel.RequiresPassword)
                BackupPassword.Focus();
        }
    }
}
