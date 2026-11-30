using Microsoft.Win32;
using PasswordManager.Commands;
using PasswordManager.Services;
using PasswordManager.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace PasswordManager.Views
{
    public partial class SettingView : UserControl
    {
        public SettingView()
        {
            InitializeComponent();

            NewPassword.PasswordChanged += MasterPasswordChanged;
            ConfirmPassword.PasswordChanged += MasterPasswordChanged;
            DataContextChanged += (_, _) => UpdateMasterPasswordMismatch();
        }

        private void MasterPasswordChanged(object sender, RoutedEventArgs e) => UpdateMasterPasswordMismatch();

        private void UpdateMasterPasswordMismatch()
        {
            if (DataContext is SettingViewModel viewModel)
                viewModel.HasMasterPasswordMismatch = NewPassword.Password != ConfirmPassword.Password;
        }

        private void ApplySettings(object sender, RoutedEventArgs e)
        {
            if (DataContext is not SettingViewModel viewModel || viewModel.IsBusy || !viewModel.CanApplySettings)
                return;

            var change = new MasterPasswordChange(CurrentPassword.Password, NewPassword.Password, ConfirmPassword.Password);

            if (!viewModel.ApplyCommand.CanExecute(change))
                return;

            CurrentPassword.Clear();
            NewPassword.Clear();
            ConfirmPassword.Clear();
            viewModel.ApplyCommand.Execute(change);
        }

        private void Button_Click_ExportFolderSelect(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog { Title = UiLanguage.Text("SelectExportFolder") };

            if (dialog.ShowDialog() == true && DataContext is SettingViewModel viewModel)
                viewModel.ExportPath = dialog.FolderName;
        }

        private void Button_Click_ImportFolderSelect(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Title = UiLanguage.Text("SelectImportFile"), Filter = "ZIP (*.zip)|*.zip" };

            if (dialog.ShowDialog() == true && DataContext is SettingViewModel viewModel)
                viewModel.ImportPath = dialog.FileName;
        }
    }
}
