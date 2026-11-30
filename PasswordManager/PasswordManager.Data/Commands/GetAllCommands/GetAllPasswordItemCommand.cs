using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.GetAllCommands
{
    public sealed class GetAllPasswordItemCommand : IGetAllItemWithSettingCommand<PasswordModel>
    {
        private readonly PasswordStorage _storage;

        public GetAllPasswordItemCommand(PasswordStorage storage)
        {
            this._storage = storage;
        }

        public async Task<IEnumerable<PasswordModel>> Execute(SettingModel setting)
            => await _storage.Read(setting);
    }
}
