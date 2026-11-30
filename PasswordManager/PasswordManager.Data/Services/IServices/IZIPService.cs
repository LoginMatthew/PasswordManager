
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Services
{
    public interface IZIPService
    {
        Task<bool> CompressDataFile(string selectedFolder, SettingModel settingModel);
        Task<ArchiveImportResult> DeCompressData(string filePath, SettingModel settingModel, string? password = null);
    }
}
