using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Data.Services.Encryption
{
    public interface IRijndaelEncryptionService
    {
        Task<string> EncryptWithKeyToString<T>(T data, string key);
        Task<T> DeryptDataFromByteArray<T>(string encryptedData, string key);
    }
}
