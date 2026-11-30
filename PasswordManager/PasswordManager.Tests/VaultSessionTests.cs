using PasswordManager.Data.Services.Encryption;
using System.Security.Cryptography;
using Xunit;

namespace PasswordManager.Tests
{
    public class VaultSessionTests
    {
        [Fact]
        public void Unlock_RejectsWrongMasterPassword()
        {
            using var fixture = new StorageFixture();
            var settings = fixture.CreateSettings("JSON", "vault", "sample-master");
            fixture.Session.Dispose();

            Assert.False(fixture.Session.Unlock("wrong-master", settings.MasterPassword!));
        }

        [Fact]
        public void Dispose_PreventsDecryptingPreviouslyUnlockedData()
        {
            using var fixture = new StorageFixture();
            var settings = fixture.CreateSettings("JSON", "vault", "sample-master");
            var protection = settings.MasterPassword!;
            byte[] ciphertext = fixture.Session.Encrypt(protection, "synthetic contents"u8, "test context"u8);

            fixture.Session.Dispose();

            Assert.Throws<CryptographicException>(() => fixture.Session.Decrypt(protection, ciphertext, "test context"u8));
        }
    }
}
