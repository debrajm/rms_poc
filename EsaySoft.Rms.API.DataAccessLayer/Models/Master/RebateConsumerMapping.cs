using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class RebateConsumerMapping : BaseEntity
    {
        public long RebateConsumerMappingId { get; set; }

        public long RebateId { get; set; }

        public long ConsumerId { get; set; }

        public int RebateStartMonthId { get; set; }
        public int? RebateEndMonthId { get; set; }
        public virtual RebateMaster? Rebate { get; set; }
        public virtual Consumer? Consumer { get; set; }
        public virtual FinancialYearDetail? RebateStartMonth { get; set; }
    }
}
