using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.UpdateCommands
{
    public sealed class UpdatePasswordItemsCommand : IUpdateItemsWithSettingCommand<PasswordModel>
    {
        private readonly PasswordStorage _storage;

        public UpdatePasswordItemsCommand(PasswordStorage storage)
        {
            this._storage = storage;
        }

        public Task<SettingModel> Execute(List<PasswordModel> items, SettingModel next, SettingModel previous)
            => _storage.Migrate(items, next, previous);
    }
}
