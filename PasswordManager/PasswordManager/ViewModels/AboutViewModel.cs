
using PasswordManager.Commands;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Input;

namespace PasswordManager.ViewModels
{
    public class AboutViewModel : ViewModelBase
    {
        public string GitHubUrl { get; } = "https://github.com/LoginMatthew/PasswordManager";
        public bool HasGitHubOpenError { get; private set; }
        public ICommand OpenGitHubCommand { get; }
        public ICommand SearchCommand => new RelayCommand(_ => { }, _ => false);
        public ICommand AddSiteCommand => new RelayCommand(_ => { }, _ => false);
        public ICommand ReloadCommand => new RelayCommand(_ => { }, _ => false);

        public AboutViewModel()
        {
            OpenGitHubCommand = new RelayCommand(_ => OpenGitHub());
        }

        private void OpenGitHub()
        {
            try
            {
                using var process = Process.Start(new ProcessStartInfo(GitHubUrl) { UseShellExecute = true });
                HasGitHubOpenError = false;
            }
            catch (Exception error) when (error is Win32Exception or InvalidOperationException)
            {
                HasGitHubOpenError = true;
            }

            OnPropertyChanged(nameof(HasGitHubOpenError));
        }
    }
}
