using PasswordManager.Constants;
using PasswordManager.Domain.Models;
using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.ViewModels;
using System.Text.RegularExpressions;
using System.Windows;

namespace PasswordManager.Commands
{
    public class ImportDataCommand : AsyncCommandBase
    {
        private readonly SettingViewModel settingViewModel;
        private readonly SettingDataStore settingDataStore;
        private readonly PasswordListStore passwordListStore;
        private readonly INavigationService _navigationService;

        public ImportDataCommand(SettingViewModel settingViewModel, SettingDataStore settingDataStore, PasswordListStore passwordListStore, INavigationService navigationService)
        {
            this.settingDataStore = settingDataStore;
            this.settingViewModel = settingViewModel;
            this.passwordListStore = passwordListStore;
            this._navigationService = navigationService;
        }

        public override bool CanExecute(object parameter)
        {
            return base.CanExecute(parameter);
        }

        public override async Task ExecuteAsync(object parameter)
        {
            try
            {
                if (settingViewModel.ImportPath != null && settingViewModel.ImportPath != string.Empty)
                {
                    var isDone = await settingDataStore.DeCompressData(settingViewModel.ImportPath);
                    if(isDone)
                    {
                        settingViewModel.ImportPath = "";
                        settingViewModel.MessageText = "Import is done!";

                        settingViewModel.EmbededDataSetting = settingDataStore.Setting.UseEmbeddedDefaultDataSetting;
                        settingViewModel.SourceFileName = settingDataStore.Setting.SourceSettingDataModel.FileName;
                        settingViewModel.SelectedSourceFileType = settingDataStore.Setting.SourceSettingDataModel.SelectedFileType;
                        settingViewModel.SelectedSourceEncrpytionType = settingDataStore.Setting.SourceSettingDataModel.SelectedEncryptionType;
                        settingViewModel.UseEncryption = settingDataStore.Setting.UseEncryption;
                        settingViewModel.SymetricKey = settingDataStore.Setting.SourceSettingDataModel.SymetricKey;
                        settingViewModel.SelectedTheme = settingDataStore.Setting.Theme;

                        if (!string.IsNullOrEmpty(settingViewModel.SelectedTheme))
                        {
                            if (settingViewModel.SelectedTheme.ToLower() == "orange")
                            {
                                AppTheme.ChangeToThemeOrange();
                            }
                            else if (settingViewModel.SelectedTheme.ToLower() == "blue")
                            {
                                AppTheme.ChangeToThemeBlue();
                            }
                            else if (settingViewModel.SelectedTheme.ToLower() == "purple")
                            {
                                AppTheme.ChangeToThemePurple();
                            }
                            else if (settingViewModel.SelectedTheme.ToLower() == "green")
                            {
                                AppTheme.ChangeToThemeGreen();
                            }
                        }

                    }
                    else
                    {
                        settingViewModel.MessageText = "Import NOT done!";
                    }
                    _navigationService.Navigate();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Failled to Export" + e, "Error");
                settingViewModel.MessageText = "Failed to Export settings.";
            }
        }
    }
}

