using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class MonthlypaymentprocessdetailArchival : BaseEntity
    {
        public long Id { get; set; }
        public long Monthlypaymentprocessdetailid { get; set; }

        public long? Monthlypaymentprocessid { get; set; }

        public long? Paymentcollectionid { get; set; }

        public int? Tariffcategoryid { get; set; }

        public long? Tariffcomponentid { get; set; }

        public decimal? Componentamount { get; set; }

        public decimal? Componentpaidamount { get; set; }

        public decimal? Componentdueamount { get; set; }

        public decimal? Totaladjustmentamount { get; set; }

        public DateTime? Paymentadjustmentdate { get; set; }
        public bool IsCancelled { get; set; }
        public int CancelledBy { get; set; }
        public string? CancelReason { get; set; }
        public int CancelReasonId { get; set; }
    }
}
