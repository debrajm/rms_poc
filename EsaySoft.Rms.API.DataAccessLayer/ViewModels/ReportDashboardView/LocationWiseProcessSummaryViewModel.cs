namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{
    public class LocationWiseProcessSummaryViewModel
    {
        public long Id { get; set; }
        public int AdminHierarchyId { get; set; }
        public string? AdminHierarcyName { get; set; }
        public int FinyearId { get; set; }
        public string? FinyearDesc { get; set; }
        public int FinyearDetailId { get; set; }
        public string? MonthName { get; set; }
        public long BillingGroupId { get; set; }
        public string? BillingGroupName { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? CategoryColorCode { get; set; }
        public int TariffId { get; set; }
        public string? TariffName { get; set; }
        public long ActiveConsumerCount { get; set; }
        public long TempDisconnectConsumerCount { get; set; }
        public long PermDisconnetConsumerCount { get; set; }
        public long TotalReadingReceiveCount { get; set; }
        public long TotalValidReadingCount { get; set; }
        public long TotalInValidReadingCount { get; set; }
        public long TotalConsumerUnit { get; set; }
        public long TotalBilledConsumerCount { get; set; }
        public long TotalValidBillConsumerCount { get; set; }
        public long TotalInvalidBillConsumerCount { get; set; }
        public long TotalUnBilledCounsumerCount { get; set; }
        public decimal TotalBilledAmount { get; set; }
        public long FullPaidConsumerCount { get; set; }
        public long PartialPaidConsumerCount { get; set; }
        public decimal TotalReceiveAmount { get; set; }
        public long DefaulterCount { get; set; }
        public decimal TotalDefaulterAmount { get; set; }
        public string? Status { get; set; } = string.Empty;
        public DateTime LastProcessedOn { get; set; }
    }
}
