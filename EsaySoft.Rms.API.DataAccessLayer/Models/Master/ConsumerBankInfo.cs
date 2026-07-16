using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerBankInfo : BaseEntity
    {
        public long Id { get; set; }
        public long ConsumerId { get; set; }
        public int BankId { get; set; }
        public int AccountTypeId { get; set; }
        public string AccountNo { get; set; } = string.Empty;
        public string? AccountHolderName { get; set; }
        public string? MICR { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsVerified { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public string? VerifiedBy { get; set; }

        public virtual Consumer? Consumer { get; set; }
        public virtual Bank? Bank { get; set; }
    }
}