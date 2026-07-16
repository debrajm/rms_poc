namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class FinalBillModel
    {
        public int SLNO { get; set; }
        public long ConsumerId { get; set; }
        public string? ConsumerName { get; set; } = string.Empty;
        public string? RateCategoryDesc { get; set; } = string.Empty;
        public string? RateTypeLongDesc { get; set; } = string.Empty;
        public string? SlabType { get; set; } = string.Empty;
        public int RateSlabId { get; set; }
        public int? RateSlabMin { get; set; }
        public int? RateSlabMax { get; set; }
        public decimal RateSlabPrice { get; set; }
        public bool IsMMFCAdd { get; set; }
        public bool? IsRebateApply { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalBillAmount { get; set; }
        public int Tariffcategoryid { get; set; }
        public int? Tariffcomponentid { get; set; }
        public int? Divisionid { get; set; }
        public int? Subdivisionid { get; set; }
        public int Billinggroupid { get; set; }
        public int? ComponentRebateid { get; set; }
        public decimal? ComponentRebateamount { get; set; }
        public int? TariffPlanMappingRebateId { get; set; }
        public decimal? TariffPlanMappingRebateAmount { get; set; }
        public decimal? UnitPercentage { get; set; }
        public decimal? TotalRebateamount { get; set; }
        public decimal? unitConsume { get; set; }
        public decimal? calculatedSlabPrice { get; set; }
        public string? Tariffcategorydesc { get; set; }
        public string? Tariffcomponentdesc { get; set; }
        public decimal? ComponentSubsidyamount { get; set; }
        public int? TariffPlanMappingSubsidyId { get; set; }
        public decimal? TariffPlanMappingSubsidyAmount { get; set; }
        public decimal? TotalSubsidyAmount { get; set; }
        public decimal? ComponentTaxamount { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public int? RebateType { get; set; }
        public int? ComponentCategoryType { get; set; }
        public int AdminHierarchyId { get; set; }
        public int? DueDateBasis { get; set; }
        public int? DueDay { get; set; }
    }
}
