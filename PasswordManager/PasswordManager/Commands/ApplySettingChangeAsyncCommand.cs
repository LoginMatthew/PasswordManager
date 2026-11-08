using PasswordManager.Constants;
using PasswordManager.Domain.Models;
using PasswordManager.Stores;
using PasswordManager.ViewModels;
using System.Text.RegularExpressions;
using System.Windows;

namespace PasswordManager.Commands
{
    public class ApplySettingChangeAsyncCommand : AsyncCommandBase
    {
        private readonly SettingViewModel settingViewModel;
        private readonly SettingDataStore settingDataStore;
        private readonly PasswordListStore passwordListStore;
        private SettingModel newSettingModel;

        public ApplySettingChangeAsyncCommand(SettingViewModel settingViewModel, SettingDataStore settingDataStore, PasswordListStore passwordListStore)
        {
            this.settingDataStore = settingDataStore;
            this.settingViewModel = settingViewModel;
            this.passwordListStore = passwordListStore;
        }

        public override bool CanExecute(object parameter)
        {
            return base.CanExecute(parameter);
        }

        public override async Task ExecuteAsync(object parameter)
        {
            newSettingModel = new SettingModel();

            newSettingModel.UseEmbeddedDefaultDataSetting = settingViewModel.EmbededDataSetting;
            newSettingModel.UseEncryption = settingViewModel.UseEncryption;
            newSettingModel.SourceSettingDataModel.SymetricKey = settingViewModel.SymetricKey != null && settingViewModel.SymetricKey != "" ? settingViewModel.SymetricKey.ToUpper() : settingViewModel.SymetricKey;
            newSettingModel.SourceSettingDataModel.FileName = settingViewModel.SourceFileName;
            newSettingModel.SourceSettingDataModel.FolderPath = settingDataStore.Setting.SourceSettingDataModel.FolderPath;
            newSettingModel.SourceSettingDataModel.SelectedFileType = settingViewModel.SelectedSourceFileType;
            newSettingModel.SourceSettingDataModel.SelectedEncryptionType = settingViewModel.SelectedSourceEncrpytionType;

            var selectedTheme = settingViewModel.SelectedTheme;
            if (string.IsNullOrWhiteSpace(selectedTheme))
                selectedTheme = settingDataStore.Setting.Theme;
            if (string.IsNullOrWhiteSpace(selectedTheme))
                selectedTheme = "blue";
            settingViewModel.SelectedTheme = selectedTheme;

            try
            {
                if (!newSettingModel.UseEmbeddedDefaultDataSetting)
                {
                    if (!string.IsNullOrEmpty(settingViewModel.SelectedTheme))
                    {
                        if (selectedTheme.ToLowerInvariant() == "orange")
                        {
                            AppTheme.ChangeToThemeOrange();
                        }
                        else if (selectedTheme.ToLowerInvariant() == "blue")
                        {
                            AppTheme.ChangeToThemeBlue();
                        }
                        else if (selectedTheme.ToLowerInvariant() == "purple")
                        {
                            AppTheme.ChangeToThemePurple();
                        }
                        else if (selectedTheme.ToLowerInvariant() == "green")
                        {
                            AppTheme.ChangeToThemeGreen();
                        }
                    }

                    if (settingDataStore.Setting.SourceSettingDataModel.FileName != settingViewModel.SourceFileName ||
                        settingDataStore.Setting.SourceSettingDataModel.SelectedFileType != settingViewModel.SelectedSourceFileType)
                    {
                        await PaswordLoad();
                    }

                    if (newSettingModel.UseEncryption)
                    {
                        if (settingViewModel.SelectedSourceEncrpytionType == null)
                        {
                            settingViewModel.MessageText = "No Encryption type was selected!";
                        }
                        else if (settingViewModel.UseUniqueSymetricKey && (settingViewModel.SymetricKey == null || settingViewModel.SymetricKey == ""))
                        {
                            settingViewModel.MessageText = "Symetric key was not set!";
                        }
                        else if (settingViewModel.UseUniqueSymetricKey && (settingViewModel.SymetricKey != null || settingViewModel.SymetricKey != "") && settingDataStore.Setting.SourceSettingDataModel.SymetricKey == settingViewModel.SymetricKey)
                        {
                            settingViewModel.MessageText = "Symetric key was not modified!";
                        }
                        else if (settingViewModel.UseUniqueSymetricKey && (settingViewModel.SymetricKey != null && settingViewModel.SymetricKey != "" && !Regex.IsMatch(settingViewModel.SymetricKey, @"^[a-zA-Z]+$")))
                        {
                            settingViewModel.MessageText = "Symetric key contains invalid character(s)!";
                        }
                        else if (settingViewModel.UseUniqueSymetricKey && (settingViewModel.SymetricKey != null && settingViewModel.SymetricKey != "" && Regex.IsMatch(settingViewModel.SymetricKey, @"^[a-zA-Z]+$") && settingViewModel.SymetricKey.Length != 16))
                        {
                            settingViewModel.MessageText = "Symetric key length is invalid!";
                        }
                        else
                        {
                            await UpdateSetting("Update Done.");
                            await settingDataStore.UpdateTheme(selectedTheme.ToLowerInvariant());
                        }
                        if (settingViewModel.UseUniqueSymetricKey)
                            settingViewModel.UseUniqueSymetricKey = false;
                    }
                    else
                    {
                        settingViewModel.MessageText = "Encryption type was not selected!";
                    }

                    if (!newSettingModel.UseEncryption)
                    {
                        settingViewModel.UseUniqueSymetricKey = false;
                        newSettingModel.SourceSettingDataModel.SymetricKey = "";
                        newSettingModel.SourceSettingDataModel.SelectedEncryptionType = "";
                        settingViewModel.SelectedSourceEncrpytionType = null;
                        await UpdateSetting("Update Done.");
                        await settingDataStore.UpdateTheme(selectedTheme.ToLowerInvariant());
                    }
                }
                else
                {
                    if (newSettingModel.UseEmbeddedDefaultDataSetting != settingDataStore.Setting.UseEmbeddedDefaultDataSetting)
                    {
                        await UpdateSetting("Embeded data setting is used!");

                        settingViewModel.UseUniqueSymetricKey = false;
                        settingViewModel.UseEncryption = settingDataStore.Setting.UseEncryption;
                        settingViewModel.SymetricKey = settingDataStore.Setting.SourceSettingDataModel.SymetricKey;
                        settingViewModel.SourceFileName = settingDataStore.Setting.SourceSettingDataModel.FileName;
                        settingViewModel.SelectedSourceFileType = settingDataStore.Setting.SourceSettingDataModel.SelectedFileType;
                        settingViewModel.SelectedSourceEncrpytionType = null;
                        settingViewModel.SelectedTheme = "blue";

                        AppTheme.ChangeToThemeBlue();

                        await settingDataStore.UpdateTheme(selectedTheme.ToLowerInvariant());
                    }
                    else
                    {
                        settingViewModel.MessageText = "Nothing changed in case of embeded setting!";
                    }
                }

            }
            catch (Exception e)
            {
                MessageBox.Show("Failled to added" + e, "Error");
                settingViewModel.MessageText = "Failed to upadte item.";
            }
        }

        /// <summary>
        /// When PasswordModelView has never been opened before
        /// </summary>
        private async Task PaswordLoad()
        {
            await passwordListStore.Load();
        }

        private async Task UpdateSetting(string text)
        {
            await PaswordLoad();
            await settingDataStore.UpdateSetting(newSettingModel, settingDataStore.Setting);
            settingViewModel.MessageText = text;
        }
    }
}

