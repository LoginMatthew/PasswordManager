using PasswordManager.Services;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace PasswordManager.Localization
{
    public sealed class Language : INotifyPropertyChanged
    {
        private static readonly string[] _codes = ["en", "hu", "de", "ja", "es", "fr"];

        public static IReadOnlyList<string> Names { get; } =
            Array.AsReadOnly(new[] { "English", "Magyar", "Deutsch", "日本語", "Español", "Français" });
        public int Index { get; private set; }
        public string Code => _codes[Index];
        public string this[string key] => UiLanguage.Text(key);

        public event PropertyChangedEventHandler? PropertyChanged;

        public static int GetIndex(string? code) => Math.Max(0, Array.IndexOf(_codes, code));
        public static string GetCode(int index) => _codes[Math.Clamp(index, 0, _codes.Length - 1)];
        public static string Normalize(string? code) => GetCode(GetIndex(code));

        public void Select(string? code)
        {
            int index = GetIndex(code);

            if (Index == index)
            {
                return;
            }

            var dictionaries = Application.Current.Resources.MergedDictionaries;
            int resourceIndex = dictionaries.IndexOf(dictionaries.Single(dictionary =>
                dictionary.Source?.OriginalString.Contains("Localization/Strings.", StringComparison.Ordinal) == true));
            dictionaries[resourceIndex] = new ResourceDictionary
            {
                Source = new Uri($"/Localization/Strings.{GetCode(index)}.xaml", UriKind.Relative)
            };
            Index = index;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(Binding.IndexerName));
        }
    }
}
