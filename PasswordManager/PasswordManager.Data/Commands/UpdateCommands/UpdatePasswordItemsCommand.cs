using PasswordManager.Data.Services;
using PasswordManager.Data.Services.Encryption;
using PasswordManager.Data.Services.IServices;
using PasswordManager.Data.Utilities;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.UpdateCommands
{
    public class UpdatePasswordItemsCommand : IUpdateItemsWithSettingCommand<PasswordModel>
    {
        private readonly IRandomGenerator _randomGenerator;
        private readonly IAesEncryptionService _aesService;
        private readonly IRijndaelEncryptionService _rijndaelService;
        private readonly IFileJSONService<PasswordModel> _jsonService;
        private readonly IFileTXTService _txtService;

        private string _key;

        public UpdatePasswordItemsCommand(
            IRandomGenerator randomGenerator,
            IAesEncryptionService aesService,
            IRijndaelEncryptionService rijndaelService,
            IFileJSONService<PasswordModel> jsonService,
            IFileTXTService txtService)
        {
            _randomGenerator = randomGenerator;
            _aesService = aesService;
            _rijndaelService = rijndaelService;
            _jsonService = jsonService;
            _txtService = txtService;
        }

        private async Task<string> PasswordEncryption(string item, SettingModel newSetting, SettingModel oldSetting)
        {
            string hashedPassword = "";

            // Previously NO encryption
            if (!oldSetting.UseEncryption)
            {
                if (string.IsNullOrEmpty(newSetting.SourceSettingDataModel.SymetricKey))
                {
                    if (newSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric aes")
                    {
                        _key = _randomGenerator.GenerateLetters(16);
                        hashedPassword = await _aesService.EncryptString(item, _key);
                    }
                    else if (newSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric rijndael")
                    {
                        _key = _randomGenerator.GenerateLetters(16);
                        hashedPassword = await _rijndaelService.EncryptWithKeyToString<string>(item, _key);
                    }
                }
                else if (newSetting.SourceSettingDataModel.SymetricKey.Length == 16)
                {
                    _key = newSetting.SourceSettingDataModel.SymetricKey;

                    if (newSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric aes")
                        hashedPassword = await _aesService.EncryptString(item, _key);
                    else if (newSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric rijndael")
                        hashedPassword = await _rijndaelService.EncryptWithKeyToString<string>(item, _key);
                }
            }
            // Previously WAS encryption
            else if (oldSetting.UseEncryption)
            {
                string decryptedPassword = "";

                if (oldSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric aes" &&  newSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric rijndael")
                {
                    decryptedPassword = await _aesService.DecryptString(item, oldSetting.SourceSettingDataModel.SymetricKey);
                    _key = newSetting.SourceSettingDataModel.SymetricKey ?? oldSetting.SourceSettingDataModel.SymetricKey;
                    hashedPassword = await _rijndaelService.EncryptWithKeyToString<string>(decryptedPassword, _key);
                }
                else if (oldSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric rijndael" && newSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric aes")
                {
                    decryptedPassword = await _rijndaelService.DeryptDataFromByteArray<string>(item, oldSetting.SourceSettingDataModel.SymetricKey);
                    _key = newSetting.SourceSettingDataModel.SymetricKey ?? oldSetting.SourceSettingDataModel.SymetricKey;
                    hashedPassword = await _aesService.EncryptString(decryptedPassword, _key);
                }
                else
                {
                    if (oldSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric aes")
                    {
                        decryptedPassword = await _aesService.DecryptString(item, oldSetting.SourceSettingDataModel.SymetricKey);
                        _key = newSetting.SourceSettingDataModel.SymetricKey ?? oldSetting.SourceSettingDataModel.SymetricKey;
                        hashedPassword = await _aesService.EncryptString(decryptedPassword, _key);
                    }
                    else if (oldSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric rijndael")
                    {
                        decryptedPassword = await _rijndaelService.DeryptDataFromByteArray<string>(item, oldSetting.SourceSettingDataModel.SymetricKey);
                        _key = newSetting.SourceSettingDataModel.SymetricKey ?? oldSetting.SourceSettingDataModel.SymetricKey;
                        hashedPassword = await _rijndaelService.EncryptWithKeyToString<string>(decryptedPassword, _key);
                    }
                }
            }

            return hashedPassword;
        }

        private async Task<string> RijndaelDecryptPassword(string item, SettingModel newSetting, SettingModel oldSetting)
        {
            if (oldSetting.UseEncryption && !string.IsNullOrEmpty(oldSetting.SourceSettingDataModel.SymetricKey))
            {
                return await _rijndaelService.DeryptDataFromByteArray<string>(item, oldSetting.SourceSettingDataModel.SymetricKey);
            }

            return "";
        }

        private async Task<string> AESDecryptPassword(string item, SettingModel newSetting, SettingModel oldSetting)
        {
            if (oldSetting.UseEncryption && !string.IsNullOrEmpty(oldSetting.SourceSettingDataModel.SymetricKey))
            {
                return await _aesService.DecryptString(item, oldSetting.SourceSettingDataModel.SymetricKey);
            }

            return "";
        }

        public async Task<SettingModel> Execute(List<PasswordModel> items, SettingModel newSetting, SettingModel oldSetting)
        {
            if ((newSetting.SourceSettingDataModel.SelectedFileType != null && newSetting.SourceSettingDataModel.SelectedEncryptionType != null) || newSetting.UseEmbeddedDefaultDataSetting)
            {
                foreach (var item in items)
                {
                    if (newSetting.UseEncryption)
                    {
                        item.Password = await PasswordEncryption(item.Password, newSetting, oldSetting);
                        newSetting.SourceSettingDataModel.SymetricKey = _key;
                    }
                    else if (oldSetting.UseEncryption || newSetting.UseEmbeddedDefaultDataSetting)
                    {
                        if (oldSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric rijndael")
                        {
                            item.Password = await RijndaelDecryptPassword(item.Password, newSetting, oldSetting);
                            newSetting.SourceSettingDataModel.SymetricKey = "";
                        }
                        else if (oldSetting.SourceSettingDataModel.SelectedEncryptionType.ToLower() == "symetric aes")
                        {
                            item.Password = await AESDecryptPassword(item.Password, newSetting, oldSetting);
                            newSetting.SourceSettingDataModel.SymetricKey = "";
                        }
                    }
                }

                if (newSetting.SourceSettingDataModel.SelectedFileType.ToLower() == "json")
                {
                    await _jsonService.WriteOutADataListRows(newSetting.SourceSettingDataModel.FolderPath, newSetting.SourceSettingDataModel.GetFileNameWithExtention(), items);
                }
                else if (newSetting.SourceSettingDataModel.SelectedFileType.ToLower() == "txt")
                {
                    var dataRows = items.Select(i => i.ToWriteOutData()).ToList();
                    await _txtService.WriteOutADataRows(newSetting.SourceSettingDataModel.FolderPath, newSetting.SourceSettingDataModel.GetFileNameWithExtention(), dataRows);
                }
            }

            return newSetting;
        }
    }
}
