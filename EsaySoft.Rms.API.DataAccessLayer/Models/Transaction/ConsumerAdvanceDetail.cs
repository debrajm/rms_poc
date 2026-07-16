using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class ConsumerAdvanceDetail : BaseEntityModel
    {
        public long Id { get; set; }
        public long ConsumerId { get; set; }
        public int FinyearId { get; set; }
        public int FinyearDetailId { get; set; }
        public long? PaymentCollectionDetailId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string ReceiptNo { get; set; } = string.Empty;
        public decimal PaidAmount { get; set; }
        public string PaymentMode { get; set; } = string.Empty;
        public string? ChequeNo { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string? DraweeBank { get; set; }
        public string? IFSCCode { get; set; }
        public string? TrasactionNo { get; set; }
        public DateTime? TrasactionDate { get; set; }
        public bool IsCanceled { get; set; }
        public int? CancelReasonId { get; set; }
        public string? CancelReason { get; set; }
        public string? CancelOtherReason { get; set; }
        public bool IsCleared { get; set; }
        public DateTime? ClearedOn { get; set; }
        public virtual Consumer? Consumer { get; set; }
        public virtual FinancialYear? Finyear { get; set; }
        public virtual FinancialYearDetail? FinyearDetail { get; set; }
        public virtual PaymentcollectionDetail? PaymentCollectionDetail { get; set; }
    }
}
