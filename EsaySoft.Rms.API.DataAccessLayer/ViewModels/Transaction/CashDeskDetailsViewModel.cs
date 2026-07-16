using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class CashDeskDetailsViewModel
    {
        public long ConsumerId { get; set; }
        public string? ConsumerNo { get; set; }
        public string? ConsumerName { get; set; }
        public long? BillingHeaderId { get; set; }
        public string? BillNo { get; set; }
        public string? BillMonth { get; set; }
        public DateTime? BillDate { get; set; }
        public DateTime? BillDueDate { get; set; }
        public decimal? BillAmount { get; set; }
        public decimal? ArrearAmount { get; set; }
        public decimal? RebateAmount { get; set; }
        public long? PaymentCollectionDetailid { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public decimal? LastPaidAmount { get; set; }
        public decimal? NetPayableAmount { get; set; }
        public int? FinyearId { get; set; }
        public int? FinyearDetailId { get; set; }
        public bool IsAdvanceReceipt { get; set; }
        public decimal? CreditBalance { get; set; }
        public string? PaymentMode { get; set; }
        public bool IsCleared { get; set; }
    }

    public class CashDeskPaymentViewModel
    {
        public long? PaymentCollectionDetailid { get; set; }
        public int? PaymentCollectionMonth { get; set; }
        public int? PaymentCollectionYear { get; set; }
        public int Consumerid { get; set; }
        public string PaymentMode { get; set; } = string.Empty;
        public DateTime PaymentCollectionDate { get; set; }
        public string? PaymentCollectionStatus { get; set; }
        public decimal? PayableAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal? DueAmount { get; set; }
        public string? Draweebank { get; set; }
        public string? ChequeNo { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string? IFSCCode { get; set; }
        public string? TrasactionNo { get; set; }
        public DateTime? TrasactionDate { get; set; }
        public long BillingHeaderId { get; set; }
        public string? Prvconsumerid { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? CancelReasonId { get; set; }
        public string? CancelReason { get; set; }
    }

    public class CashDeskResponseViewModel : BaseViewModel
    {
        public bool IsAdvance { get; set; }
    }
}
