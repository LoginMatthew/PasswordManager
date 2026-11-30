using PasswordManager.Commands;
using PasswordManager.Services;
using System.Windows.Input;

namespace PasswordManager.ViewModels.PopUpViewModels
{
    public sealed class PageHelpViewModel : ViewModelBase
    {
        public string Title { get; }
        public IReadOnlyList<string> Instructions { get; }
        public override ICommand CancelCommand { get; }

        public PageHelpViewModel(string titleKey, string[] instructionKeys, INavigationService closeModal)
        {
            Title = UiLanguage.Text(titleKey);
            Instructions = Array.ConvertAll(instructionKeys, UiLanguage.Text);
            CancelCommand = new NavigateCommand(closeModal);
        }
    }
}
