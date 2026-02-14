
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Services
{
    public interface IZIPService
    {
        Task<bool> CompressDataFile(string selectedFolder, SettingModel settingModel);
        Task<bool> DeCompressData(string filePath, SettingModel settingModel);
    }
}
