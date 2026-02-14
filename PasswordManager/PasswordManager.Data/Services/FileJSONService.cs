using PasswordManager.Domain.Models;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace PasswordManager.Data.Services
{
    public class FileJSONService<T> : IFileJSONService<T> where T : BaseModel
    {
        private static readonly JsonSerializerOptions DefaultOptions = new()
        {
            WriteIndented = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };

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

        public async Task WriteOutADataRow(string folderName, string fileNameWithExtension, T data, bool createNewFile = false)
        {
            ArgumentCheck(folderName, fileNameWithExtension, data);
            HandlerFolderFile.CheckFolderStructuresWithUniqueName(folderName);

            string filePath = GetFullPath(folderName, fileNameWithExtension);
            var dataList = new List<T>();

            if (File.Exists(filePath) && !createNewFile)
            {
                dataList = (await GetDataRows(folderName, fileNameWithExtension)).ToList();
            }

            dataList.Add(data);

            using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await JsonSerializer.SerializeAsync(fileStream, dataList, DefaultOptions);
        }

        public async Task WriteOutADataListRows(string folderName, string fileNameWithExtension, List<T> dataList)
        {
            ArgumentCheck(folderName, fileNameWithExtension, dataList);
            HandlerFolderFile.CheckFolderStructuresWithUniqueName(folderName);

            string filePath = GetFullPath(folderName, fileNameWithExtension);

            using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await JsonSerializer.SerializeAsync(fileStream, dataList, DefaultOptions);
        }

        public async Task<IEnumerable<T>> GetDataRows(string folderName, string fileNameWithExtension)
        {
            HandlerFolderFile.CheckFolderStructuresWithUniqueName(folderName);
            string filePath = GetFullPath(folderName, fileNameWithExtension);

            if (!File.Exists(filePath))
                return new List<T>();

            using var fileStream = File.OpenRead(filePath);
            return await JsonSerializer.DeserializeAsync<List<T>>(fileStream, DefaultOptions) ?? new List<T>();
        }

        public async Task<T?> GetData(string folderName, string fileNameWithExtension)
        {
            var rows = await GetDataRows(folderName, fileNameWithExtension);
            return rows.FirstOrDefault();
        }

        public async Task UpdateADataRow(string folderName, string fileNameWithExtension, T data)
        {
            var dataRows = (await GetDataRows(folderName, fileNameWithExtension)).ToList();

            var idValue = data.GetType().GetProperty("Id")?.GetValue(data)?.ToString();
            var existing = dataRows.FirstOrDefault(x =>
                x.GetType().GetProperty("Id")?.GetValue(x)?.ToString() == idValue);

            if (existing != null)
                dataRows.Remove(existing);

            dataRows.Add(data);

            await WriteOutADataListRows(folderName, fileNameWithExtension, dataRows);
        }

        public async Task DeleteADataRow(string folderName, string fileNameWithExtension, string id)
        {
            var dataRows = (await GetDataRows(folderName, fileNameWithExtension))
                .Where(x => x.GetType().GetProperty("Id")?.GetValue(x)?.ToString() != id)
                .ToList();

            await WriteOutADataListRows(folderName, fileNameWithExtension, dataRows);
        }
    }
}
