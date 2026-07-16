namespace EsaySoft.Rms.API.DataAccessLayer.Arguments
{
    public class UnBilledReport : BaseSearchShortParams
    {
        public int? FinYearDetailId { get; set; }
        public List<int>? AdminHierarchyIds { get; set; }
        public int? TariffCategoryId { get; set; }
    }


    public class UnBilledDetailedReportSearchParams : BaseSearchShortParams
    {
        public int? FinYearDetailId { get; set; }
        //public List<int>? AdminHierarchyIds { get; set; }
        public int AdminHierarchyId { get; set; }
        public int? TariffCategoryId { get; set; }
    }
}
