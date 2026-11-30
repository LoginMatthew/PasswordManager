using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.AddCommands
{
    public sealed class AddPasswordItemCommand : IAddItemWithSettingCommand<PasswordModel>
    {
        private readonly PasswordStorage _storage;

        public AddPasswordItemCommand(PasswordStorage storage)
        {
            this._storage = storage;
        }

        public Task<SettingModel> Execute(PasswordModel item, SettingModel setting)
            => _storage.Add(item, setting);
    }
}
