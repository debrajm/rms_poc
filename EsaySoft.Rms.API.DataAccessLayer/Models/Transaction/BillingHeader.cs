using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class BillingHeader : BaseEntityModel
    {
        public long BillingHeaderId { get; set; }
        public long? BillNo { get; set; }
        public long ConsumerId { get; set; }
        public int TariffCategoryId { get; set; }
        public int? DivisionId { get; set; }
        public int? SubDivisionId { get; set; }
        public int AdminHierarchyId { get; set; }
        public long? BillingGroupId { get; set; }
        public int FinyearId { get; set; }
        public int FinyearDetailId { get; set; }
        public decimal TotalConsumtionUnit { get; set; }
        public decimal UnitCharges { get; set; }
        public decimal TotalBillAmount { get; set; }
        public decimal? TotalRebateAmount { get; set; }
        public decimal? TotalSubsidyAmount { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public decimal? ArrearAmount { get; set; }
        public decimal TotalPayableAmount { get; set; }
        public decimal? CurrentDueAmount { get; set; }
        public string? BillStatus { get; set; }
        public string? YearMonth { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime BillDueDate { get; set; }
        public bool IsCancel { get; set; }
        public string? CancelReason { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? CancelReasonId { get; set; }
        public int? ServiceId { get; set; }
        public string? ReceiptFileName { get; set; }
        public string? ReceiptFilePath { get; set; }
        public string? BillBasis { get; set; }
        public DateTime? BulkPrintDate { get; set; }
        public DateTime? IndividualPrintDate { get; set; }
        public bool IsLocked { get; set; }
        public DateTime? BillCancellationDate { get; set; }
        public virtual Tariffcategory? TariffCategory { get; set; }
        public virtual Consumer? Consumer { get; set; }
        public virtual Billinggroup? BillingGroup { get; set; }
        public virtual FinancialYearDetail? FinancialYearDetail { get; set; }
        public virtual FinancialYear? FinancialYear { get; set; }
        public virtual Adminhierarchy? AdminHierarchy { get; set; }
        public virtual ICollection<BillingDetail> BillingDetails { get; set; } = new List<BillingDetail>();
        public virtual ICollection<BillingRebateDetail> GetBillingRebateDetails { get; set; } = new List<BillingRebateDetail>();
        public virtual ICollection<BillingArrearDetail> BillingArrearDetails { get; set; } = new List<BillingArrearDetail>();
        public virtual ICollection<BillingArrearDetail> ArrearBillBillingArrearDetails { get; set; } = new List<BillingArrearDetail>();
        public virtual ICollection<Paymentcollection> Paymentcollections { get; set; } = new List<Paymentcollection>();
        public virtual ICollection<PaymentcollectionDetail>? PaymentcollectionDetails { get; set; } = new List<PaymentcollectionDetail>();
        public virtual ICollection<ConsumerBillingSummary>? ConsumerBillingSummaries { get; set; }
    }
}
