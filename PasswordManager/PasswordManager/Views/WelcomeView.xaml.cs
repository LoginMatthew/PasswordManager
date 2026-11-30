using PasswordManager.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace PasswordManager.Views
{
    public partial class WelcomeView : UserControl
    {
        public WelcomeView()
        {
            InitializeComponent();
        }

        private async void LoadSettings(object sender, RoutedEventArgs e)
        {
            Loaded -= LoadSettings;

            if (DataContext is WelcomeViewModel viewModel)
            {
                await viewModel.Initialize();

                if (viewModel.RequiresPassword)
                    StartupPassword.Focus();
            }
        }

        private async void Start(object sender, RoutedEventArgs e)
        {
            if (DataContext is not WelcomeViewModel viewModel || !viewModel.CanStart)
                return;

            string password = StartupPassword.Password;
            StartupPassword.Clear();
            await viewModel.ShowDashBoardViewCommand.ExecuteAsync(password);

            if (IsLoaded && viewModel.RequiresPassword && viewModel.MessageKey is not null)
                StartupPassword.Focus();
        }
    }
}
