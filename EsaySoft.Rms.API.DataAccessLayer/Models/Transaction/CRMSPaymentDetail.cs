using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class CRMSPaymentDetail : BaseEntity
    {
        public long Id { get; set; }

        public long CRMSPaymentInfoId { get; set; }

        public int? Paymentcollectionmonth { get; set; }
        
        public int? PaymentCollectionyear { get; set; }

        public string PaymentMode { get; set; }=string.Empty;

        public DateTime? PaymentCollectionDate { get; set; }
        
        public decimal? PayableAmount { get; set; }
        
        public decimal? PaidAmount { get; set; }
        
        public decimal? DueAmount { get; set; }
        
        public string PaymentCollectionStatus { get; set; } = string.Empty;
        
        public string? ChequeNo { get; set; }
        
        public DateTime? ChequeDate { get; set; }
        
        public string? DraweeBank { get; set; }
        
        public string? TrasactionNo { get; set; }
        
        public DateTime? TrasactionDate { get; set; }
        
        public int? FinyearId { get; set; }
        
        public int? FinyearDetailId { get; set; }
        
        public string? PaymentReceiptNo { get; set; }
        
        public string? CancelReason { get; set; }
        
        public string? CancelOtherReason { get; set; }
        
        public int? CancelReasonId { get; set; }

        public virtual CRMSPaymentInfo? CRMSPaymentInfo { get; set; }
    }
}
