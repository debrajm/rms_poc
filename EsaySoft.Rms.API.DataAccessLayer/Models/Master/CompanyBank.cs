using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class CompanyBank : BaseEntity
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string BankName { get; set; } = string.Empty;
        public int AccountType { get; set; }
        public string AccountNo { get; set; } = string.Empty;
        public string IFSCCode { get; set; } = string.Empty;
        public string? BranchAddress { get; set; }
        public bool IsDefault { get; set; }

        public virtual Company? Company { get; set; }
    }
}
