using System.Security.Policy;
using System.Windows;
using System.Windows.Controls;

namespace PasswordManager.Views.PasswordView.Components
{
    /// <summary>
    /// Interaction logic for PasswordDetailFormView.xaml
    /// </summary>
    public partial class PasswordDetailFormView : UserControl
    {
        public PasswordDetailFormView()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            Site.Focus();
        }
    }
}
