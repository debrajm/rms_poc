namespace EsaySoft.Rms.API.DataAccessLayer.Arguments
{
    public class BaseSearchParams
    {
        public string? OrderByColumn { get; set; }
        public bool OrderBy { get; set; }
        public int PageSize { get; set; } = 10;
        public int PageNo { get; set; }
    }

    public class BaseSearchShortParams : BaseSearchParams
    {
        public string? SearchColumn { get; set; }
        public string? SearchText { get; set; }
        public string? SearchDataType { get; set; }
        public int? FinYearId { get; set; }

    }

    public class SummaryReportParam : BaseSearchParams
    {
        public int? FinYearId { get; set; }
        public int? FinYearDetailId { get; set; }
        public List<int>? TariffCategoryIds { get; set; }
        public List<int>? AdminHierarchyIds { get; set; }
    }

    public class SummaryReportDateParam : SummaryReportParam
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class DetailReportParam : BaseSearchParams
    {
        public int? FinYearDetailId { get; set; }
        public int TariffCategoryId { get; set; }
        public int AdminHierarchyId { get; set; }
    }

    public class DetailReportDateParam : DetailReportParam
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class DateRange
    {
        public DateTime StartDisplay { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
