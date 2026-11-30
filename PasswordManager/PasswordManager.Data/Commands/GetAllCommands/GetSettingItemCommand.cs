using PasswordManager.Data.Constants;
using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;
using System.IO;

namespace PasswordManager.Data.Commands.GetAllCommands
{
    public sealed class GetSettingItemCommand : IGetItemWithSettingCommand<SettingModel>
    {
        private readonly IFileJSONService<SettingModel> _json;

        public GetSettingItemCommand(IFileJSONService<SettingModel> json)
        {
            this._json = json;
        }

        public async Task<SettingModel> Execute(SettingModel? settingModel = null)
        {
            string path = Path.Combine(GlobalConstant.SettingFolderName, GlobalConstant.SettingFileName);

            try
            {
                _ = File.GetAttributes(path);
            }
            catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
            {
                return EmbededSetting.GetDefaultEmbededData();
            }

            var saved = await _json.GetData(GlobalConstant.SettingFolderName, GlobalConstant.SettingFileName)
                ?? throw new InvalidDataException("The settings file is empty.");
            PasswordStorage.ValidateSettings(saved);

            return saved;
        }
    }
}
