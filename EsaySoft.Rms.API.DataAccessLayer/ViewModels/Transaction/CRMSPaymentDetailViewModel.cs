namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class CRMSPaymentDetailViewModel
    {
        public long CRMSPaymentInfoId { get; set; }

        public long Id { get; set; }

        public string? PaymentMode { get; set; }

        public DateTime? PaymentCollectionDate { get; set; }

        public decimal? PayableAmount { get; set; }

        public decimal? PaidAmount { get; set; }

        public decimal? DueAmount { get; set; }

        public string? PaymentCollectionStatus { get; set; }

        public string? ChequeNo { get; set; }

        public DateTime? ChequeDate { get; set; }

        public string? DraweeBank { get; set; }

        public string? TrasactionNo { get; set; }

        public DateTime? TrasactionDate { get; set; }

        public int? FinyearId { get; set; }

        public int? FinyearDetailId { get; set; }

        public string? PaymentReceiptNo { get; set; }
    }
}
