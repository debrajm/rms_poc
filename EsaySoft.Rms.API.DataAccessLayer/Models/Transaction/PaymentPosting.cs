using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class PaymentPosting : BaseEntity
    {
        public long PaymentPostingId { get; set; }
        public string Finyr { get; set; } = string.Empty;
        public string VoucherNo { get; set; } = string.Empty;
        public DateTime VoucherDate { get; set; }
        public string PrefixType { get; set; } = string.Empty;
        public int BillingMonth { get; set; }
        public int BillingYear { get; set; }
        public long ConsumerId { get; set; }
        public int DivisionId { get; set; }
        public int SubDivisionId { get; set; }
        public long BillingGroupId { get; set; }
        public long PaymentCollectionId { get; set; }
        public decimal DrAmount { get; set; }
        public decimal CrAmount { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string Narration { get; set; } = string.Empty;
        public string? RefVoucherNo { get; set; }
        public long? RefAccountPostingId { get; set; }
        public bool IsReveralEntry { get; set; }

        public string? DeleteReason { get; set; }

        public virtual Consumer? Consumer { get; set; }
        public virtual Billinggroup? BillingGroup { get; set; }
        public virtual Paymentcollection? PaymentCollection { get; set; }

        public virtual ICollection<PaymentPostingDetail>? PaymentPostingDetaiils { get; set; }

    }
}
