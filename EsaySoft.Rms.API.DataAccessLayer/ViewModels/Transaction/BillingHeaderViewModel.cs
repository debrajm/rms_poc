using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class BillingHeaderViewModel
    {
        public long BillingHeaderId { get; set; }
        public long? BillNo { get; set; }
        public int ConsumerId { get; set; }
        public int? TariffCategoryId { get; set; }
        public int? DivisionId { get; set; }
        public int? SubDivisionId { get; set; }
        public long? BillingGroupId { get; set; }
        public int? FinyearId { get; set; }
        public int? FinyearDetailId { get; set; }
        public decimal? TotalConsumtionUnit { get; set; }
        public decimal? TotalBillAmount { get; set; }
        public decimal? TotalRebateAmount { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public decimal? TotalSubsidyAmount { get; set; }
        public decimal? TotalPayableAmount { get; set; }
        public string? BillStatus { get; set; }
        public string? YearMonth { get; set; }
        public DateTime? BillDate { get; set; }
        public DateTime? BillDueDate { get; set; }
        public string? CancelReason { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? CancelReasonId { get; set; }
        public int? ServiceId { get; set; }
        public string? ReceiptFileName { get; set; }
        public string? ReceiptFilePath { get; set; }
        public string? TariffCategoryDesc { get; set; }
        public List<BillingDetailViewModel>? BillingDetailVM { get; set; }
        public List<BillingRebateDetailViewModel>? BillingRebateDetailVM { get; set; }
    }
    public class BillingDetailViewModel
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
        public string? BillStatus { get; set; }
        public decimal? UnitConsume { get; set; }
        public string? TariffComponentDesc { get; set; }
        public List<BillingSlabDetailViewModel>? BillingSlabDetailVM { get; set; }
    }

    public class BillingRebateDetailViewModel()
    {
        public long RebatedDtailid { get; set; }
        public long? RebateId { get; set; }
        public long? BillingHeaderId { get; set; }
        public long? BillNo { get; set; }
        public int? TariffCategoryId { get; set; }
        public decimal? RebateAmount { get; set; }
        public decimal? SubsidyAmount { get; set; }
        public int? RebateType { get; set; }
    }
    public class BillingSlabDetailViewModel()
    {
        public long SlabDetailId { get; set; }
        public long? BillingDetailId { get; set; }
        public long? BillingHeaderId { get; set; }
        public long? BillNo { get; set; }
        public decimal? MinUnit { get; set; }
        public decimal? MaxUnit { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? ConsumeUnit { get; set; }
        public decimal? UnitamoUnt { get; set; }
    }


    public class ConsumerMeterInfoViewModel
    {
        public string? MeterNo { get; set; }
        public decimal CurrentReading { get; set; }
        public decimal PreviousReading { get; set; }
        public decimal CurrentConsumption { get; set; }
        public DateTime? PreviousReadingDate { get; set; }
        public DateTime? CurrentReadingDate { get; set; }
        public decimal? Cf { get; set; }
        public decimal SancLoad { get; set; }
        public decimal ConLoad { get; set; }
        public string? Status { get; set; }
    }

    public class BillingDetailViewModelv2
    {
        public long? BillingDetailId { get; set; }
        public string? TariffComponentShortDesc { get; set; }
        public decimal? UnitConsume { get; set; }
        public decimal? TotalPrice { get; set; }
        public int? TariffComponentCategoryId { get; set; }
    }

    public class BillingHeaderViewModelv2
    {
        public long BillingHeaderId { get; set; }
        public long? BillNo { get; set; }
        public DateTime? BillDate { get; set; }
        public DateTime? BillDueDate { get; set; }
        public decimal? TotalBillAmount { get; set; }
        public decimal? TotalPayableAmount { get; set; }
        public decimal? TotalConsumtionUnit { get; set; }
        public long ConsumerId { get; set; }
        public string? ConsumerName { get; set; }
        public string? ConsumerAddress { get; set; }
        public string? ConsumerNo { get; set; }
        public int? DivisionId { get; set; }
        public int? SubDivisionId { get; set; }
        public long? BillingGroupId { get; set; }
        public decimal? TotalRebateAmount { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public decimal? TotalSubsidyAmount { get; set; }
        public decimal? TotalEnergyCharge { get; set; }
        public string? YearMonth { get; set; }
        public decimal? CreditBalence { get; set; }
        public DateTime? BulkPrintDate { get; set; }
        public DateTime? IndividualPrintDate { get; set; }
        public decimal? ArrearAmount { get; set; }
        public List<BillingDetailViewModelv2> BillingDetails { get; set; } = new();
        public int? AdminHierarchyId { get; set; }
        public string? TariffCategoryDesc { get; set; }
        public decimal? Initialmeterunits { get; set; }
        public string? PhoneNumber { get; set; }
        public string? BillingPostCode { get; set; }
    }

    public class BillingModel
    {
        public BillingHeaderViewModelv2? BillingHeader { get; set; }
        public ConsumerMeterInfoViewModel? ConsumerMeterInfo { get; set; }
        public PaymentCollectionViewModelv2? PaymentCollection { get; set; }
        public CompanyViewModel? CompanySetting { get; set; }
        public ConsumerSupplyInfoViewModel? TariffCategorySupplyType { get; set; }
    }

    public class BillingHeaderViewModelv3
    {
        public long BillingHeaderId { get; set; }
        public string? ReceiptFileName { get; set; }
        public string? ReceiptFilePath { get; set; }
        public DateTime? BulkPrintDate { get; set; }
        public DateTime? IndividualPrintDate { get; set; }
    }

    public class ConsumerDueBillDetailsViewModel
    {
        public long BillingHeaderId { get; set; }
        public long? BillNo { get; set; }
        public DateTime? BillDate { get; set; }
        public decimal? TotalPayableAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? DueAmount { get; set; }
    }
}
