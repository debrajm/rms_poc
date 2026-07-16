using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class PaymentCollectionImportDump : BaseEntity
    {
        public long Id { get; set; }
        public string? ConsumerId { get; set; }
        public long? BillNo { get; set; }
        public DateTime? BillDate { get; set; }
        public DateTime PaymentCollectionDate { get; set; }
        public string? PaymentMode { get; set; }
        public string? ReceiptNo { get; set; }
        public decimal? PayableAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public string? TransactionRefNo { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? ChequeNo { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string? IFSCCode { get; set; }
        public string? Gateway { get; set; }
        public string? DivisionCode { get; set; }
        public string? SubDivisionCode { get; set; }
        public string? BillingGroup { get; set; }
        public string? UtilityType { get; set; }
        public bool? Isvalidate { get; set; }
        public bool? Isapprove { get; set; }
        public int? Isprocess { get; set; }
        public string? ValidationMessage { get; set; }
        public virtual ICollection<PaymentCollectionImportValidationInfo>? PaymentCollectionImportValidationInfos { get; set; }
    }
}
