using PasswordManager.Data.Services.Encryption;
using PasswordManager.Data.Services.IServices;
using PasswordManager.Data.Utilities;
using PasswordManager.Domain.Models;
using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace PasswordManager.Data.Services
{
    public sealed class PasswordStorage
    {
        private const string JsonTextPrefix = "json:";

        private readonly IFileJSONService<PasswordModel> _json;
        private readonly IFileTXTService _text;
        private readonly IAesEncryptionService _aes;
        private readonly IRijndaelEncryptionService _rijndael;
        private readonly IRandomGenerator _random;
        private readonly VaultSession _session;

        private static ReadOnlySpan<byte> DocumentContext => "PasswordManager document v1"u8;

        public PasswordStorage(
            IFileJSONService<PasswordModel> json,
            IFileTXTService text,
            IAesEncryptionService aes,
            IRijndaelEncryptionService rijndael,
            IRandomGenerator random,
            VaultSession session)
        {
            this._json = json;
            this._text = text;
            this._aes = aes;
            this._rijndael = rijndael;
            this._random = random;
            this._session = session;
        }

        public Task<List<PasswordModel>> Read(SettingModel setting) => Read(setting, _session);

        public async Task<SettingModel> Add(PasswordModel item, SettingModel setting)
        {
            var existing = await Read(setting);
            item.Id = checked(existing.Select(entry => entry.Id).DefaultIfEmpty(0).Max() + 1);
            var saved = WithPassword(item, await EncryptLegacy(item.Password, setting));

            if (IsSqlite(setting))
            {
                SqlitePasswordStorage.Add(GetPath(setting), saved.Id, EncodeRow(setting, saved));
            }
            else
            {
                existing.Add(saved);
                await Write(setting, existing);
            }

            return setting;
        }

        public async Task Update(PasswordModel item, SettingModel setting)
        {
            DemandUnlocked(setting);
            var saved = WithPassword(item, await EncryptLegacy(item.Password, setting));

            if (IsSqlite(setting))
            {
                SqlitePasswordStorage.Update(GetPath(setting), saved.Id, EncodeRow(setting, saved));

                return;
            }

            var existing = await Read(setting);
            int index = existing.FindIndex(entry => entry.Id == item.Id);

            if (index < 0)
                throw new InvalidOperationException("The selected entry was not found.");

            existing[index] = saved;
            await Write(setting, existing);
        }

        public async Task Delete(int id, SettingModel setting)
        {
            if (IsSqlite(setting))
            {
                DemandUnlocked(setting);
                SqlitePasswordStorage.Delete(GetPath(setting), id);

                return;
            }

            var existing = await Read(setting);
            existing.RemoveAll(entry => entry.Id == id);
            await Write(setting, existing);
        }

        public async Task<SettingModel> Migrate(List<PasswordModel> items, SettingModel next, SettingModel previous)
        {
            if (next.UsesLegacyEncryption && string.IsNullOrEmpty(next.SourceSettingDataModel.SymetricKey))
                next.SourceSettingDataModel.SymetricKey = _random.GenerateLetters(16);

            var migrated = new List<PasswordModel>(items.Count);
            foreach (var entry in items)
            {
                string password = previous.UsesLegacyEncryption ? await DecryptLegacy(entry.Password, previous) : entry.Password;
                migrated.Add(WithPassword(entry, await EncryptLegacy(password, next)));
            }
            await Write(next, migrated);

            return next;
        }

        public async Task EnsureExists(SettingModel setting)
        {
            DemandUnlocked(setting);

            if (File.Exists(GetPath(setting)))
                return;

            if (setting.MasterPassword is not null)
                throw new FileNotFoundException("The protected data file is missing.");

            await Write(setting, []);
        }

        public async Task<string> DecryptLegacy(string password, SettingModel setting)
        {
            string key = setting.SourceSettingDataModel.SymetricKey
                ?? throw new InvalidDataException("The legacy encryption key is missing.");

            return setting.SourceSettingDataModel.SelectedEncryptionType?.ToLowerInvariant() switch
            {
                "symetric aes" => await _aes.DecryptString(password, key),
                "symetric rijndael" => await _rijndael.DeryptDataFromByteArray<string>(password, key),
                _ => throw new InvalidDataException("Invalid legacy encryption type.")
            };
        }

        public static string GetPath(SettingModel setting)
            => Path.Combine(setting.SourceSettingDataModel.FolderPath, setting.SourceSettingDataModel.GetFileNameWithExtention());

        public static void ValidateSettings(SettingModel setting)
        {
            var source = setting.SourceSettingDataModel ?? throw new InvalidDataException("Missing storage configuration.");

            if (!IsValidFileName(source.FileName) ||
                source.SelectedFileType?.ToLowerInvariant() is not ("json" or "txt" or "sqlite") ||
                string.IsNullOrWhiteSpace(source.FolderPath) ||
                (source.StorageRevision is not null && !Guid.TryParseExact(source.StorageRevision, "N", out _)))
            {
                throw new InvalidDataException("Invalid storage configuration.");
            }

            if (setting.UsesLegacyEncryption &&
                source.SelectedEncryptionType?.ToLowerInvariant() is not ("symetric aes" or "symetric rijndael"))
            {
                throw new InvalidDataException("Invalid legacy encryption configuration.");
            }

            if (setting.MasterPassword is not null)
            {
                VaultSession.Validate(setting.MasterPassword);

                if (!setting.UseEncryption || source.SymetricKey is not null || source.SelectedEncryptionType is not null)
                    throw new InvalidDataException("Invalid vault encryption configuration.");
            }
        }

        public static bool IsValidFileName(string? name)
            => !string.IsNullOrWhiteSpace(name) && name is not ("." or "..") &&
               name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && name == name.Trim() && !name.EndsWith('.');

        internal async Task ValidateRestoredArchive(SettingModel setting, VaultSession readSession)
        {
            var entries = await Read(setting, readSession);
            var ids = new HashSet<int>();
            foreach (var entry in entries)
            {
                if (entry is null || entry.Site is null || entry.Email is null || entry.Password is null || !ids.Add(entry.Id))
                    throw new InvalidDataException("Invalid password entry in the backup.");

                if (setting.UsesLegacyEncryption)
                    await DecryptLegacy(entry.Password, setting);
            }
        }

        private async Task<List<PasswordModel>> Read(SettingModel setting, VaultSession readSession)
        {
            if (setting.MasterPassword is { } requiredProtection)
                readSession.DemandUnlocked(requiredProtection);
            var source = setting.SourceSettingDataModel;
            string path = GetPath(setting);

            if (!File.Exists(path))
            {
                if (setting.MasterPassword is not null)
                    throw new FileNotFoundException("The protected data file is missing.", path);

                return [];
            }

            string format = source.SelectedFileType.ToLowerInvariant();

            if (format == "sqlite")
            {
                return SqlitePasswordStorage.Read(path)
                    .Select(row => DecodeRow(setting, row.Id, row.Payload, readSession)).ToList();
            }

            if (setting.MasterPassword is { } protection)
            {
                byte[] encrypted = format switch
                {
                    "json" => JsonSerializer.Deserialize<byte[]>(await File.ReadAllTextAsync(path)) ?? throw new InvalidDataException(),
                    "txt" => Convert.FromBase64String(await File.ReadAllTextAsync(path)),
                    _ => throw new NotSupportedException()
                };
                byte[] plaintext = readSession.Decrypt(protection, encrypted, DocumentContext);

                try
                {
                    return JsonSerializer.Deserialize<List<PasswordModel>>(plaintext) ?? throw new InvalidDataException();
                }
                finally
                {
                    CryptographicOperations.ZeroMemory(plaintext);
                }
            }

            return format switch
            {
                "json" => (await _json.GetDataRows(source.FolderPath, source.GetFileNameWithExtention())).ToList(),
                "txt" => (await _text.GetDataRows(source.FolderPath, source.GetFileNameWithExtention())).Select(ParseText).ToList(),
                _ => throw new NotSupportedException()
            };
        }

        private void DemandUnlocked(SettingModel setting)
        {
            if (setting.MasterPassword is { } protection)
                _session.DemandUnlocked(protection);
        }

        private async Task Write(SettingModel setting, List<PasswordModel> entries)
        {
            DemandUnlocked(setting);
            var source = setting.SourceSettingDataModel;
            string path = GetPath(setting);

            if (IsSqlite(setting))
            {
                SqlitePasswordStorage.Replace(path, entries.Select(entry => (entry.Id, EncodeRow(setting, entry))));

                return;
            }

            if (setting.MasterPassword is { } protection)
            {
                byte[] plaintext = JsonSerializer.SerializeToUtf8Bytes(entries);

                try
                {
                    byte[] encrypted = _session.Encrypt(protection, plaintext, DocumentContext);

                    if (source.SelectedFileType.Equals("JSON", StringComparison.OrdinalIgnoreCase))
                        await AtomicFile.Write(path, stream => JsonSerializer.SerializeAsync(stream, encrypted));
                    else
                        await AtomicFile.Write(path, stream => stream.WriteAsync(System.Text.Encoding.ASCII.GetBytes(
                            Convert.ToBase64String(encrypted))).AsTask());
                }
                finally
                {
                    CryptographicOperations.ZeroMemory(plaintext);
                }

                return;
            }

            if (source.SelectedFileType.Equals("JSON", StringComparison.OrdinalIgnoreCase))
            {
                await _json.WriteOutADataListRows(source.FolderPath, source.GetFileNameWithExtention(), entries);

                return;
            }

            await AtomicFile.Write(path, async stream =>
            {
                using var writer = new StreamWriter(stream, leaveOpen: true);
                foreach (var entry in entries)
                    await writer.WriteLineAsync(FormatText(entry));
            });
        }

        private byte[] EncodeRow(SettingModel setting, PasswordModel entry)
        {
            byte[] payload = JsonSerializer.SerializeToUtf8Bytes(entry);

            if (setting.MasterPassword is not { } protection)
                return payload;

            try
            {
                Span<byte> context = stackalloc byte[sizeof(int)];
                BinaryPrimitives.WriteInt32LittleEndian(context, entry.Id);

                return _session.Encrypt(protection, payload, context);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(payload);
            }
        }

        private async Task<string> EncryptLegacy(string password, SettingModel setting)
        {
            if (!setting.UsesLegacyEncryption)
                return password;

            string key = setting.SourceSettingDataModel.SymetricKey
                ?? throw new InvalidDataException("The legacy encryption key is missing.");

            return setting.SourceSettingDataModel.SelectedEncryptionType?.ToLowerInvariant() switch
            {
                "symetric aes" => await _aes.EncryptString(password, key),
                "symetric rijndael" => await _rijndael.EncryptWithKeyToString<string>(password, key),
                _ => throw new InvalidDataException("Invalid legacy encryption type.")
            };
        }

        private static bool IsSqlite(SettingModel setting)
            => string.Equals(setting.SourceSettingDataModel.SelectedFileType, "sqlite", StringComparison.OrdinalIgnoreCase);

        private static string FormatText(PasswordModel entry)
        {
            string?[] fields = [entry.Site, entry.Password, entry.Email, entry.UserName, entry.Description];

            return fields.Any(value => value?.IndexOfAny([';', '\r', '\n']) >= 0) ||
                entry.UserName == "null" || entry.Description == "null"
                ? JsonTextPrefix + JsonSerializer.Serialize(entry)
                : entry.ToWriteOutData();
        }

        private static PasswordModel ParseText(string row)
        {
            if (row.StartsWith(JsonTextPrefix, StringComparison.Ordinal))
                return JsonSerializer.Deserialize<PasswordModel>(row[JsonTextPrefix.Length..]) ?? throw new InvalidDataException();

            string[] parts = row.Split(';', 7);

            if (parts.Length != 7)
                throw new InvalidDataException("Invalid TXT entry.");

            return new PasswordModel(int.Parse(parts[0]), parts[1], parts[2], DateTime.Parse(parts[3]), parts[4],
                parts[5] == "null" ? null : parts[5], parts[6] == "null" ? null : parts[6]);
        }

        private static PasswordModel DecodeRow(SettingModel setting, int id, byte[] payload, VaultSession readSession)
        {
            bool isProtected = setting.MasterPassword is not null;

            if (setting.MasterPassword is { } protection)
            {
                Span<byte> context = stackalloc byte[sizeof(int)];
                BinaryPrimitives.WriteInt32LittleEndian(context, id);
                payload = readSession.Decrypt(protection, payload, context);
            }

            try
            {
                var entry = JsonSerializer.Deserialize<PasswordModel>(payload);

                if (entry is null || entry.Id != id)
                    throw new InvalidDataException("Invalid SQLite entry.");

                return entry;
            }
            finally
            {
                if (isProtected)
                    CryptographicOperations.ZeroMemory(payload);
            }
        }

        private static PasswordModel WithPassword(PasswordModel entry, string password)
            => new(entry.Id, entry.Site, password, entry.CreationDate, entry.Email, entry.UserName, entry.Description);
    }
}
