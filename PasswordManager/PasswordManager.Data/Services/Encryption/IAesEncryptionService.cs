using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Data.Services.Encryption
{
    public interface IAesEncryptionService
    {
        Task<string> EncryptString(string plainText, string key);
        Task<string> DecryptString(string encryptedData, string key);
    }
}
