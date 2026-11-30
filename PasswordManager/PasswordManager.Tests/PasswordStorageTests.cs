using PasswordManager.Domain.Models;
using Xunit;

namespace PasswordManager.Tests
{
    public class PasswordStorageTests
    {
        [Theory]
        [InlineData("JSON", false)]
        [InlineData("TXT", false)]
        [InlineData("SQLite", false)]
        [InlineData("JSON", true)]
        [InlineData("TXT", true)]
        [InlineData("SQLite", true)]
        public async Task AddUpdateAndDelete_PreserveTheOtherEntries(string format, bool protectedVault)
        {
            using var fixture = new StorageFixture();
            var settings = fixture.CreateSettings(format, "vault", protectedVault ? "sample-master" : null);
            await fixture.InitializeVault(settings);

            var editedEntry = StorageFixture.CreateEntry(0, "edited", "original-secret");
            var untouchedEntry = StorageFixture.CreateEntry(0, "untouched", "keep-this-secret");
            var deletedEntry = StorageFixture.CreateEntry(0, "deleted", "remove-this-secret");
            await fixture.Storage.Add(editedEntry, settings);
            await fixture.Storage.Add(untouchedEntry, settings);
            await fixture.Storage.Add(deletedEntry, settings);

            editedEntry.Password = "new secret; Árvíztűrő 🔑";
            await fixture.Storage.Update(editedEntry, settings);
            await fixture.Storage.Delete(deletedEntry.Id, settings);

            var saved = await fixture.Storage.Read(settings);
            Assert.Collection(saved.OrderBy(entry => entry.Id),
                entry =>
                {
                    Assert.Equal(editedEntry.Id, entry.Id);
                    Assert.Equal(editedEntry.Password, entry.Password);
                    Assert.Equal(editedEntry.CreationDate, entry.CreationDate);
                },
                entry =>
                {
                    Assert.Equal(untouchedEntry.Id, entry.Id);
                    Assert.Equal(untouchedEntry.Password, entry.Password);
                });
        }

        [Theory]
        [InlineData("JSON")]
        [InlineData("TXT")]
        [InlineData("SQLite")]
        public async Task EnablingAndRemovingMasterPassword_PreservePasswords(string format)
        {
            using var fixture = new StorageFixture();
            var plain = fixture.CreateSettings(format, "plain");
            var entry = StorageFixture.CreateEntry(0, "entry", "synthetic secret; spaces");
            await fixture.Storage.Add(entry, plain);

            var protectedSettings = fixture.CreateSettings(format, "protected", "sample-master");
            await fixture.Storage.Migrate(await fixture.Storage.Read(plain), protectedSettings, plain);
            var restored = fixture.CreateSettings(format, "restored");
            await fixture.Storage.Migrate(await fixture.Storage.Read(protectedSettings), restored, protectedSettings);

            var restoredEntry = Assert.Single(await fixture.Storage.Read(restored));
            Assert.Equal(entry.Id, restoredEntry.Id);
            Assert.Equal(entry.Password, restoredEntry.Password);
            Assert.Equal(entry.Site, restoredEntry.Site);
        }
    }
}
