using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class CRMSPaymentInfo : BaseEntity
    {
        public long Id { get; set; }

        public long? ConsumerId { get; set; }

        public string ConsumerApplicationNo { get; set; } = string.Empty;

        public long CRMServiceRequestId { get; set; }

        public string? ReferenceNo { get; set; }

        public string ApplicantName { get; set; } = string.Empty;

        public string? ConnectionType { get; set; }

        public string? Office { get; set; }

        public string? SupplyType { get; set; }

        public string? LoadType { get; set; }

        public string? Phase { get; set; }

        public string? TariffCategory { get; set; }

        public decimal TotalPayableAmount { get; set; }

        public decimal? PaidAmount { get; set; }

        public DateTime? PaymentCollectionDate { get; set; }

        public decimal? DueAmount { get; set; }

        public bool IsPaymentDone { get; set; }

        public bool IsSyncedWithCRMS { get; set; }
        public bool IsCanceled { get; set; }

        public virtual Consumer? Consumer { get; set; }
        public virtual List<CRMSPaymentDetail>? CRMSPaymentDetails { get; set; }

    }
}
