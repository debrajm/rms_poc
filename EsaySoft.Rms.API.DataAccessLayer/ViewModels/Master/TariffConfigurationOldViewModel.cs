namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class TariffConfigurationOldViewModel : TariffCategoryViewModel
    {
        public int? TariffArchivalId { get; set; }
        public DateTime TariffConfigStartDate { get; set; }
        public List<TariffConfigureComponentOldViewModel>? lstTariffConfigComponents { get; set; }
        public bool IsEditable { get; set; } = false;
        public Guid? TariffArarchivalaltId { get; set; }
        public List<RebateTariffPlanMappingViewModel>? lstRebateTariffPlans { get; set; }
        public bool? IsMinimumPaidAmountApplicable { get; set; }
        public long? TariffPlanWiseMinPayAmountId { get; set; }
        public int? CalculationType { get; set; }
        public decimal? MinimumAmount { get; set; }
    }

    public class TariffConfigureComponentOldViewModel
    {
        public long Id { get; set; }
        public int TriffcomponentcategoryrateslabId { get; set; }
        public long Tariffcomponentid { get; set; }
        public Guid? Tariffcomponentaltid { get; set; }
        public string? Tariffcomponentsyscode { get; set; }
        public string? Tariffcomponentshortdesc { get; set; }
        public string? Tariffcomponentlongdesc { get; set; }
        public int Serviceid { get; set; }
        public bool Isactive { get; set; }
        public DateTime Createddate { get; set; }
        public int? Createdby { get; set; }
        public DateTime? Updateddate { get; set; }
        public int? Updatedby { get; set; }
        public bool Isdeleted { get; set; }
        public bool IsEditable { get; set; } = false;
        public int PaymentPrecedence { get; set; }
        public int PaymentPrecedenceId { get; set; }
        public bool IsTodApply { get; set; }
        public RateSlabViewModel? RateSlab { get; set; }
        public bool IsRebateApplicable { get; set; }
        public long? RebateTariffMappingId { get; set; }
        public long? RebateId { get; set; }
        public int? RebateStartYearId { get; set; }
        public int? RebateStartMonthId { get; set; }
        public int? RebateEndYearId { get; set; }
        public int? RebateEndMonthId { get; set; }
        public int? CategoryTypeId { get; set; }
    }
}
