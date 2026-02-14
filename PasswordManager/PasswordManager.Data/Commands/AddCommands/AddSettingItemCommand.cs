using PasswordManager.Data.Constants;
using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.AddCommands
{
    //This will be implemented by the Data layer
    public class AddSettingItemCommand : IAddItemReturnWithItCommand<SettingModel>
    {
        private readonly IFileJSONService<SettingModel> _fileJSONHandler;

        public AddSettingItemCommand(IFileJSONService<SettingModel> fileJSONHandler)
        {
            _fileJSONHandler = fileJSONHandler;
        }

        public async Task<SettingModel> Execute(SettingModel item)
        {
            if (item.UseEmbeddedDefaultDataSetting)
                item = EmbededSetting.GetDefaultEmbededData();

            await _fileJSONHandler.WriteOutADataRow(  GlobalConstant.SettingFolderName, GlobalConstant.SettingFileName, item, true);

            return item;
        }
    }
}
