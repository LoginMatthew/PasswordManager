
using PasswordManager.Data.Constants;
using PasswordManager.Domain.Models;
using System.IO;
using System.IO.Compression;

namespace PasswordManager.Data.Services
{   
    public class ZIPService : IZIPService
    {
        public ZIPService() {  }

        public async Task<bool> CompressDataFile(string selectedFolder, SettingModel settingModel)
        {
            try
            {
                string archiveFileName = Path.Combine(selectedFolder,
                    $"{GlobalConstant.FileZipName}-{DateTime.Now:yyyy.MM.dd.HH.mm.ss}.zip");

                if (File.Exists(archiveFileName))
                    File.Delete(archiveFileName);

                string sourcePasswordFile = Path.Combine(
                    settingModel.SourceSettingDataModel.FolderPath,
                    $"{settingModel.SourceSettingDataModel.FileName}.{settingModel.SourceSettingDataModel.SelectedFileType.ToLower()}");

                string sourceSettingFile = Path.Combine(
                    GlobalConstant.SettingFolderName,
                    GlobalConstant.SettingFileName);

                using var archive = ZipFile.Open(archiveFileName, ZipArchiveMode.Update);

                string pwdEntryPath = Path.Combine("Pwd Files", Path.GetFileName(sourcePasswordFile));
                var entryPwd = archive.CreateEntry(pwdEntryPath, CompressionLevel.Optimal);

                using (var filePwd = File.OpenRead(sourcePasswordFile))
                using (var entryStream = entryPwd.Open())
                {
                    await filePwd.CopyToAsync(entryStream);
                }

                string settingEntryPath = Path.Combine("Setting", Path.GetFileName(sourceSettingFile));
                var entrySetting = archive.CreateEntry(settingEntryPath, CompressionLevel.Optimal);

                using (var fileSetting = File.OpenRead(sourceSettingFile))
                using (var entryStream = entrySetting.Open())
                {
                    await fileSetting.CopyToAsync(entryStream);
                }

                return true;
            }
            catch
            {
                throw;
            }
        }


        public async Task<bool> DeCompressData(string filePath, SettingModel settingModel)
        {
            try
            {
                // Clean up existing directories before extraction
                if (Directory.Exists(settingModel.SourceSettingDataModel.FolderPath))
                    Directory.Delete(settingModel.SourceSettingDataModel.FolderPath, true);

                if (Directory.Exists(GlobalConstant.SettingFolderName))
                    Directory.Delete(GlobalConstant.SettingFolderName, true);

                using var archive = await Task.Run(() => ZipFile.OpenRead(filePath));

                foreach (var entry in archive.Entries)
                {
                    // Ensure target directory exists
                    string targetDirectory = Path.GetDirectoryName(entry.FullName) ?? string.Empty;

                    if (!string.IsNullOrEmpty(targetDirectory) && !Directory.Exists(targetDirectory))
                        Directory.CreateDirectory(targetDirectory);

                    // Extract entry to file
                    entry.ExtractToFile(entry.FullName, overwrite: true);
                }

                return true;
            }
            catch
            {
                throw;
            }
        }

        public bool DeCompressData_Ok(string filePath, SettingModel settingModel)
        {
            try
            {
                // Clean up existing directories before extraction
                if (Directory.Exists(settingModel.SourceSettingDataModel.FolderPath))
                    Directory.Delete(settingModel.SourceSettingDataModel.FolderPath, true);

                if (Directory.Exists(GlobalConstant.SettingFolderName))
                    Directory.Delete(GlobalConstant.SettingFolderName, true);

                using var archive = ZipFile.OpenRead(filePath);
                foreach (var entry in archive.Entries)
                {
                    string targetDirectory = Path.GetDirectoryName(entry.FullName) ?? string.Empty;

                    if (!string.IsNullOrEmpty(targetDirectory) && !Directory.Exists(targetDirectory))
                        Directory.CreateDirectory(targetDirectory);

                    entry.ExtractToFile(entry.FullName, overwrite: true);
                }

                return true;
            }
            catch
            {
                throw;
            }
        }
    }
}
