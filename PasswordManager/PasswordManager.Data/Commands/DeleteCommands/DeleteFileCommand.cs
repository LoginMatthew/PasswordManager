using PasswordManager.Data.Services;
using PasswordManager.Domain.Commands;

namespace PasswordManager.Data.Commands.DeleteCommands
{
    public class DeleteFileCommand : IDeleteFileCommand
    {
        public Task Execute(string fileNameWithExtension, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileNameWithExtension))
                throw new ArgumentNullException(nameof(fileNameWithExtension));

            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentNullException(nameof(folderName));

            try
            {
                HandlerFolderFile.DeleteFile(fileNameWithExtension, folderName);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Selected item could not be deleted. Reason: {ex.Message}", ex);
            }
        }
    }
}
