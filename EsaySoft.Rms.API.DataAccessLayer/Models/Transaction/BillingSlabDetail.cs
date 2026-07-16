using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class BillingSlabDetail : BaseEntityModel
    {
        public long SlabDetailId { get; set; }
        public long? BillingDetailId { get; set; }
        public long? BillNo { get; set; }
        public decimal? MinUnit { get; set; }
        public decimal? MaxUnit { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? ConsumeUnit { get; set; }
        public decimal? UnitAmount { get; set; }
        public int? RateSlabDetailId { get; set; }
        public virtual BillingDetail? BillingDetail { get; set; }
        public virtual Rateslabdetail? RateSlabDetail { get; set; }
    }
}
