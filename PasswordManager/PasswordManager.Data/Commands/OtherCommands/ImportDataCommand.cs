
using PasswordManager.Data.Constants;
using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;
using PasswordManager.Services.Encryption;

namespace PasswordManager.Data.Commands.OtherCommands
{
    public class ImportDataCommand : IImportDataCommand
    {
        private readonly IZIPService _zipService;

        public ImportDataCommand(IZIPService zipService)
        {
            _zipService = zipService ?? throw new ArgumentNullException(nameof(zipService));
        }

        public async Task<ArchiveImportResult> Execute(string selectedFolder, SettingModel settingModel, string? password = null)
        {
            // Decompress data from the selected folder
            return await _zipService.DeCompressData(selectedFolder, settingModel, password);
        }
    }
}
