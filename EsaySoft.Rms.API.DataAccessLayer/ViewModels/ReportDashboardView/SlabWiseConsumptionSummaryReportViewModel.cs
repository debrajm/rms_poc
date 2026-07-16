using EsaySoft.Rms.API.DataAccessLayer.Arguments;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{

    public class SlabWiseConsumptionSummaryViewModel
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<SlabWiseConsumptionSummaryReportViewModel>? Data { get; set; }
    }

    public class SlabWiseConsumptionSummaryReportViewModel
    {
        public int FinYearId { get; set; }
        public int? FinYearDetailId { get; set; }
        public string? Year { get; set; }
        public int? FromMonth { get; set; }
        public string? FromMonthText { get; set; }
        public string? ToYear { get; set; }
        public int? ToMonth { get; set; }
        public string? ToMonthText { get; set; }
        public int? ParentAdminHierarchyId { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? AdminHierarchy { get; set; }
        public int? TariffCategoryId { get; set; }
        public string? TariffCategory { get; set; }
               
        public List<SlabDetailModel>? slabdetailModel { get; set; }

        // Slab 1
        public int? Slab1_NoOfBill { get; set; } = 0;
        public decimal? Slab1_UnitBilled { get; set; } = 0;
        public decimal? Slab1_Amount { get; set; } = 0;

        // Slab 2
        public int? Slab2_NoOfBill { get; set; } = 0;
        public decimal? Slab2_UnitBilled { get; set; } = 0;
        public decimal? Slab2_Amount { get; set; } = 0;

        // Slab 3
        public int? Slab3_NoOfBill { get; set; } = 0;
        public decimal? Slab3_UnitBilled { get; set; } = 0;
        public decimal? Slab3_Amount { get; set; } = 0;

        public int? TotalBills { get; set; }
        public decimal? TotalUnits { get; set; }
        public decimal? TotalAmount { get; set; }

    }

    public class SlabDetailModel
    {
        public int? Minunit { get; set; }
        public int? Maxunit { get; set; }
        public long? SlabDetailId { get; set; }
        public int? RateSlabDetailId { get; set; }
        public string? SlabName { get; set; }
        public string? SlabDescription { get; set; }
        public int? NoOfBill { get; set; }
        public decimal? UnitBilled { get; set; }
        public decimal? Amount { get; set; }
    }

    public class SlabWiseConsumptionDetailSearchFilter : BaseSearchShortParams
    {
        public int? TariffCategoryId { get; set; }
        public int? AdminHierarchyId { get; set; }
        public int? Minunit { get; set; }
        public int? Maxunit { get; set; }
        public int? FromMonth { get; set; }
        public int? ToMonth { get; set; }
        public int? RateSlabDetailId { get; set; }
        public int? Year { get; set; }
        public int? ToYear { get; set; }
            
    }
    public class SlabWiseConsumptionDetailReportViewModel
    {
        public int? Year { get; set; }
        public int? ToYear { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public string? AdminHierarchy { get; set; }
        public long ConsumerId { get; set; }
        public string? ConsumerNo { get; set; }
        public string? ConsumerName { get; set; }
        public long? BillNo { get; set; }
        public string? MeterNo { get; set; }
        public int? TariffCategoryId { get; set; }
        public string? TariffCategory { get; set; }
        public decimal? TotalConsumption { get; set; }
        public decimal? TotalAmount { get; set; }
        //public int? RateSlabDetailId { get; set; }
        public long? SlabDetailId { get; set; }

    }

    public class YearMonthModel
    {
        public int YearId { get; set; }
        public  string? YearCode { get; set; }
        public string?  YearName { get; set; }
        public int MonthId { get; set; }
        public string? MonthName { get; set; }
        public string? MonthCode { get; set; }
        public int MonthNumber { get; set; }
    }
}
