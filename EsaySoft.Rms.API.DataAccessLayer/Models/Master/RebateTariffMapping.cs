using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class RebateTariffMapping : BaseEntity
    {
        public long RebateTariffMappingId { get; set; }
        public long RebateId { get; set; }

        public long? TariffComponentId { get; set; }
        public int? TariffCategoryId { get; set; }
        public int RebateStartMonthId { get; set; }
        public int? RebateEndMonthId { get; set; }
        public long? TariffCategoryTariffComponentId { get; set; }

        public virtual RebateMaster? Rebate { get; set; }
        public virtual Tariffcomponent? Tariffcomponent { get; set; }
        public virtual Tariffcategory? TariffCategory { get; set; }
        public virtual FinancialYearDetail? RebateStartMonth { get; set; }
        public virtual FinancialYearDetail? RebateEndMonth { get; set; }
        public virtual Tariffcategorytariffcomponent? TariffCategoryTariffComponent { get; set; }

    }
}
