using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class PaymentcollectionArchival : BaseEntity
    {
        public long Id { get; set; }
        public long Paymentcollectionid { get; set; }
        public int? Paymentcollectionmonth { get; set; }
        public int? Paymentcollectionyear { get; set; }
        public long? Consumerid { get; set; }
        public int? Divisionid { get; set; }
        public int? Subdivisionid { get; set; }
        public long? Billinggroupid { get; set; }
        public decimal? Payableamount { get; set; }
        public decimal? Paidamount { get; set; }
        public decimal? Dueamount { get; set; }
        public string Paymentcollectionstatus { get; set; } = string.Empty;
        public long? Billrefid { get; set; }
        public string? ReceiptRefNo { get; set; }
        public string? Prvconsumerid { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public bool IsCancelled { get; set; }
        public int CancelledBy { get; set; }
        public string? CancelReason { get; set; }
        public int CancelReasonId { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? AdminHierarchyId { get; set; }
    }
}