using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.UpdateCommands
{
    public sealed class UpdateSettingItemCommand : IUpdateItemReturnWithItCommand<SettingModel>
    {
        private readonly IAddItemReturnWithItCommand<SettingModel> _save;

        public UpdateSettingItemCommand(IAddItemReturnWithItCommand<SettingModel> save)
        {
            this._save = save;
        }

        public Task<SettingModel> Execute(SettingModel item) => _save.Execute(item);
    }
}
