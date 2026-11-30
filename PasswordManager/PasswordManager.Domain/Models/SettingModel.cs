
namespace PasswordManager.Domain.Models
{
    public class SettingModel : BaseModel
    {
        /// <summary>
        /// For future development, to store User settings by id
        /// </summary>
        public int Id { get; set; }
        public bool UseEmbeddedDefaultDataSetting { get; set; }
        public bool UseEncryption { get; set; }
        public string Language { get; set; } = "en";
        public MasterPasswordSettings? MasterPassword { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public bool UsesLegacyEncryption => UseEncryption && MasterPassword is null;
        public string Theme { get; set; }
        public SettingDataModel SourceSettingDataModel { get => sourceSettingDataModel; set => sourceSettingDataModel = value; }
        private SettingDataModel sourceSettingDataModel;
                
        public SettingModel()
        {
            SourceSettingDataModel = new SettingDataModel();
        }

        public SettingModel(SettingDataModel source)
        {
            this.SourceSettingDataModel = source;
        }
    }
}
