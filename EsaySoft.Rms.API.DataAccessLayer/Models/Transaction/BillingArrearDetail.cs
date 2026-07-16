using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class BillingArrearDetail : BaseEntityModel
    {
        public long Id { get; set; }
        public long BillHeaderId { get; set; }
        public long? BillNo { get; set; }
        public long ArrearBillHeaderId { get; set; }
        public long? ArrearBillNo { get; set; }
        public decimal ArrearAmount { get; set; }
        public DateTime BillDate { get; set; }
        public virtual BillingHeader? BillHeader { get; set; }
        public virtual BillingHeader? ArrearBillHeader { get; set; }
    }
}
