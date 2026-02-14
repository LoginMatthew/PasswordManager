using PasswordManager.Domain.Models;
using PasswordManager.ViewModels;
using System.Windows;
using PasswordManager.Stores;
using System.Text.RegularExpressions;

namespace PasswordManager.Commands
{
    public class ExportDataCommand : AsyncCommandBase
    {
        private readonly SettingViewModel settingViewModel;
        private readonly SettingDataStore settingDataStore;
        private readonly PasswordListStore passwordListStore;
        private SettingModel newSettingModel;

        public ExportDataCommand(SettingViewModel settingViewModel, SettingDataStore settingDataStore, PasswordListStore passwordListStore)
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
            try
            {
                if (settingViewModel.ExportPath != null && settingViewModel.ExportPath != string.Empty)
                {
                    if (await settingDataStore.CompressData(settingViewModel.ExportPath))
                    {
                        settingViewModel.ExportPath = "";
                        settingViewModel.MessageText = "Arhicve is done!";
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Failled to Export" + e, "Error");
                settingViewModel.MessageText = "Failed to Export settings.";
            }
            finally
            {
                settingDataStore.Setting = settingDataStore.Setting;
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

