using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class TODSetup : BaseEntity
    {
        public int Id { get; set; }
        public string TODSysCode { get; set; } = string.Empty;
        public string TODShortDesc { get; set; } = string.Empty;
        public string? TODLongDesc { get; set; }
        public int SequenceNo { get; set; }
        public virtual ICollection<TODSetupDetail>? TODSetupDetails { get; set; }
        public virtual ICollection<Tariffcomponent>? TariffComponents { get; set; }
    }
}