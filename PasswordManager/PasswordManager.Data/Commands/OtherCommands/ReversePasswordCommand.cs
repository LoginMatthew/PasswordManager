using PasswordManager.Data.Services.Encryption;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.OtherCommands
{
    public class ReversePasswordCommand : IReversePasswordCommand
    {
        private readonly IAesEncryptionService _aesService;
        private readonly IRijndaelEncryptionService _rijndaelService;

        public ReversePasswordCommand(
            IAesEncryptionService aesService,
            IRijndaelEncryptionService rijndaelService)
        {
            _aesService = aesService;
            _rijndaelService = rijndaelService;
        }

        public async Task<string> Execute(string item, SettingModel setting)
        {
            if (setting?.SourceSettingDataModel == null)
                throw new ArgumentNullException(nameof(setting), "Setting or SourceSettingDataModel is null");

            string encryptionType = setting.SourceSettingDataModel.SelectedEncryptionType?.ToLower();

            if (string.IsNullOrWhiteSpace(encryptionType))
                throw new InvalidOperationException("No encryption type selected");

            return encryptionType switch
            {
                "symetric rijndael" => await _rijndaelService.DeryptDataFromByteArray<string>(
                    item, setting.SourceSettingDataModel.SymetricKey),

                "symetric aes" => await _aesService.DecryptString(
                    item, setting.SourceSettingDataModel.SymetricKey),

                _ => throw new NotSupportedException($"Unsupported encryption type: {encryptionType}")
            };
        }
    }
}
