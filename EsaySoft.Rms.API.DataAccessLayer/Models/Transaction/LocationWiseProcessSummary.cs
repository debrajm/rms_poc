using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class LocationWiseProcessSummary : BaseEntityModel
    {
        public long Id { get; set; }
        public int AdminHierarchyId { get; set; }
        public int FinyearId { get; set; }
        public int FinyearDetailId { get; set; }
        public long BillingGroupId { get; set; }
        public int CategoryId { get; set; }
        public int TariffId { get; set; }
        public long ActiveConsumerCount { get; set; }
        public long TempDisconnectConsumerCount { get; set; }
        public long PermDisconnetConsumerCount { get; set; }
        public long TotalReadingReceiveCount { get; set; }
        public long TotalValidReadingCount { get; set; }
        public long TotalInValidReadingCount { get; set; }
        public long TotalConsumerUnit { get; set; }
        public long TotalBilledConsumerCount { get; set; }
        public long TotalValidBillConsumerCount { get; set; }
        public long TotalInvalidBillConsumerCount { get; set; }
        public long TotalUnBilledCounsumerCount { get; set; }
        public decimal TotalBilledAmount { get; set; }
        public long FullPaidConsumerCount { get; set; }
        public long PartialPaidConsumerCount { get; set; }
        public decimal TotalReceiveAmount { get; set; }
        public long DefaulterCount { get; set; }
        public decimal TotalDefaulterAmount { get; set; }
        public string? Status { get; set; } = string.Empty;
        public DateTime LastProcessedOn { get; set; }
        public virtual Adminhierarchy? AdminHierarchy { get; set; }
        public virtual FinancialYear? Finyear { get; set; }
        public virtual FinancialYearDetail? FinyearDetail { get; set; }
        public virtual Billinggroup? BillingGroup { get; set; }
        public virtual Tariffcategory? Tariff { get; set; }
    }
}
