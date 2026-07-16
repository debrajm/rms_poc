using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class RebateTariffMappingViewModel
    {
        public long RebateTariffMappingId { get; set; }

        public long RebateId { get; set; }

        public long? TariffComponentId { get; set; }
        public int? TariffCategoryId { get; set; }

        public int RebateStartMonthId { get; set; }
        public int? RebateEndMonthId { get; set; }
        public int TotalRowNo { get; set; }
    }
    public class RebateTariffMappingVM
    {
        public long RebateTariffMappingId { get; set; }
        public long RebateId { get; set; }
        public long? TariffComponentId { get; set; }
        public int? TariffCategoryId { get; set; }
        public int RebateStartMonthId { get; set; }
        public int? RebateEndMonthId { get; set; }
        public decimal? RebateValue { get; set; }
        public int? RebateCalculationTypeId { get; set; }
    }


}
