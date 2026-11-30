using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.OtherCommands
{
    public sealed class ReversePasswordCommand : IReversePasswordCommand
    {
        private readonly PasswordStorage _storage;

        public ReversePasswordCommand(PasswordStorage storage)
        {
            this._storage = storage;
        }

        public Task<string> Execute(string item, SettingModel setting)
            => _storage.DecryptLegacy(item, setting);
    }
}
