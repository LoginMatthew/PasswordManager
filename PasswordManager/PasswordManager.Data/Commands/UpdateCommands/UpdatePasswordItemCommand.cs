using PasswordManager.Data.Services;
using PasswordManager.Data.Services.Encryption;
using PasswordManager.Data.Services.IServices;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.UpdateCommands
{
    public class UpdatePasswordItemCommand : IUpdateItemWithSettingCommand<PasswordModel>
    {
        private readonly IAesEncryptionService _aesService;
        private readonly IRijndaelEncryptionService _rijndaelService;
        private readonly IFileJSONService<PasswordModel> _jsonService;
        private readonly IFileTXTService _txtService;

        public UpdatePasswordItemCommand(
            IAesEncryptionService aesService,
            IRijndaelEncryptionService rijndaelService,
            IFileJSONService<PasswordModel> jsonService,
            IFileTXTService txtService)
        {
            _aesService = aesService;
            _rijndaelService = rijndaelService;
            _jsonService = jsonService;
            _txtService = txtService;
        }

        public async Task Execute(PasswordModel item, SettingModel setting)
        {
            string password = item.Password;

            if (setting.UseEncryption && !string.IsNullOrEmpty(setting.SourceSettingDataModel.SymetricKey))
            {
                string encryptionType = setting.SourceSettingDataModel.SelectedEncryptionType?.ToLower();

                if (encryptionType == "symetric rijndael")
                {
                    password = await _rijndaelService.EncryptWithKeyToString<string>(password, setting.SourceSettingDataModel.SymetricKey);
                }
                else if (encryptionType == "symetric aes")
                {
                    password = await _aesService.EncryptString(password, setting.SourceSettingDataModel.SymetricKey);
                }
            }

            item.Password = password;

            string fileType = setting.SourceSettingDataModel.SelectedFileType?.ToLower();
            string folder = setting.SourceSettingDataModel.FolderPath;
            string fileName = setting.SourceSettingDataModel.GetFileNameWithExtention();

            if (fileType == "json")
            {
                await _jsonService.UpdateADataRow(folder, fileName, item);
            }
            else if (fileType == "txt")
            {
                await _txtService.UpdateADataRow(folder, fileName, item.Id.ToString(), item.ToWriteOutData());
            }
        }
    }
}
