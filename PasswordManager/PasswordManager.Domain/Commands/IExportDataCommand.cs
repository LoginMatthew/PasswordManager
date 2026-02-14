using PasswordManager.Domain.Models;

namespace PasswordManager.Domain.Commands
{
    public interface IExportDataCommand
    {
        Task<bool> Execute(SettingModel setting, string selectedFolderPath);
    }
}
