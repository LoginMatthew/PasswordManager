using PasswordManager.Data.Constants;
using PasswordManager.Data.Services;
using PasswordManager.Data.Services.IServices;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.UpdateCommands
{
    /// <summary>
    /// Return with default data
    /// </summary>
    public class UpdateSettingItemCommand : IUpdateItemReturnWithItCommand<SettingModel>
    {
        private readonly IFileJSONService<SettingModel> _jsonService;

        public UpdateSettingItemCommand(IFileJSONService<SettingModel> jsonService)
        {
            _jsonService = jsonService;
        }

        public async Task<SettingModel> Execute(SettingModel item)
        {
            if (item.UseEmbeddedDefaultDataSetting)
                item = EmbededSetting.GetDefaultEmbededData();

            await _jsonService.WriteOutADataRow(
                GlobalConstant.SettingFolderName,
                GlobalConstant.SettingFileName,
                item,
                true);

            return item;
        }
    }
}
