namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class PaymentModeReportViewModel
    {
        public List<SubdivisionWiseReport>? SubdivisionWise { get; set; }
        public Dictionary<string, ModeWiseTotal>? ModeWiseTotals { get; set; }
        public OverallTotal? OverallTotals { get; set; }

    }

    public class ModeWiseTotal
    {
        public int? TotalReceipts { get; set; }
        public decimal? TotalAmount { get; set; }
    }

    public class OverallTotal
    {
        public int TotalNoOfReceipt { get; set; }
        public decimal? TotalAmountReceived { get; set; }
    }

    public class SubdivisionWiseReport
    {
        public string? Division { get; set; }
        public string? Subdivision { get; set; }
        public int TotalNoOfReceipt { get; set; }
        public decimal TotalAmountReceived { get; set; }
        public Dictionary<string, PaymentModeSummary> PaymentModes { get; set; } = new();
    }

    public class PaymentModeSummary
    {
        public string? Mode { get; set; }
        public int? NoOfReceipt { get; set; }
        public decimal? AmountReceived { get; set; }
    }

}
