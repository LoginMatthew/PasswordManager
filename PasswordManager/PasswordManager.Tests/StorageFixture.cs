using PasswordManager.Data.Services;
using PasswordManager.Data.Services.Encryption;
using PasswordManager.Data.Utilities;
using PasswordManager.Domain.Models;
using PasswordManager.Services.Encryption;
using PasswordManager.Services.Encryption.PasswordManager.Services.Encryption;
using System.IO;
using System.Security.Cryptography;

namespace PasswordManager.Tests
{
    internal sealed class StorageFixture : IDisposable
    {
        public static readonly DateTime CreatedAt = new DateTime(2024, 6, 17, 13, 45, 32);

        public StorageFixture()
        {
            Root = Directory.CreateTempSubdirectory("PasswordManager.Tests.").FullName;
            Storage = new PasswordStorage(
                new FileJSONService<PasswordModel>(), new FileTXTService(), new AesEncryptionService(),
                new RijndaelEncryptionService(), new RandomGenerator(), Session);
        }

        public string Root { get; }
        public VaultSession Session { get; } = new();
        public PasswordStorage Storage { get; }
        public FileJSONService<SettingModel> SettingsFiles { get; } = new();

        public SettingModel CreateSettings(string format, string fileName, string? masterPassword = null)
        {
            var settings = new SettingModel(new SettingDataModel(fileName, format, Path.Combine(Root, "Pwd Files"), null, null, "blue"))
            {
                Theme = "blue",
                UseEncryption = masterPassword is not null
            };

            if (masterPassword is not null)
            {
                var (protection, key) = VaultSession.Create(masterPassword);

                try
                {
                    settings.MasterPassword = protection;
                    Session.Activate(protection, key);
                }
                finally
                {
                    CryptographicOperations.ZeroMemory(key);
                }
            }

            return settings;
        }

        public async Task InitializeVault(SettingModel settings)
        {
            if (settings.MasterPassword is null)
            {
                await Storage.EnsureExists(settings);

                return;
            }

            var previous = new SettingModel();
            await Storage.Migrate([], settings, previous);
        }

        public static PasswordModel CreateEntry(int id, string name, string password)
        {
            return new PasswordModel(id, $"https://{name}.example.test", password, CreatedAt,
                $"{name}@example.test", "test account", "Synthetic test entry");
        }

        public void Dispose()
        {
            Session.Dispose();
            Directory.Delete(Root, recursive: true);
        }
    }
}
