
using PasswordManager.Data.Constants;
using PasswordManager.Data.Services.Encryption;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PasswordManager.Services.Encryption
{
    public class RijndaelEncryptionService : IRijndaelEncryptionService
    {
        private Rijndael GetRijndaelEncryptionAlgorithm(string key)
        {
            Rijndael rijAlg = Rijndael.Create();
            rijAlg.Key = Encoding.UTF8.GetBytes(key);
            rijAlg.IV = Encoding.UTF8.GetBytes(GlobalConstant.EncryptionDecrytionWithRijndaelSymmetricPrivateKey);
            return rijAlg;
        }

        private async Task<string> EncryptDataToString<T>(T data, Rijndael inputRijAlg)
        {
            byte[] plainText = await ToByteArray<T>(data);

            ICryptoTransform encryptor = inputRijAlg.CreateEncryptor(inputRijAlg.Key, inputRijAlg.IV);
            using var msEncrypt = new MemoryStream();

            using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
            {
                await csEncrypt.WriteAsync(plainText);
            }

            return Convert.ToBase64String(msEncrypt.ToArray());
        }

        private async Task<T> DeryptDataFromByteArray<T>(string encryptedData, Rijndael rijAlg)
        {
            if (string.IsNullOrEmpty(encryptedData))
                throw new ArgumentNullException(nameof(encryptedData), "encryptedData is null");

            string fileContents = DecryptStringFromBytes(Convert.FromBase64String(encryptedData), rijAlg);
            return JsonSerializer.Deserialize<T>(fileContents);
        }

        private async Task<byte[]> ToByteArray<T>(T obj)
        {
            if (obj == null)
                return null;

            return JsonSerializer.SerializeToUtf8Bytes<T>(obj);
        }

        private string DecryptStringFromBytes(byte[] cipherText, Rijndael inputRijAlg)
        {
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException(nameof(cipherText), "cipherText is null!");

            ICryptoTransform decryptor = inputRijAlg.CreateDecryptor(inputRijAlg.Key, inputRijAlg.IV);

            using var msDecrypt = new MemoryStream(cipherText);
            using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
            using var srDecrypt = new StreamReader(csDecrypt);

            return srDecrypt.ReadToEnd();
        }

        public async Task<string> EncryptWithKeyToString<T>(T data, string key)
        {
            return await EncryptDataToString<T>(data, GetRijndaelEncryptionAlgorithm(key));
        }

        public async Task<T> DeryptDataFromByteArray<T>(string encryptedData, string key)
        {
            return await DeryptDataFromByteArray<T>(encryptedData, GetRijndaelEncryptionAlgorithm(key));
        }
    }
}
