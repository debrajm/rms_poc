using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class RebateConsumerMappingViewModel
    {
        public long RebateConsumerMappingId { get; set; }
        public long RebateId { get; set; }
        public long ConsumerId { get; set; }
        public int RebateStartMonthId { get; set; }
        public int? RebateEndMonthId { get; set; }
        public int? FinancialYearDetailId { get; set; }
        public int? TotalRowNo { get; set; }
    }
}
