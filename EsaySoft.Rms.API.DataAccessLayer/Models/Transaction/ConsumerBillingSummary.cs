using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class ConsumerBillingSummary : BaseEntityModel
    {
        public long Id { get; set; }
        public long ConsumerId { get; set; }
        public decimal? LastMeterReading { get; set; }
        public DateTime? LastMeterReadingDate { get; set; }
        public decimal? LastConsumeUnit { get; set; }
        public decimal? AverageReading { get; set; }
        public long? BillingHeaderId { get; set; }
        public string? LastBillNo { get; set; }
        public decimal? LastBillAmount { get; set; }
        public long? PaymentCollectionDetailId { get; set; }
        public decimal? LastPaidAmount { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public decimal? DueAmount { get; set; }
        public decimal? AdvanceAmount { get; set; }

        public virtual Consumer?  Consumer { get; set; }
        public virtual BillingHeader? BillingHeader { get; set; }
        public virtual PaymentcollectionDetail? PaymentcollectionDetail { get; set; }
    }
}
