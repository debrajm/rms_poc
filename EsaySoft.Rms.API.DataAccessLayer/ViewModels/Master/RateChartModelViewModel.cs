namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class RateChartModelViewModel
    {
        public int SlNo { get; set; }
        public int RateCategoryId { get; set; }
        public string? RateCategory { get; set; } = string.Empty;
        public string? RateCategoryDesc { get; set; } = string.Empty;
        public long RateTypeId { get; set; }
        public string? RateTypeSyscode { get; set; } = string.Empty;
        public string? RateTypeLongDesc { get; set; } = string.Empty;
        public int RateSlabId { get; set; }
        public string? RateSlabType { get; set; } = string.Empty;
        public string? UomDesc { get;set; } = string.Empty;
        public int? RateSlabTypePeriodId { get; set; }
        public string? RateSlabTypePeriodDesc { get; set; } = string.Empty;
        public long? ComponentRebateid { get; set; }
        public decimal? ComponentRebateValue { get; set; }
        public int? RebateCalculationType { get; set; }
        public bool? IsRebateApplicable { get; set; }
        public string? Tariffcategorydesc { get; set; }
        public string? Tariffcomponentdesc { get; set; }
        public decimal? ComponentSubsidyAmount { get; set; }
        public int? ComponentCategoryTypeId { get; set; }
        public int? ComponentSequenceId { get; set; }
    }
}
