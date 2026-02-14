using System.Windows.Controls;

namespace PasswordManager.Views.PasswordView.Components
{
    /// <summary>
    /// Interaction logic for SearchPasswordView.xaml
    /// </summary>
    public partial class SearchPasswordView : UserControl
    {
        public SearchPasswordView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            this.SearchTXTBox.Focus();
        }

    }
}
