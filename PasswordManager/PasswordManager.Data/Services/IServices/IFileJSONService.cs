
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Services
{
    public interface IFileJSONService<T> where T : BaseModel
    {
       Task WriteOutADataRow(string folderName, string fileNameWithExtension, T data, bool cerateNewFile = false);
        Task WriteOutADataListRows(string folderName, string fileNameWithExtension, List<T> dataList);
        Task<IEnumerable<T>> GetDataRows(string folderName, string fileNameWithExtension);
        Task<T> GetData(string folderName, string fileNameWithExtension);
        Task UpdateADataRow(string folderName, string fileNameWithExtension, T data);
        Task DeleteADataRow(string folderName, string fileNameWithExtension, string id);
    }
}
