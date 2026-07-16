using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConfigKeyMaster : BaseEntity
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public int GroupSequenceNo { get; set; }
        public string Key { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ControlTypeId { get; set; }
        public int DataTypeId { get; set; }
        public int SequenceNo { get; set; }
        public bool IsRequired { get; set; }
        public bool IsReadOnly { get; set; }
        public string? DefaultValue { get; set; }
        public string? OptionsJson { get; set; }
        public virtual ICollection<ConfigKeyValue>? ConfigKeyValues { get; set; }
    }
}