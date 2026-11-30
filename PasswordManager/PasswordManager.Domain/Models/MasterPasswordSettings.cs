namespace PasswordManager.Domain.Models
{
    public sealed class MasterPasswordSettings
    {
        public byte[] Salt { get; }
        public int Iterations { get; }
        public byte[] Verification { get; }

        public MasterPasswordSettings(byte[] salt, int iterations, byte[] verification)
        {
            Salt = salt;
            Iterations = iterations;
            Verification = verification;
        }
    }
}
