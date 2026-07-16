using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class Bank : BaseEntity
    {
        public int Id { get; set; }
        public string BankSysCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string IFSCCode { get; set; } = string.Empty;
        public string? BranchAddress { get; set; }
        public int? CityId { get; set; }
        public int? StateId { get; set; }

        public virtual City? City { get; set; }
        public virtual State? State { get; set; }
        public virtual ICollection<ConsumerBankInfo>? ConsumerBankInfos { get; set; }
    }
}
