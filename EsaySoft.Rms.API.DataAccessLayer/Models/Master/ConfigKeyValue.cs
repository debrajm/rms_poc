using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConfigKeyValue : BaseEntity
    {
        public long Id { get; set; }
        public int CompanyId { get; set; }
        public int ConfigKeyId { get; set; }
        public string Value { get; set; } = string.Empty;
        public DateTime EffectiveFrom { get; set; }
        public DateTime EffectiveTo { get; set; }
        public string? Remarks { get; set; }

        public virtual Company? Company { get; set; }
        public virtual ConfigKeyMaster? ConfigKeyMaster { get; set; }
    }
}
