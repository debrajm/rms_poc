namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{

    public class ConsumerWisePaymentReport
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<PaymentConsumerReportViewModel>? Data { get; set; }
    }

    public class PaymentConsumerReportViewModel
    {
        public string? ParentAdminHierarchy { get; set; }

        public string? AdminHierarchy { get; set; }

        public long? Consumerid { get; set; }
        public string? ConsumerNo { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string? ModeOfPayment { get; set; }

        public string? Consumername { get; set; }

        public string? Tariffcode { get; set; }

        public string? PaymentReceiptNumber { get; set; }

        public decimal? Totalamountbilled { get; set; }

        public decimal? Totalamountreceived { get; set; }
    }
}
