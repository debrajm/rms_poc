using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class BillingRebateDetail : BaseEntityModel
    {
        public long RebatedDtailid { get; set; }
        public long? RebateId { get; set; }
        public long? BillingHeaderId { get; set; }
        public long? BillNo { get; set; }
        public int? TariffCategoryId { get; set; }
        public decimal? RebateAmount { get; set; }
        public decimal? SubsidyAmount { get; set; }
        public virtual BillingHeader? BillingHeader { get; set; }
        public virtual RebateMaster? Rebate { get; set; }
        public virtual Tariffcategory? TariffCategory { get; set; }
    }
}
