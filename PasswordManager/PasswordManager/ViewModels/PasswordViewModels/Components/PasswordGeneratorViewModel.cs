using PasswordManager.Commands;
using PasswordManager.Services;
using PasswordManager.Stores;
using System;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Input;

namespace PasswordManager.ViewModels.PasswordViewModels.Components
{
    public class PasswordGeneratorViewModel : ViewModelBase
    {
        private int length = 12;
        private bool includeSpecial;
        private string generatedPassword;
        private string copyStatus;

        public int Length
        {
            get => length;
            set
            {
                length = value;
                OnPropertyChanged(nameof(Length));
            }
        }

        public bool IncludeSpecial
        {
            get => includeSpecial;
            set
            {
                includeSpecial = value;
                OnPropertyChanged(nameof(IncludeSpecial));
            }
        }

        public string GeneratedPassword
        {
            get => generatedPassword;
            set
            {
                generatedPassword = value;
                OnPropertyChanged(nameof(GeneratedPassword));
                OnPropertyChanged(nameof(CanCopy));

                CommandManager.InvalidateRequerySuggested();
            }
        }


        public string CopyStatus
        {
            get => copyStatus;
            set
            {
                copyStatus = value;
                OnPropertyChanged(nameof(CopyStatus));
            }
        }

        public bool CanCopy => !string.IsNullOrEmpty(GeneratedPassword);

        public ICommand GenerateCommand { get; }
        public ICommand CopyCommand { get; }
        public ICommand BackCommand { get; }


        public PasswordGeneratorViewModel(ModalNavigationStore modalNavigationStore)
        {
            GenerateCommand = new RelayCommand(GeneratePassword);
            CopyCommand = new RelayCommand(CopyToClipboard);
            BackCommand = new RelayCommand(_ => { modalNavigationStore.CurrentChildView = modalNavigationStore.PreviousChildView; modalNavigationStore.PreviousChildView = null; });
        }

        private void GeneratePassword(object obj)
        {
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string special = "!@#$%&-_=+?";

            string baseChars = lower + upper + digits;

            if (IncludeSpecial)
                baseChars += special;


            GeneratedPassword = new string(
                Enumerable.Range(0, Length)
                          .Select(_ => baseChars[RandomNumberGenerator.GetInt32(baseChars.Length)])
                          .ToArray());

            CopyStatus = "";
        }

        private void CopyToClipboard(object obj)
        {
            if (string.IsNullOrEmpty(GeneratedPassword))
                return;

            Clipboard.SetText(GeneratedPassword);
            CopyStatus = UiLanguage.Text("Copied");
        }

    }
}
