using PasswordManager.Data.Constants;
using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.GetAllCommands
{
    //This will be implemented by the Data layer
    public class GetSettingItemCommand : IGetItemWithSettingCommand<SettingModel>
    {
        private readonly IFileJSONService<SettingModel> _jsonService;

        public GetSettingItemCommand(IFileJSONService<SettingModel> jsonService)
        {
            _jsonService = jsonService ?? throw new ArgumentNullException(nameof(jsonService));
        }

        public async Task<SettingModel> Execute(SettingModel settingModel = null)
        {
            string folderName = GlobalConstant.SettingFolderName;
            string fileName = GlobalConstant.SettingFileName;

            // Check if the required folder structure exists
             HandlerFolderFile.CheckFolderStructuresWithUniqueName(folderName);

            // If there is no settings file, or the default embedded setting should be used
            if (!HandlerFolderFile.IsFileExistInGivenFolder(fileName, folderName) || (settingModel != null && settingModel.UseEmbeddedDefaultDataSetting))
            {
                settingModel = EmbededSetting.GetDefaultEmbededData();
            }
            else
            {
                // Load settings from JSON file
                settingModel = await _jsonService.GetData(folderName, fileName);
            }

            return settingModel;
        }
    }
}
