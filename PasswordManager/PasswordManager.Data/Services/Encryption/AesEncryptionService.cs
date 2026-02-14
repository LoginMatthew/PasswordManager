
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PasswordManager.Services.Encryption
{
    using global::PasswordManager.Data.Services.Encryption;
    using System.IO;
    using System.Security.Cryptography;
    using System.Text;

    namespace PasswordManager.Services.Encryption
    {
        /// <summary>
        /// This class is able to encrypt and decrypt data using AES symmetric encryption.
        /// </summary>
        public class AesEncryptionService : IAesEncryptionService
        {
            public async Task<string> EncryptString(string plainText, string key)
            {
                // Check key length (16, 24 or 32 bytes)
                byte[] keyBytes = Encoding.UTF8.GetBytes(key);

                if (!(keyBytes.Length == 16 || keyBytes.Length == 24 || keyBytes.Length == 32))
                    throw new ArgumentException("AES key must be 16, 24, or 32 bytes long.");

                // Generate random IV
                using var aes = Aes.Create();
                aes.Key = keyBytes;
                aes.GenerateIV();

                using var memoryStream = new MemoryStream();
                using (var cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                using (var streamWriter = new StreamWriter(cryptoStream))
                {
                    await streamWriter.WriteAsync(plainText);
                }

                // Prepend IV to the encrypted data
                byte[] encrypted = memoryStream.ToArray();
                byte[] result = new byte[aes.IV.Length + encrypted.Length];
                Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
                Buffer.BlockCopy(encrypted, 0, result, aes.IV.Length, encrypted.Length);

                return Convert.ToBase64String(result);
            }

            public async Task<string> DecryptString(string encryptedData, string key)
            {
                byte[] fullCipher = Convert.FromBase64String(encryptedData);

                byte[] keyBytes = Encoding.UTF8.GetBytes(key);

                if (!(keyBytes.Length == 16 || keyBytes.Length == 24 || keyBytes.Length == 32))
                    throw new ArgumentException("AES key must be 16, 24, or 32 bytes long.");

                using var aes = Aes.Create();
                aes.Key = keyBytes;

                // IV is the first 16 bytes
                byte[] iv = new byte[aes.BlockSize / 8];
                byte[] cipher = new byte[fullCipher.Length - iv.Length];
                Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
                Buffer.BlockCopy(fullCipher, iv.Length, cipher, 0, cipher.Length);

                aes.IV = iv;

                using var memoryStream = new MemoryStream(cipher);
                using var cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
                using var streamReader = new StreamReader(cryptoStream);

                return await streamReader.ReadToEndAsync();
            }
        }
    }

}
