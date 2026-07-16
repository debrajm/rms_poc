using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class BillingDetail : BaseEntityModel
    {
        public long BillingDetailId { get; set; }
        public long BillHeaderId { get; set; }
        public long? BillNo { get; set; }
        public int? TariffCategoryId { get; set; }
        public long? TariffComponentId { get; set; }
        public string? SlabType { get; set; }
        public decimal? UnitPercent { get; set; }
        public int? ComponentRebateId { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? ComponentRebateAmount { get; set; }
        public decimal? CalculatedAmount { get; set; }
        public decimal? DueAmount { get; set; }
        public string? BillStatus { get; set; }
        public decimal? UnitConsume { get; set; }
        public decimal? ComponentSubsidyAmount { get; set; }
        public virtual BillingHeader? BillHeader { get; set; }
        public virtual Tariffcategory? TariffCategory { get; set; }
        public virtual Tariffcomponent? TariffComponent { get; set; }
        public virtual ICollection<BillingSlabDetail> GenerateBillSlabDetail { get; set; } = new List<BillingSlabDetail>();
    }
}
