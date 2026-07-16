using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class TariffPlanComponentWiseMinPayAmount : BaseEntity
    {
        public long TariffPlanComponentWiseMinPayAmountId { get; set; }
        public int TariffCategoryId { get; set; }
        public long TariffComponentId { get; set; }

        /// <summary>
        /// Lookup Value --> REBATE_CALCULATION_TYPE
        /// 761 = Fixed Amount, 762 = Percentage
        /// </summary>
        public int CalculationType { get; set; }
        public decimal Amount { get; set; }

        public virtual Tariffcomponent? TariffComponent { get; set; }
        public virtual Tariffcategory? TariffCategory { get; set; }
    }
}
