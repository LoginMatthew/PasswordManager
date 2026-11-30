using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.DeleteCommands
{
    public sealed class DeletePasswordItemCommand : IDeleteItemWithSettingCommand<PasswordModel>
    {
        private readonly PasswordStorage _storage;

        public DeletePasswordItemCommand(PasswordStorage storage)
        {
            this._storage = storage;
        }

        public Task Execute(int id, SettingModel setting)
            => _storage.Delete(id, setting);
    }
}
