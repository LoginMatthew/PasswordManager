using System.IO;
using PasswordManager.Data.Services.IServices;

namespace PasswordManager.Data.Services
{
    /// <summary>
    /// Use to handle setting and password files
    /// </summary>
    public class FileTXTService : IFileTXTService
    {
        private static void ArgumentCheck(string folderName, string fileNameWithExtension, object data)
        {
            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentNullException(nameof(folderName));
            if (string.IsNullOrWhiteSpace(fileNameWithExtension))
                throw new ArgumentNullException(nameof(fileNameWithExtension));
            if (data == null)
                throw new ArgumentNullException(nameof(data));
        }

        private static string GetFullPath(string folderName, string fileNameWithExtension) => Path.Combine(folderName, fileNameWithExtension);

        private Task ReplaceWithTempFile(string folderName, string fileNameWithExtension)
        {
            string filePath = GetFullPath(folderName, fileNameWithExtension);
            string tempPath = GetFullPath(folderName, "Temp_" + fileNameWithExtension);

            if (File.Exists(filePath))
                File.Delete(filePath);

            File.Move(tempPath, filePath);

            return Task.CompletedTask;
        }

        public async Task WriteOutADataRow(string folderName, string fileNameWithExtension, string datastream)
        {
            ArgumentCheck(folderName, fileNameWithExtension, datastream);
            HandlerFolderFile.CheckFolderStructuresWithUniqueName(folderName);

            string filePath = GetFullPath(folderName, fileNameWithExtension);

            if (!HandlerFolderFile.IsFileExistInGivenFolderWithFullPath(filePath))
                using (File.Create(filePath)) { }

            using var writer = new StreamWriter(filePath, append: true);
            await writer.WriteLineAsync(datastream);
        }

        public async Task WriteOutADataRows(string folderName, string fileNameWithExtension, IEnumerable<string> datastreams)
        {
            ArgumentCheck(folderName, fileNameWithExtension, datastreams);
            HandlerFolderFile.CheckFolderStructuresWithUniqueName(folderName);

            string filePath = GetFullPath(folderName, fileNameWithExtension);

            if (File.Exists(filePath))
                File.Delete(filePath);

            using var writer = new StreamWriter(filePath, append: false);
            foreach (var item in datastreams)
                await writer.WriteLineAsync(item);
        }

        public async Task<IEnumerable<string>> GetDataRows(string folderName, string fileNameWithExtension)
        {
            HandlerFolderFile.CheckFolderStructuresWithUniqueName(folderName);
            string filePath = GetFullPath(folderName, fileNameWithExtension);

            if (!HandlerFolderFile.IsFileExistInGivenFolderWithFullPath(filePath))
                using (File.Create(filePath)) { }

            var dataRows = new List<string>();
            using var reader = new StreamReader(filePath);
            string? rowData;
            while ((rowData = await reader.ReadLineAsync()) != null)
            {
                dataRows.Add(rowData);
            }

            return dataRows;
        }

        public async Task DeleteADataRow(string folderName, string fileNameWithExtension, string firstColumn)
        {
            if (string.IsNullOrWhiteSpace(firstColumn))
                throw new ArgumentNullException(nameof(firstColumn));

            string filePath = GetFullPath(folderName, fileNameWithExtension);
            string tempPath = GetFullPath(folderName, "Temp_" + fileNameWithExtension);

            using (var reader = new StreamReader(filePath))
            using (var writer = new StreamWriter(tempPath))
            {
                string? rowData;
                while ((rowData = await reader.ReadLineAsync()) != null)
                {
                    if (rowData.Split(";")[0] == firstColumn)
                        continue;

                    await writer.WriteLineAsync(rowData);
                }
            }

            await ReplaceWithTempFile(folderName, fileNameWithExtension);
        }

        public async Task UpdateADataRow(string folderName, string fileNameWithExtension, string firstColumn, string replaceRowData)
        {
            if (string.IsNullOrWhiteSpace(firstColumn) || string.IsNullOrWhiteSpace(replaceRowData))
                throw new ArgumentNullException();

            string filePath = GetFullPath(folderName, fileNameWithExtension);
            string tempPath = GetFullPath(folderName, "Temp_" + fileNameWithExtension);

            using (var reader = new StreamReader(filePath))
            using (var writer = new StreamWriter(tempPath))
            {
                string? rowData;
                while ((rowData = await reader.ReadLineAsync()) != null)
                {
                    if (rowData.Split(";")[0] == firstColumn)
                        await writer.WriteLineAsync(replaceRowData);
                    else
                        await writer.WriteLineAsync(rowData);
                }
            }

            await ReplaceWithTempFile(folderName, fileNameWithExtension);
        }
    }
}
