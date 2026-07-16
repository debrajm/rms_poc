namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class RebateTariffPlanMappingViewModel
    {
        public long RebateTariffPlanMappingId { get; set; }
        public long RebateId { get; set; }
        public int? TariffCategoryId { get; set; }
        public int RebateStartMonthId { get; set; }
        public int? RebateEndMonthId { get; set; }
        public int? RebateStartYearId { get; set; }
        public int? RebateEndYearId { get; set; }
        public bool IsRebateApplicable { get; set; }
        public int TotalRowNo { get; set; }
    }
    public class TariffRebateVM
    {
        public int? TariffCategoryId { get; set; }
        public long RebateId { get; set; }
        public decimal RebateValue { get; set; }
        public int RebateCalculationType { get; set; }
        public int RebateType { get; set; }
        public int StartMonth { get; set; }
        public int? EndMonth { get; set; }
    }
}
