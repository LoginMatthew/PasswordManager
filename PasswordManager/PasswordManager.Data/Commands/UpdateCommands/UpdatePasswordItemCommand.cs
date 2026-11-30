using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.UpdateCommands
{
    public sealed class UpdatePasswordItemCommand : IUpdateItemWithSettingCommand<PasswordModel>
    {
        private readonly PasswordStorage _storage;

        public UpdatePasswordItemCommand(PasswordStorage storage)
        {
            this._storage = storage;
        }

        public Task Execute(PasswordModel item, SettingModel setting)
            => _storage.Update(item, setting);
    }
}
