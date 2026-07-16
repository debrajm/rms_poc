namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConfigKeyMetadataViewModel
    {
        public string? GroupName { get; set; }
        public int GroupSequenceNo { get; set; }
        public List<ConfigKeysViewModel>? Data { get; set; }
    }

    public class ConfigKeysViewModel
    {
        public int KeyId { get; set; }
        public long ConfigKeyValueId { get; set; }
        public string Key { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DataTypeId { get; set; }
        public int ControlTypeId { get; set; }
        public int SequenceNo { get; set; }
        public bool IsRequired { get; set; }
        public bool IsReadOnly { get; set; }
        public string? Value { get; set; }
        public string? OptionsJson { get; set; }
        public string? DefaultValue { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public string? Remarks { get; set; }
    }
}
