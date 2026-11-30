using PasswordManager.Commands;
using PasswordManager.Localization;
using PasswordManager.Domain.Models;
using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.ViewModels.PopUpViewModels;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace PasswordManager.ViewModels
{
    public sealed class SettingViewModel : ViewModelBase
    {
        private string sourceFileName = "";
        private string selectedSourceFileType = "";
        private string? _selectedEncryptionType;
        private string? _symmetricKey;
        private string selectedTheme = "blue";
        private string _selectedLanguage = "en";
        private string? _messageKey;
        private string exportPath = "";
        private string importPath = "";
        private bool _useDefaults;
        private bool useEncryption;
        private bool _useCustomKey;
        private bool _hasMasterPassword;
        private bool _useMasterPassword;
        private bool _hasMasterPasswordMismatch;
        private bool _isBusy;

        internal SettingViewModel(SettingDataStore settings, INavigationService closeModal,
            ModalNavigationStore modal, VaultSettings vaultSettings, Language words)
        {
            Words = words;
            FileTypeList = settings.FileTypeList;
            EncyptionDataList = settings.EncyptionDataList;
            Themes = settings.Themes;
            ReadSettings(settings.Setting);

            ApplyCommand = new ApplySettingChangeAsyncCommand(this, vaultSettings, words);
            ExportCommand = new ExportDataCommand(this, settings);

            ImportCommand = new NavigateCommand(new NavigationModalService<ImportConfirmationViewModel>(modal,
                () => new ImportConfirmationViewModel(ImportPath, settings, words, closeModal)));
            ShowHelpCommand = new NavigateCommand(new NavigationModalService<PageHelpViewModel>(modal,
                () => new PageHelpViewModel("Settings", ["SettingsHelpStorage", "SettingsHelpProtection", "SettingsHelpPreferences"], closeModal)));
        }

        public Language Words { get; }
        public IReadOnlyList<string> Languages => Language.Names;
        public ObservableCollection<string> FileTypeList { get; }
        public ObservableCollection<string> EncyptionDataList { get; }
        public ObservableCollection<string> Themes { get; }

        public string SourceFileName
        {
            get => sourceFileName;
            set
            {
                Set(ref sourceFileName, value, nameof(SourceFileName));
            }
        }

        public string SelectedSourceFileType
        {
            get => selectedSourceFileType;
            set
            {
                Set(ref selectedSourceFileType, value, nameof(SelectedSourceFileType));
            }
        }

        public string? SelectedSourceEncrpytionType
        {
            get => _selectedEncryptionType;
            set
            {
                Set(ref _selectedEncryptionType, value, nameof(SelectedSourceEncrpytionType));
            }
        }

        public string? SymetricKey
        {
            get => _symmetricKey;
            set
            {
                Set(ref _symmetricKey, value, nameof(SymetricKey));
            }
        }

        public bool UseEncryption { get => UseMasterPassword || useEncryption; set => Set(ref useEncryption, value, nameof(UseEncryption)); }
        public bool UseUniqueSymetricKey
        {
            get => _useCustomKey;
            set
            {
                Set(ref _useCustomKey, value, nameof(UseUniqueSymetricKey));
            }
        }

        public string SelectedTheme
        {
            get => selectedTheme;
            set
            {
                Set(ref selectedTheme, value, nameof(SelectedTheme));
            }
        }

        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                Set(ref _selectedLanguage, Language.Normalize(value), nameof(SelectedLanguage));
                OnPropertyChanged(nameof(LanguageIndex));
            }
        }

        public int LanguageIndex
        {
            get => Language.GetIndex(SelectedLanguage);
            set
            {
                if (value >= 0)
                {
                    SelectedLanguage = Language.GetCode(value);
                }
            }
        }

        public bool EmbededDataSetting
        {
            get => _useDefaults;
            set
            {
                Set(ref _useDefaults, value, nameof(EmbededDataSetting));
            }
        }

        public bool HasMasterPassword { get => _hasMasterPassword; private set => Set(ref _hasMasterPassword, value, nameof(HasMasterPassword)); }
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                Set(ref _isBusy, value, nameof(IsBusy));
            }
        }

        public bool CanChangeLegacyEncryption => !UseMasterPassword;
        public bool CanApplySettings => !UseMasterPassword || !HasMasterPasswordMismatch;

        public bool HasMasterPasswordMismatch
        {
            get => _hasMasterPasswordMismatch;
            internal set
            {
                if (_hasMasterPasswordMismatch == value)
                    return;

                Set(ref _hasMasterPasswordMismatch, value, nameof(HasMasterPasswordMismatch));
                OnPropertyChanged(nameof(CanApplySettings));
            }
        }

        public bool UseMasterPassword
        {
            get => _useMasterPassword;
            set
            {
                Set(ref _useMasterPassword, value, nameof(UseMasterPassword));
                OnPropertyChanged(nameof(CanChangeLegacyEncryption));
                OnPropertyChanged(nameof(UseEncryption));
                OnPropertyChanged(nameof(CanApplySettings));
            }
        }

        public string? MessageKey
        {
            get => _messageKey;
            set
            {
                Set(ref _messageKey, value, nameof(MessageKey));
                OnPropertyChanged(nameof(MessageText));
            }
        }

        public string MessageText => MessageKey is null ? "" : Words[MessageKey];

        public string ExportPath
        {
            get => exportPath;
            set
            {
                Set(ref exportPath, value, nameof(ExportPath));
                OnPropertyChanged(nameof(CanExportCommand));
            }
        }

        public string ImportPath
        {
            get => importPath;
            set
            {
                Set(ref importPath, value, nameof(ImportPath));
                OnPropertyChanged(nameof(CanImportCommand));
            }
        }

        public bool CanImportCommand => !string.IsNullOrEmpty(ImportPath);
        public bool CanExportCommand => !string.IsNullOrEmpty(ExportPath);
        public object ContentViewModel { get; } = new DummyContentViewModel();
        public ICommand ApplyCommand { get; }
        public ICommand ExportCommand { get; }
        public ICommand ImportCommand { get; }
        public ICommand ShowHelpCommand { get; }

        public void ReadSettings(SettingModel setting)
        {
            var source = setting.SourceSettingDataModel;
            HasMasterPassword = setting.MasterPassword is not null;
            UseMasterPassword = HasMasterPassword;
            UseEncryption = setting.UsesLegacyEncryption;
            UseUniqueSymetricKey = false;
            EmbededDataSetting = setting.UseEmbeddedDefaultDataSetting;
            SourceFileName = source.FileName;
            SelectedSourceFileType = FileTypeList.FirstOrDefault(type =>
                type.Equals(source.SelectedFileType, StringComparison.OrdinalIgnoreCase)) ?? "JSON";
            SelectedSourceEncrpytionType = source.SelectedEncryptionType;
            SymetricKey = source.SymetricKey;
            SelectedTheme = Themes.Contains(setting.Theme) ? setting.Theme : "blue";
            SelectedLanguage = setting.Language;
        }

        private void Set<T>(ref T field, T value, string propertyName)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;
            OnPropertyChanged(propertyName);
        }
    }
}
