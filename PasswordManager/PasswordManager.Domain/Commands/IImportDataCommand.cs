using PasswordManager.Domain.Models;

namespace PasswordManager.Domain.Commands
{
    public interface IImportDataCommand
    {
        Task<ArchiveImportResult> Execute(string selectedFolderPath, SettingModel settingModel, string? password = null);
    }
}
