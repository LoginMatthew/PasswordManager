
using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.OtherCommands
{
    public class ExportDataCommand : IExportDataCommand
    {
        private readonly IZIPService _zipService;

        public ExportDataCommand(IZIPService zipService)
        {
            _zipService = zipService ?? throw new ArgumentNullException(nameof(zipService));
        }

        public async Task<bool> Execute(SettingModel setting, string selectedFolder)
        {
            return await _zipService.CompressDataFile(selectedFolder, setting);
        }
    }
}
