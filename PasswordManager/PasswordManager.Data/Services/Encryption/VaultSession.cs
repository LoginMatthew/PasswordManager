using PasswordManager.Domain.Models;
using System.Security.Cryptography;

namespace PasswordManager.Data.Services.Encryption
{
    public sealed class VaultSession : IDisposable
    {
        private const int Iterations = 600_000;
        private const int SaltSize = 16;
        private const int NonceSize = 12;
        private const int TagSize = 16;

        private byte[]? _activeKey;
        private MasterPasswordSettings? _activeSettings;
        private MasterPasswordSettings? _pendingSettings;
        private byte[]? _pendingKey;

        private static ReadOnlySpan<byte> VerificationContext => "PasswordManager verifier v1"u8;

        public void Prepare(MasterPasswordSettings settings, ReadOnlySpan<byte> key)
        {
            CancelTransition();
            _pendingSettings = settings;
            _pendingKey = key.ToArray();
        }

        public void CommitTransition()
        {
            if (_activeKey is not null)
                CryptographicOperations.ZeroMemory(_activeKey);

            _activeSettings = _pendingSettings;
            _activeKey = _pendingKey;
            _pendingSettings = null;
            _pendingKey = null;
        }

        public void CancelTransition()
        {
            if (_pendingKey is not null)
                CryptographicOperations.ZeroMemory(_pendingKey);

            _pendingKey = null;
            _pendingSettings = null;
        }

        public bool Unlock(string password, MasterPasswordSettings settings)
        {
            Validate(settings);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, settings.Salt, settings.Iterations, HashAlgorithmName.SHA256, 32);

            try
            {
                byte[] verification = Decrypt(key, settings.Verification, VerificationContext);

                if (!CryptographicOperations.FixedTimeEquals(verification, VerificationContext))
                    return false;

                Activate(settings, key);

                return true;
            }
            catch (AuthenticationTagMismatchException)
            {
                return false;
            }
            finally
            {
                CryptographicOperations.ZeroMemory(key);
            }
        }

        public void Activate(MasterPasswordSettings settings, ReadOnlySpan<byte> key)
        {
            Dispose();
            _activeKey = key.ToArray();
            _activeSettings = settings;
        }

        public byte[] Encrypt(MasterPasswordSettings settings, ReadOnlySpan<byte> content, ReadOnlySpan<byte> context)
            => Encrypt(GetKey(settings), content, context);

        public byte[] Decrypt(MasterPasswordSettings settings, ReadOnlySpan<byte> content, ReadOnlySpan<byte> context)
            => Decrypt(GetKey(settings), content, context);

        public void Dispose()
        {
            if (_activeKey is not null)
                CryptographicOperations.ZeroMemory(_activeKey);

            _activeKey = null;
            _activeSettings = null;
            CancelTransition();
        }

        public static (MasterPasswordSettings Settings, byte[] Key) Create(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);

            try
            {
                return (new(salt, Iterations, Encrypt(key, VerificationContext, VerificationContext)), key);
            }
            catch
            {
                CryptographicOperations.ZeroMemory(key);
                throw;
            }
        }

        public static void Validate(MasterPasswordSettings settings)
        {
            if (settings.Salt?.Length != SaltSize || settings.Iterations is < 600_000 or > 2_000_000 ||
                settings.Verification?.Length != NonceSize + TagSize + VerificationContext.Length)
            {
                throw new CryptographicException("Invalid vault protection settings.");
            }
        }

        public static byte[] Encrypt(ReadOnlySpan<byte> key, ReadOnlySpan<byte> content, ReadOnlySpan<byte> context)
        {
            byte[] output = new byte[NonceSize + TagSize + content.Length];
            Span<byte> nonce = output.AsSpan(0, NonceSize);
            RandomNumberGenerator.Fill(nonce);
            using var cipher = new AesGcm(key, TagSize);
            cipher.Encrypt(nonce, content, output.AsSpan(NonceSize + TagSize), output.AsSpan(NonceSize, TagSize), context);

            return output;
        }

        internal void DemandUnlocked(MasterPasswordSettings settings) => GetKey(settings);

        private byte[] GetKey(MasterPasswordSettings settings)
        {
            if (_pendingKey is not null && ReferenceEquals(_pendingSettings, settings))
                return _pendingKey;

            if (_activeKey is null || !ReferenceEquals(_activeSettings, settings))
                throw new CryptographicException("The vault is locked.");

            return _activeKey;
        }

        private static byte[] Decrypt(ReadOnlySpan<byte> key, ReadOnlySpan<byte> content, ReadOnlySpan<byte> context)
        {
            if (content.Length < NonceSize + TagSize)
                throw new CryptographicException("The encrypted content is incomplete.");

            byte[] output = new byte[content.Length - NonceSize - TagSize];
            using var cipher = new AesGcm(key, TagSize);
            cipher.Decrypt(content[..NonceSize], content[(NonceSize + TagSize)..], content.Slice(NonceSize, TagSize), output, context);

            return output;
        }
    }
}
