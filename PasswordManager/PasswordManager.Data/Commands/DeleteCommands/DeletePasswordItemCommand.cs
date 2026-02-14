using PasswordManager.Data.Services;
using PasswordManager.Data.Services.IServices;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;


namespace PasswordManager.Data.Commands.DeleteCommands
{
    public class DeletePasswordItemCommand : IDeleteItemWithSettingCommand<PasswordModel>
    {
        private readonly IFileJSONService<PasswordModel> _jsonService;
        private readonly IFileTXTService _txtService;

        public DeletePasswordItemCommand(IFileJSONService<PasswordModel> jsonService, IFileTXTService txtService)
        {
            _jsonService = jsonService;
            _txtService = txtService;
        }

        public async Task Execute(int id, SettingModel setting)
        {
            // Check the file type (JSON or TXT)
            string fileType = setting.SourceSettingDataModel.SelectedFileType.ToLower();
            string folder = setting.SourceSettingDataModel.FolderPath;
            string fileName = setting.SourceSettingDataModel.GetFileNameWithExtention();

            if (fileType == "json")
            {
                await _jsonService.DeleteADataRow(folder, fileName, id.ToString());
            }
            else if (fileType == "txt")
            {
                await _txtService.DeleteADataRow(folder, fileName, id.ToString());
            }
            else
            {
                // If file type is not supported, throw an exception
                throw new NotSupportedException($"Unsupported file type: {fileType}");
            }
        }
    }
}
