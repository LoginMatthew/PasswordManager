using Microsoft.Win32;
using System.Windows.Controls;

namespace PasswordManager.Views
{
    /// <summary>
    /// Interaction logic for Settings.xaml
    /// </summary>
    public partial class SettingView : UserControl
    {
        public SettingView()
        {
            InitializeComponent();
        }

        private void Button_Click_ExportFolderSelect(object sender, System.Windows.RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog()
            {
                Title = "Select Export Folder",
                InitialDirectory = "C:",
                Multiselect = false
            };

            string folderName = "";
            if (dialog.ShowDialog() == true)
            {
                folderName = dialog.FolderName;
            }

            this.SelectedExportFolderTXTBlock.Text = folderName;
        }

        private void Button_Click_ImportFolderSelect(object sender, System.Windows.RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Title = "Select Import File",
                InitialDirectory = "C:",
                Multiselect = false,
            };

            dialog.Filter = "Zip (.zip)|*.zip";

            string filePath = "";
            if (dialog.ShowDialog() == true)
            {
                filePath = dialog.FileName;
            }

            this.SelectedImportFileTXTBlock.Text = filePath;
        }
    }
}
