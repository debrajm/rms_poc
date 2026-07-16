using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class PaymentcollectionDetail : BaseEntity
    {
        public long Paymentcollectiondetailid { get; set; }
        public long Paymentcollectionid { get; set; }
        public int? Paymentcollectionmonth { get; set; }
        public int? Paymentcollectionyear { get; set; }
        public long BillingHeaderId { get; set; }
        public long? Billrefid { get; set; }
        public long Consumerid { get; set; }
        public string Paymentmode { get; set; } = string.Empty;
        public DateTime Paymentcollectiondate { get; set; }
        public decimal? Payableamount { get; set; }
        public decimal Paidamount { get; set; }
        public decimal? Dueamount { get; set; }
        public string Paymentcollectionstatus { get; set; } = string.Empty;
        public string? Chequeno { get; set; }
        public DateTime? Chequedate { get; set; }
        public string? Draweebank { get; set; }
        public string? IFSCCode { get; set; }
        public string? Trasactionno { get; set; }
        public DateTime? Trasactiondate { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public string PaymentReceiptNo { get; set; }=string.Empty;
        public string? CancelReason { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? CancelReasonId { get; set; }
        public bool? IsProcessed { get; set; }
        public bool IsAutoPosting { get; set; }
        public bool IsCleared { get; set; }
        public DateTime? ClearedOn { get; set; }
        public virtual Paymentcollection? Paymentcollection { get; set; }
        public virtual PaymentcollectionArchival? PaymentcollectionArchival { get; set; }
        public virtual BillingHeader? BillingHeader { get; set; }
        public virtual ICollection<ConsumerBillingSummary>? ConsumerBillingSummaries { get; set; }
        public virtual ICollection<ConsumerAdvanceDetail>? ConsumerAdvanceDetails { get; set; }
    }
}
