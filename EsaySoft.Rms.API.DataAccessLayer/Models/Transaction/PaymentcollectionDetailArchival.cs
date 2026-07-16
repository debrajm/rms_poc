using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class PaymentcollectionDetailArchival : BaseEntity
    {
        public long Id { get; set; }
        public long Paymentcollectiondetailid { get; set; }
        public long? Paymentcollectionid { get; set; }
        public int? Paymentcollectionmonth { get; set; }
        public int? Paymentcollectionyear { get; set; }
        public long? Billrefid { get; set; }
        public long? Consumerid { get; set; }
        public string Paymentmode { get; set; } = string.Empty;
        public DateTime? Paymentcollectiondate { get; set; }
        public decimal? Payableamount { get; set; }
        public decimal? Paidamount { get; set; }
        public decimal? Dueamount { get; set; }
        public string Paymentcollectionstatus { get; set; } = string.Empty;
        public string? Chequeno { get; set; }
        public DateTime? Chequedate { get; set; }
        public string? Draweebank { get; set; }
        public string? Trasactionno { get; set; }
        public DateTime? Trasactiondate { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public string? PaymentReceiptNo { get; set; }
        public string? CancelReason { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? CancelReasonId { get; set; }
    }
}