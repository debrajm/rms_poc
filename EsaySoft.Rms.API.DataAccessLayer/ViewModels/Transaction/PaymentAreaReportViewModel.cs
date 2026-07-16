namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{

    public class AreaWisePaymentReport
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<PaymentAreaReportViewModel>? Data { get; set; }
    }

    public class PaymentAreaReportViewModel
    {
        public string? ParentAdminHierarchy { get; set; }

        public string? AdminHierarchy { get; set; }

        public long? TotalConsumers { get; set; }

        public long? TotalConsumersBilled { get; set; }

        public decimal? TotalAmountBilled { get; set; }

        public long? TotalConsumersPaid { get; set; }

        public decimal? TotalAmountReceived { get; set; }
    }
}
