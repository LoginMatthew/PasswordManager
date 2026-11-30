using System.Windows;

namespace PasswordManager.Services
{
    internal static class UiLanguage
    {
        public static string Text(string key) => Application.Current.TryFindResource("L." + key) as string ?? key;
    }
}
