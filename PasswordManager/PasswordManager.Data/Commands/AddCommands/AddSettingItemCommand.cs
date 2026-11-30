using PasswordManager.Data.Constants;
using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.AddCommands
{
    public sealed class AddSettingItemCommand : IAddItemReturnWithItCommand<SettingModel>
    {
        private readonly IFileJSONService<SettingModel> _json;

        public AddSettingItemCommand(IFileJSONService<SettingModel> json)
        {
            this._json = json;
        }

        public async Task<SettingModel> Execute(SettingModel item)
        {
            PasswordStorage.ValidateSettings(item);
            await _json.WriteOutADataRow(GlobalConstant.SettingFolderName, GlobalConstant.SettingFileName, item, true);

            return item;
        }
    }
}
