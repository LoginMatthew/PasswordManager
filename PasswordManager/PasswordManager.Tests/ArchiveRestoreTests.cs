using Microsoft.Data.Sqlite;
using PasswordManager.Data.Services;
using PasswordManager.Domain.Models;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Xunit;

namespace PasswordManager.Tests
{
    // The production ZIP service resolves its settings directory from the working directory.
    [CollectionDefinition("Archive storage", DisableParallelization = true)]
    public sealed class ArchiveStorageCollection
    {
    }

    [Collection("Archive storage")]
    public sealed class ArchiveRestoreTests : IDisposable
    {
        private const string SourceMaster = "backup-master";
        private const string CurrentMaster = "current-master";
        private const string SettingsDirectory = "Setting";
        private const string SettingsFile = "Setting.json";
        private readonly StorageFixture _fixture = new();
        private readonly string _previousDirectory = Directory.GetCurrentDirectory();
        private readonly ZIPService _archives;

        public ArchiveRestoreTests()
        {
            Directory.SetCurrentDirectory(_fixture.Root);
            _archives = new ZIPService(_fixture.Storage, _fixture.SettingsFiles);
        }

        [Theory]
        [InlineData("JSON")]
        [InlineData("TXT")]
        [InlineData("SQLite")]
        public async Task Restore_RequiresThePasswordUsedWhenTheBackupWasExported(string format)
        {
            string archive = await Export(format, SourceMaster);
            var current = await ConfigureCurrentVault(format, CurrentMaster);
            var cancellationToken = TestContext.Current.CancellationToken;
            byte[] originalSettings = await File.ReadAllBytesAsync(Path.Combine(SettingsDirectory, SettingsFile), cancellationToken);

            Assert.Equal(ArchiveImportResult.PasswordRequired, await _archives.DeCompressData(archive, current));
            Assert.Equal(ArchiveImportResult.WrongPassword, await _archives.DeCompressData(archive, current, CurrentMaster));
            Assert.Equal(originalSettings, await File.ReadAllBytesAsync(Path.Combine(SettingsDirectory, SettingsFile), cancellationToken));
            Assert.Equal("active-secret", Assert.Single(await _fixture.Storage.Read(current)).Password);

            Assert.Equal(ArchiveImportResult.Restored, await _archives.DeCompressData(archive, current, SourceMaster));

            var imported = Assert.IsType<SettingModel>(await _fixture.SettingsFiles.GetData(SettingsDirectory, SettingsFile));
            Assert.True(imported.UseEncryption);
            Assert.False(_fixture.Session.Unlock(CurrentMaster, imported.MasterPassword!));
            Assert.True(_fixture.Session.Unlock(SourceMaster, imported.MasterPassword!));
            Assert.Equal("backup-secret", Assert.Single(await _fixture.Storage.Read(imported)).Password);
        }

        [Theory]
        [InlineData("JSON")]
        [InlineData("TXT")]
        [InlineData("SQLite")]
        public async Task Restore_TamperedEncryptedDataLeavesCurrentVaultReadable(string format)
        {
            string archive = await Export(format, SourceMaster);
            string tamperedArchive = await TamperWithEncryptedData(archive, format);
            var current = await ConfigureCurrentVault(format, CurrentMaster);
            string currentPath = PasswordStorage.GetPath(current);
            var cancellationToken = TestContext.Current.CancellationToken;
            byte[] originalSettings = await File.ReadAllBytesAsync(Path.Combine(SettingsDirectory, SettingsFile), cancellationToken);
            byte[] originalData = await File.ReadAllBytesAsync(currentPath, cancellationToken);
            string[] originalFiles = Directory.GetFiles(Path.GetDirectoryName(currentPath)!).Order().ToArray();

            await Assert.ThrowsAnyAsync<CryptographicException>(
                () => _archives.DeCompressData(tamperedArchive, current, SourceMaster));

            Assert.Equal(originalSettings, await File.ReadAllBytesAsync(Path.Combine(SettingsDirectory, SettingsFile), cancellationToken));
            Assert.Equal(originalData, await File.ReadAllBytesAsync(currentPath, cancellationToken));
            Assert.Equal(originalFiles, Directory.GetFiles(Path.GetDirectoryName(currentPath)!).Order().ToArray());
            Assert.Equal("active-secret", Assert.Single(await _fixture.Storage.Read(current)).Password);
        }

        [Theory]
        [InlineData("JSON")]
        [InlineData("TXT")]
        [InlineData("SQLite")]
        public async Task Restore_ValidPlainBackupRestoresEntriesWithoutAPassword(string format)
        {
            string archive = await Export(format, null);
            var current = await ConfigureCurrentVault(format, null);

            Assert.Equal(ArchiveImportResult.Restored, await _archives.DeCompressData(archive, current));

            var imported = Assert.IsType<SettingModel>(await _fixture.SettingsFiles.GetData(SettingsDirectory, SettingsFile));
            Assert.Null(imported.MasterPassword);
            Assert.Equal("backup-secret", Assert.Single(await _fixture.Storage.Read(imported)).Password);
        }

        private async Task<string> Export(string format, string? password)
        {
            var source = _fixture.CreateSettings(format, "backup", password);
            await _fixture.InitializeVault(source);
            await _fixture.Storage.Add(StorageFixture.CreateEntry(0, "backup", "backup-secret"), source);
            await SaveSettings(source);
            string folder = Path.Combine(_fixture.Root, "Backups");
            Directory.CreateDirectory(folder);
            await _archives.CompressDataFile(folder, source);

            return Assert.Single(Directory.GetFiles(folder, "*.zip"));
        }

        private async Task<SettingModel> ConfigureCurrentVault(string format, string? password)
        {
            var current = _fixture.CreateSettings(format, "active", password);
            await _fixture.InitializeVault(current);
            await _fixture.Storage.Add(StorageFixture.CreateEntry(0, "active", "active-secret"), current);
            await SaveSettings(current);

            return current;
        }

        private Task SaveSettings(SettingModel settings)
            => _fixture.SettingsFiles.WriteOutADataRow(SettingsDirectory, SettingsFile, settings, true);

        private async Task<string> TamperWithEncryptedData(string archivePath, string format)
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            string tamperedPath = Path.Combine(_fixture.Root, "tampered.zip");
            using var original = ZipFile.OpenRead(archivePath);
            using var modified = ZipFile.Open(tamperedPath, ZipArchiveMode.Create);
            foreach (var entry in original.Entries)
            {
                using var destination = modified.CreateEntry(entry.FullName).Open();
                using var source = entry.Open();
                using var contents = new MemoryStream();
                await source.CopyToAsync(contents, cancellationToken);
                byte[] bytes = contents.ToArray();

                if (entry.Name != SettingsFile)
                    bytes = await ChangeEncryptedBytes(format, bytes);
                await destination.WriteAsync(bytes, cancellationToken);
            }

            return tamperedPath;
        }

        private async Task<byte[]> ChangeEncryptedBytes(string format, byte[] bytes)
        {
            if (format == "SQLite")
            {
                var cancellationToken = TestContext.Current.CancellationToken;
                string databasePath = Path.Combine(_fixture.Root, "tampered.sqlite");
                await File.WriteAllBytesAsync(databasePath, bytes, cancellationToken);
                using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder
                {
                    DataSource = databasePath,
                    Mode = SqliteOpenMode.ReadWrite,
                    Pooling = false
                }.ToString()))
                {
                    connection.Open();
                    using var command = connection.CreateCommand();
                    command.CommandText = "UPDATE password_entries SET payload = zeroblob(length(payload))";
                    command.ExecuteNonQuery();
                }

                return await File.ReadAllBytesAsync(databasePath, cancellationToken);
            }

            byte[] encrypted = format == "JSON"
                ? JsonSerializer.Deserialize<byte[]>(bytes)!
                : Convert.FromBase64String(Encoding.ASCII.GetString(bytes));
            encrypted[^1] ^= 1;

            return format == "JSON"
                ? JsonSerializer.SerializeToUtf8Bytes(encrypted)
                : Encoding.ASCII.GetBytes(Convert.ToBase64String(encrypted));
        }

        public void Dispose()
        {
            Directory.SetCurrentDirectory(_previousDirectory);
            _fixture.Dispose();
        }
    }
}
