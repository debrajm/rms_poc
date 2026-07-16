namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{
    public class DashboardWidgetViewModel
    {
        public string? Title { get; set; }
        public string? Value { get; set; }
        public List<DashboardWidgetViewModel>? Childs { get; set; }
    }

    public class DashboardViewModel
    {
        public List<DashboardWidgetViewModel>? Widgets { get; set; }
        public List<DashboardThreeMonthDataViewModel>? LastThreeMonthData { get; set; }
        public List<DashboardOfficeWiseDataViewModel>? OfficeWiseData { get; set; }
        public List<DashboardDefaulterAnalysisViewModel>? DefaulterData { get; set; }
        public DashboardConsumerTrendViewModel? ConsumerTrendData { get; set; }
        public DashboardConsumerBilledStatusViewModel? ConsumerBilledStatusData { get; set; }
        public DashboardConsumerCollectionStatusViewModel? ConsumerCollectionStatusData { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencySymbol { get; set; }

    }

    public class DashboardDataViewModel
    {
        public long TotalConsumer { get; set; }
        public long TotalToBeBilled { get; set; }
        public long TotalBilled { get; set; }
        public long TotalUnBilled { get; set; }
        public string? TotalConsumerUnit { get; set; }
        public string? TotalBilledAmount { get; set; }
        public long TotalConsumerPaid { get; set; }
        public string? TotalReceiveAmount { get; set; }
        public long DefaulterCount { get; set; }
        public string? TotalDefaulterAmount { get; set; }
    }

    public class DashboardThreeMonthDataViewModel : DashboardDataViewModel
    {
        public int MonthId { get; set; }
        public string? MonthName { get; set; }
    }

    public class DashboardOfficeWiseDataViewModel : DashboardDataViewModel
    {
        public int AdminHierarchyId { get; set; }
        public string? AdminHierarchyName { get; set; }
    }

    public class DashboardDefaulterAnalysisViewModel 
    {
        public string? CategoryName { get; set; }
        public long DefaulterCount { get; set; }
        public string? ColorCode { get; set; }
        public decimal DefaulterAmount { get; set; }
        public string? Unit { get; set; }
        public string? Currency { get; set; }
    }

    public class TariffCategoryViewModel
    {
        public string? Title { get; set; }
        public string? ColorCode { get; set; }
        public string? Category { get; set; }
    }

    public class DashboardConsumerTrendViewModel
    {
        public List<TariffCategoryViewModel>? TariffCategory { get; set; }
        public dynamic? Data { get; set; }
    }

    public class DashboardConsumerBilledStatusViewModel
    {
        public List<TariffCategoryViewModel>? TariffCategory { get; set; }
        public dynamic? Amount { get; set; }
        public dynamic? BilledUnits { get; set; }
        public dynamic? Data { get; set; }
    }

    public class DashboardConsumerCollectionStatusViewModel
    {
        public List<TariffCategoryViewModel>? TariffCategory { get; set; }
        public dynamic? Amount { get; set; }
        public dynamic? ConsumersPaid { get; set; }
        public dynamic? Data { get; set; }
    }


}
