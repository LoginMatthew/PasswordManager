
using System.IO;

namespace PasswordManager.Data.Services
{
    internal static class HandlerFolderFile
    {
        public static void CheckFolderStructuresWithUniqueName(string folderName)
        {
            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentNullException(nameof(folderName));

            if (!Directory.Exists(folderName))
            {
                Directory.CreateDirectory(folderName);
            }
        }

        public static bool IsFileExistInGivenFolder(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentNullException(nameof(fileName));
            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentNullException(nameof(folderName));

            string fullPath = Path.Combine(folderName, fileName);
            return File.Exists(fullPath);
        }

        public static bool IsFileExistInGivenFolderWithFullPath(string fileWithExtension)
        {
            if (string.IsNullOrWhiteSpace(fileWithExtension))
                throw new ArgumentNullException(nameof(fileWithExtension));

            return File.Exists(fileWithExtension);
        }

        public static void DeleteFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentNullException(nameof(fileName));
            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentNullException(nameof(folderName));

            string fullPath = Path.Combine(folderName, fileName);

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
