namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class TariffConfigurationViewModel
    {
        public long Id { get; set; }
        public int TariffCategoryId { get; set; }
        public string? TariffCategoryDesc { get; set; }
        public long TariffComponentId { get; set; }
        public string? TariffComponentDesc { get; set; }
        public int TariffComponentCategoryRateSlabId { get; set; }
        public int? RateSlabId { get; set; }
        public  string? RateSlabDesc { get; set; }
        public int PaymentPrecedenceId { get; set; }
        public int PrecedenceNo { get; set; }
        public int MinAmountCalculationTypeId { get; set; }
        public decimal MinimumAmount { get; set; }
        public bool? IsRebateApplicable { get; set; }
        public List<TariffRateSlabViewModel>? SlabData { get; set; }
        public List<TariffWiseRebateViewModel>? TariffRebateData { get; set; }
        public List<TariffComponentWiseRebateViewModel>? TariffComponentRebateData { get; set; }
        public string? TariffComponentCode { get; set; }
        public string? RateSlabType { get; set; }
        public int? ComponentTypeId { get; set; }
    }

    public class TariffConfigurationListViewModel
    {
        public int TariffCategoryId { get; set; }
        public string? TariffSysCode { get; set; }
        public string? TariffName { get; set; }
        public string? TariffDescription { get; set; }
        public int SupplyTypeId { get; set; }
        public string? SupplyName { get; set; }
        public int ComponentCount { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class TariffConfigurationComponentViewModel
    {
        public long Id { get; set; }
        public long TariffComponentId { get; set; }
        public string? TariffComponentCode { get; set; }
        public string? TariffComponentShortDesc { get; set; }
        public string? TariffComponentLongDesc { get; set; }
        public int? ComponentTypeId { get; set; }
        public int CalculationSequence { get; set; }
        public string? RateSlabCode { get; set; }
        public string? RateSlabDescption { get; set; }
        public bool IsTODApply { get; set; }
    }

    public class TariffRateSlabViewModel
    {
        public int TariffComponentCategoryRateSlabId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public long ComponentId { get; set; }
        public long? PercentComponentid { get; set; }
        public bool ValidationApplied { get; set; }
        public string? ValidationRule { get; set; }
        public decimal? ValidationValue { get; set; }
        public int? CalculationBasis { get; set; }
        public int? RateSlabId { get; set; }
        public List<TariffRateSlabDetailViewModel>? RateSlabDetail { get; set; }
    }

    public class TariffRateSlabDetailViewModel
    {
        public int Id { get; set; }
        public decimal? MinUnit { get; set; }
        public decimal? MaxUnit { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? UnitPercentage { get; set; }
        public int? UOMTypeId { get; set; }

    }

    public class TariffWiseRebateViewModel
    {
        public long RebateTariffPlanMappingId { get; set; }
        public long RebateId { get; set; }
        public int TariffCategoryId { get; set; }
        public int RebateStartMonthId { get; set; }
        public int? RebateEndMonthId { get; set; }
        public int StartMonthYearId { get; set; }
        public int EndMonthYearId { get; set; }
    }

    public class TariffComponentWiseRebateViewModel
    {
        public long RebateTariffMappingId { get; set; }
        public long? TariffCategoryTariffComponentId { get; set; }
        public long RebateId { get; set; }
        public int RebateStartMonthId { get; set; }
        public int? RebateEndMonthId { get; set; }
        public int StartMonthYearId { get; set; }
        public int EndMonthYearId { get; set; }
    }
}
