using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerNoSetup : BaseEntity
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int ServiceId { get; set; }
        public int UtilityId { get; set; }
        public int StartNumber { get; set; }
        public int IncrementedBy { get; set; }
        public int TotalLength { get; set; }
        public bool IsZeroPadding { get; set; }

        public virtual Company? Comapany { get; set; }
        public virtual Service? Service { get; set; }
        public virtual Utility? Utility { get; set; }

        public virtual ICollection<ConsumerNoSetupDetail>? ConsumerNoSetupDetails { get; set; }
    }
}
