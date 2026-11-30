using System.Windows;

namespace PasswordManager.Constants
{
    internal static class AppTheme
    {
        public static void Apply(string? theme)
        {
            string name = theme?.ToLowerInvariant() switch
            {
                "orange" => "Orange",
                "purple" => "Purple",
                "green" => "Green",
                "dark" => "Dark",
                _ => "Blue"
            };

            var dictionaries = Application.Current.Resources.MergedDictionaries;
            dictionaries[1] = new ResourceDictionary { Source = new Uri($"/Styles/Theme{name}.xaml", UriKind.Relative) };
        }


    }
}
