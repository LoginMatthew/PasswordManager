
using PasswordManager.Commands;
using System.Windows.Input;

namespace PasswordManager.ViewModels
{
    public class AboutViewModel : ViewModelBase
    {
        public ICommand SearchCommand => new RelayCommand(_ => { }, _ => false);
        public ICommand AddSiteCommand => new RelayCommand(_ => { }, _ => false);
        public ICommand ReloadCommand => new RelayCommand(_ => { }, _ => false);

        public AboutViewModel() { }
    }
}
