using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Domain.DataAccess.Setting
{
    public abstract class SettingBaseDao<T> : ISettingBaseDao<T> where T : BaseModel
    {
        protected readonly IGetItemWithSettingCommand<T> getItemCommand;
        protected readonly IAddItemReturnWithItCommand<T> addItemCommand;
        protected readonly IUpdateItemReturnWithItCommand<T> updateItemCommand;
        protected readonly IExportDataCommand exportDataCommand;
        protected readonly IImportDataCommand importDataCommand;

        public SettingBaseDao(IGetItemWithSettingCommand<T> getItemCommand,
            IAddItemReturnWithItCommand<T> addItemCommand,
            IUpdateItemReturnWithItCommand<T> updateItemCommand,
            IExportDataCommand exportDataCommand,
            IImportDataCommand importDataCommand)
        {
            this.getItemCommand = getItemCommand;
            this.addItemCommand = addItemCommand;
            this.updateItemCommand = updateItemCommand;
            this.exportDataCommand = exportDataCommand;
            this.importDataCommand = importDataCommand;
        }

        public virtual async Task<T> GetSetting(SettingModel setting)
        {
            return await getItemCommand.Execute(setting);
        }
        
        public virtual async Task<T> AddSetting(T item)
        {
            return await addItemCommand.Execute(item);
        }

        public virtual async Task<T> UpdatedSetting(T item)
        {
            return await updateItemCommand.Execute(item);
        }

        public virtual async Task<bool> CompressData(SettingModel setting, string selectedFolder)
        {
            return await exportDataCommand.Execute(setting, selectedFolder);
        }

        public virtual async Task<ArchiveImportResult> DeCompressData(string selectedFilePath, SettingModel settingModel, string? password = null)
        {
            return await importDataCommand.Execute(selectedFilePath, settingModel, password);
        }

        public virtual async Task<IEnumerable<T>> GetAllSettings()
        {
            return null;
        }

    }
}
