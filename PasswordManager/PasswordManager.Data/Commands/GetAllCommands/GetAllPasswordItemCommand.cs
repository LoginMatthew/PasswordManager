using PasswordManager.Data.Services;
using PasswordManager.Data.Services.IServices;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.Models;

namespace PasswordManager.Data.Commands.GetAllCommands
{
    public class GetAllPasswordItemCommand : IGetAllItemWithSettingCommand<PasswordModel>
    {
        private readonly IFileJSONService<PasswordModel> _jsonService;
        private readonly IFileTXTService _txtService;

        // Konstruktor injektálás (Dependency Injection)
        // Constructor injection (Dependency Injection)
        public GetAllPasswordItemCommand(IFileJSONService<PasswordModel> jsonService, IFileTXTService txtService)
        {
            _jsonService = jsonService;
            _txtService = txtService;
        }

        public async Task<IEnumerable<PasswordModel>> Execute(SettingModel setting)
        {
            var passwordModels = new List<PasswordModel>();

            // Check if a file type is selected
            if (string.IsNullOrWhiteSpace(setting.SourceSettingDataModel.SelectedFileType))
                throw new InvalidOperationException("No selected file type");

            string fileType = setting.SourceSettingDataModel.SelectedFileType.ToLower();
            string folder = setting.SourceSettingDataModel.FolderPath;
            string fileName = setting.SourceSettingDataModel.GetFileNameWithExtention();

            if (fileType == "json")
            {
                // For JSON files, use the JSON service
                var rows = await _jsonService.GetDataRows(folder, fileName);
                passwordModels = rows.ToList();
            }
            else if (fileType == "txt")
            {
                // For TXT files, use the TXT service
                var dataRows = await _txtService.GetDataRows(folder, fileName);

                foreach (var row in dataRows)
                {
                    string[] lineColumns = row.Split(";");

                    // Process row and create PasswordModel instance
                    passwordModels.Add(new PasswordModel(
                        int.Parse(lineColumns[0]),
                        lineColumns[1],
                        lineColumns[2],
                        DateTime.Parse(lineColumns[3]),
                        lineColumns[4],
                        lineColumns[5] == "null" ? null : lineColumns[5],
                        lineColumns[6] == "null" ? null : lineColumns[6]
                    ));
                }
            }
            else
            {
                // If file type is not supported, throw an exception
                throw new NotSupportedException($"Unsupported file type: {fileType}");
            }

            return passwordModels;
        }
    }
}
