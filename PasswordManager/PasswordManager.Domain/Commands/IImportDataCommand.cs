using PasswordManager.Domain.Models;

namespace PasswordManager.Domain.Commands
{
    public interface IImportDataCommand
    {
        Task<bool> Execute(string selectedFolderPath, SettingModel settingModel);
    }
}
