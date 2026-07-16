namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class ConsumerBillingSummaryViewModel
    {
        public long Id { get; set; }
        public int ConsumerId { get; set; }
        public decimal? LastMeterReading { get; set; }
        public DateTime? LastMeterReadingDate { get; set; }
        public decimal? LastConsumeUnit { get; set; }
        public decimal? AverageReading { get; set; }
        public long? BillingHeaderId { get; set; }
        public string? LastBillNo { get; set; }
        public decimal? LastBillAmount { get; set; }
        public long? PaymentCollectionDetailId { get; set; }
        public decimal? LastPaidAmount { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public decimal? DueAmount { get; set; }
        public decimal? AdvanceAmount { get; set; }
    }

    public class ConsumerConnectionStatusMismatchViewModel
    {
        public long ConnectionHistoryId { get; set; }
        public long ConsumerId { get; set; }
        public int CurrentStatusId { get; set; }
        public int NewStatusId { get; set; }
    }
}
