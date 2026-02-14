using PasswordManager.Constants;
using PasswordManager.Stores;
using PasswordManager.ViewModels;
using System.Windows;

namespace PasswordManager.Commands.LoadCommands
{
    public class LoadSettingCommand : AsyncCommandBase
    {
        private readonly SettingDataStore settingDataStore;

        public LoadSettingCommand(SettingDataStore settingDataStore)
        {
            this.settingDataStore = settingDataStore;
        }

        public override async Task ExecuteAsync(object paramter)
        {
            try
            {
                await settingDataStore.Load();

                if (!string.IsNullOrEmpty(settingDataStore.Setting.Theme))
                {
                    if (settingDataStore.Setting.Theme.ToLower() == "orange")
                    {
                        AppTheme.ChangeToThemeOrange();
                    }
                    else if (settingDataStore.Setting.Theme.ToLower() == "blue")
                    {
                        AppTheme.ChangeToThemeBlue();
                    }
                    else if (settingDataStore.Setting.Theme.ToLower() == "purple")
                    {
                        AppTheme.ChangeToThemePurple();
                    }
                    else if (settingDataStore.Setting.Theme.ToLower() == "green")
                    {
                        AppTheme.ChangeToThemeGreen();
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong during loading setting data!\n" + e, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

