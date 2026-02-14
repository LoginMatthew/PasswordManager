using PasswordManager.Data.Services;
using PasswordManager.Data.Services.Encryption;
using PasswordManager.Data.Services.IServices;
using PasswordManager.Data.Utilities;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.AddCommands
{
    public class AddPasswordItemCommand : IAddItemWithSettingCommand<PasswordModel>
    {
        private readonly IFileJSONService<PasswordModel> _jsonService;
        private readonly IFileTXTService _txtService;
        private readonly IRandomGenerator _randomGenerator;
        private readonly IAesEncryptionService _aesService;
        private readonly IRijndaelEncryptionService _rijndaelService;

        public AddPasswordItemCommand(
            IFileJSONService<PasswordModel> jsonService,
            IFileTXTService txtService,
            IRandomGenerator randomGenerator,
            IAesEncryptionService aesService,
            IRijndaelEncryptionService rijndaelService)
        {
            _jsonService = jsonService;
            _txtService = txtService;
            _randomGenerator = randomGenerator;
            _aesService = aesService;
            _rijndaelService = rijndaelService;
        }

        public async Task<SettingModel> Execute(PasswordModel item, SettingModel setting)
        {
            if (setting.UseEncryption)
            {
                item.Password = await EncryptPassword(item.Password, setting);
            }

            string fileType = setting.SourceSettingDataModel.SelectedFileType.ToLower();
            string folder = setting.SourceSettingDataModel.FolderPath;
            string fileName = setting.SourceSettingDataModel.GetFileNameWithExtention();

            if (fileType == "json")
            {
                await _jsonService.WriteOutADataRow(folder, fileName, item);
            }
            else if (fileType == "txt")
            {
                await _txtService.WriteOutADataRow(folder, fileName, item.ToWriteOutData());
            }

            return setting;
        }

        private async Task<string> EncryptPassword(string plainPassword, SettingModel setting)
        {
            string key = setting.SourceSettingDataModel.SymetricKey;

            if (string.IsNullOrEmpty(key))
            {
                key = _randomGenerator.GenerateLetters(16);
                setting.SourceSettingDataModel.SymetricKey = key;
            }

            string encryptionType = setting.SourceSettingDataModel.SelectedEncryptionType?.ToLower();

            return encryptionType switch
            {
                "symetric rijndael" => await _rijndaelService.EncryptWithKeyToString<string>(plainPassword, key),
                "symetric aes" => await _aesService.EncryptString(plainPassword, key),
                _ => plainPassword // fallback: no encryption
            };
        }
    }
}
