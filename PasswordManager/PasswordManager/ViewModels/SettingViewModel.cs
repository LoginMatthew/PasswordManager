using PasswordManager.Commands;
using PasswordManager.Commands.UpdateCommands;
using PasswordManager.Domain.Models;
using PasswordManager.Services;
using PasswordManager.Stores;
using PasswordManager.ViewModels.PopUpViewModels;
using System.Collections.ObjectModel;
using System.Security.Policy;
using System.Windows.Input;

namespace PasswordManager.ViewModels
{
    public class SettingViewModel : ViewModelBase
    { 
        //Fields
        private readonly SettingDataStore settingDataStore;
        private string selectedSourceFileType;
        private string sourceFileName;
        private string selectedSourceEncrpytionType;
        private string symetricKey;
        private string encryptionKey;
        private string messageText;
        private bool embededDataSetting;
        private string exportPath;
        private string importPath;
        private bool useEncryption;
        private bool useUniqueSymetricKey;
        
        private string selectedTheme;

        public bool EmbededDataSetting
        {
            get => embededDataSetting;
            set
            {
                embededDataSetting = value;
                OnPropertyChanged(nameof(EmbededDataSetting));
            }            
        }

        public bool UseUniqueSymetricKey
        {
            get => useUniqueSymetricKey;
            set
            {
                useUniqueSymetricKey = value;
                OnPropertyChanged(nameof(UseUniqueSymetricKey));
            }
        }

        public bool UseEncryption
        {
            get => useEncryption;
            set
            {
                useEncryption = value;
                OnPropertyChanged(nameof(UseEncryption));
            }
        }
                
        public string SelectedSourceFileType
        {
            get => selectedSourceFileType;
            set
            {
                selectedSourceFileType = value;
                OnPropertyChanged(nameof(SelectedSourceFileType));
            }
        }
                
        public string SourceFileName
        { 
            get => sourceFileName;
            set
            {
                sourceFileName = value;
                OnPropertyChanged(nameof(SourceFileName));
            }
        }

        public ObservableCollection<string> FileTypeList
        {
            get => settingDataStore.FileTypeList;
            set => settingDataStore.FileTypeList = value;
        }

        public string SelectedSourceEncrpytionType
        {
            get => selectedSourceEncrpytionType;
            set
            {
                selectedSourceEncrpytionType = value;
                OnPropertyChanged(nameof(SelectedSourceEncrpytionType));
            }
        }

        public string SymetricKey
        {
            get => symetricKey;
            set
            {
                symetricKey = value;
                OnPropertyChanged(nameof(SymetricKey));
            }
        }

        public string EncryptionKey
        {
            get => encryptionKey;
            set
            {
                encryptionKey = value;
                OnPropertyChanged(nameof(EncryptionKey));
            }
        }

        public ObservableCollection<string> EncyptionDataList
        {
            get => settingDataStore.EncyptionDataList;
            set => settingDataStore.EncyptionDataList = value;
        }
        
        public string MessageText
        {
            get => messageText;
            set
            {
                messageText = value;
                OnPropertyChanged(nameof(MessageText));
                OnPropertyChanged(nameof(SettingDataStore.Setting));
            }
        }

        public string ExportPath
        {
            get => exportPath;
            set
            {
                exportPath = value;
                OnPropertyChanged(nameof(ExportPath));
                OnPropertyChanged(nameof(CanExportCommand));
            }
        }

        public string ImportPath
        {
            get => importPath;
            set
            {
                importPath = value;
                OnPropertyChanged(nameof(ImportPath));
                OnPropertyChanged(nameof(CanImportCommand));
            }
        }

        public ObservableCollection<string> Themes
        {
            get => settingDataStore.Themes;
            set => settingDataStore.Themes = value;
        }

        public string SelectedTheme
        {
            get => selectedTheme;
            set
            {
                selectedTheme = value;
                OnPropertyChanged(nameof(SelectedTheme));
            }
        }

        public object ContentViewModel { get; } = new DummyContentViewModel();

        //Commands
        public ICommand ApplyCommand { get; }
        public ICommand ExportCommand { get; }
        public ICommand ImportCommand { get; }

        public ICommand SearchCommand => new RelayCommand(_ => { }, _ => false);
        public ICommand AddSiteCommand => new RelayCommand(_ => { }, _ => false);
        public ICommand ReloadCommand => new RelayCommand(_ => { }, _ => false);


        public SettingViewModel(SettingDataStore settingDataStore,
            PasswordListStore passwordListStore,
            INavigationService closeNavigationService,
            ModalNavigationStore modalNavigationStore)
        {
            this.settingDataStore = settingDataStore;
            this.ApplyCommand = new ApplySettingChangeAsyncCommand(this, settingDataStore, passwordListStore);
            this.ExportCommand = new ExportDataCommand(this, settingDataStore, passwordListStore);

            var conformation = new ConformationViewModel("Import", "Do you really want to import Data? All current password(s) and setting will be overwritten!!");
            conformation.SetCommands(new ImportDataCommand(this, settingDataStore, passwordListStore, closeNavigationService), new NavigateCommand(closeNavigationService));
            NavigationModalService<ConformationViewModel> conformationImportService = new NavigationModalService<ConformationViewModel>(modalNavigationStore, () => conformation);
            this.ImportCommand = new NavigateCommand(conformationImportService);
            

            this.SourceFileName = settingDataStore.Setting.SourceSettingDataModel.FileName;
            this.SelectedSourceFileType = settingDataStore.Setting.SourceSettingDataModel.SelectedFileType;
            this.EmbededDataSetting = settingDataStore.Setting.UseEmbeddedDefaultDataSetting;
            this.UseEncryption = settingDataStore.Setting.UseEncryption;
            this.SelectedSourceEncrpytionType = settingDataStore.Setting.SourceSettingDataModel.SelectedEncryptionType;
            this.SymetricKey = settingDataStore.Setting.SourceSettingDataModel.SymetricKey;
            this.selectedTheme = settingDataStore.Setting.Theme;

            this.settingDataStore.SettingModelUpdatedAction += UpdateSettingViewDueToModicationInSettingFile;

        }

        private  void UpdateSettingViewDueToModicationInSettingFile(SettingModel setting)
        {
            this.SymetricKey = this.settingDataStore.Setting.SourceSettingDataModel.SymetricKey;
        }

        public bool CanImportCommand => !string.IsNullOrEmpty(ImportPath);
        public bool CanExportCommand => !string.IsNullOrEmpty(ExportPath);

        //Unsubsribe from the event
        //Avoid memory lake
        public override void Dispose()
        {
            this.settingDataStore.SettingModelUpdatedAction -= UpdateSettingViewDueToModicationInSettingFile;

            //Just call the base in any case
            base.Dispose();
        }
    }
}
