using System.Security.Cryptography;

namespace PasswordManager.Data.Utilities
{
    public sealed class RandomGenerator : IRandomGenerator
    {
        public string GenerateLetters(int length) => string.Create(length, 0, (characters, _) =>
        {
            foreach (ref char character in characters)
                character = (char)('A' + RandomNumberGenerator.GetInt32(26));
        });
    }
}
