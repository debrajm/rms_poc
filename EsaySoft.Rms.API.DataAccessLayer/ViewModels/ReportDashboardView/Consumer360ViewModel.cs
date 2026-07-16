using EsaySoft.Rms.API.DataAccessLayer.Arguments;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{

    public class Consumer360ViewModel
    {
        public long ConsumerId { get; set; }
        public string? ConsumerNo { get; set; }
        public string? ServiceAccountNo { get; set; }
        public string? ConsumerName { get; set; }
        public string? ConsumerGuardianName { get; set; }
        public string? Street { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? AreaType { get; set; }
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
        public string? MeterNo { get; set; }
        public DateTime? MeterInstallDate { get; set; }
        public string? TariffCategory { get; set; }
        public decimal? Load { get; set; }
        public string? Phase { get; set; }
        public string? ConsumerStatus { get; set; }
        public string? EBillRegistered { get; set; }
        public string? ConnectionPurpose { get; set; }
        public string? PremiseId { get; set; }
        public string? ApplicantType { get; set; }
        public string? BankName { get; set; }
        public string? IFSCCode { get; set; }
        public string? AccountNo { get; set; }
        public string? AccountType { get; set; }
        public string? IsDiscomEmployee { get; set; }
        public string? DiscomEmpCode { get; set; }
        public string? DiscomEmpDesignation { get; set; }
    }

    public class Consumer360BillingViewModel
    {
        public long BillId { get; set; }
        public string? BillMonth { get; set; }
        public long? BillNo { get; set; }
        public DateTime? BillDate { get; set; }
        public decimal? PreviousReading { get; set; }
        public decimal? CurrentReading { get; set; }
        public decimal? Consumption { get; set; }
        public decimal? UnitCharges { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? Rebate { get; set; }
        public decimal? Subsidy { get; set; }
        public decimal? CurrentBillAmount { get; set; }
        public decimal? Arrear { get; set; }
        public decimal? TotalBillMonth { get; set; }
        public DateTime? ReadingDate { get; set; }
        public DateTime? BillDueDate { get; set; }
        public string? ChangeType { get; set; }
        public string? ReceiptFilePath { get; set; }
    }

    public class Consumer360SearchParam : BaseSearchShortParams
    {
        public long? ConsumerId { get; set; }
    }

    public class Consumer360PaymentViewModel
    {
        public long? ReceiptId { get; set; }
        public long? BillId { get; set; }
        public string? BillMonth { get; set; }
        public long? BillNo { get; set; }
        public DateTime? BillDate { get; set; }
        public string? ReceiptNo { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public decimal? PaidAmount { get; set; }
        public string? PaymentMode { get; set; }
        public bool IsAdvanceReceipt { get; set; }
        public DateTime? CreatedOn { get; set; }
    }

    public class Consumer360MeterChangeViewModel
    {
        public int MeterId { get; set; }
        public string? MeterNo { get; set; }
        public DateTime? MeterChangeDate { get; set; }
        public string? Phase { get; set; }
        public decimal? MF { get; set; }
        public string? MeterMake { get; set; }
        public long? Displaydigit { get; set; }
    }

    public class Consumer360MeterDetailViewModel
    {
        public string? Month { get; set; }
        public string? Year { get; set; }
        public int MeterId { get; set; }
        public string? MeterNo { get; set; }
        public string? MeterMake { get; set; }
        public string? MeterType { get; set; }
        public string? ConnectionType { get; set; }
        public string? Communicationtype { get; set; }
        public string? MaterCategory { get; set; }
        public string? MeterOwnerType { get; set; }
        public decimal? MeterRatio { get; set; }
        public decimal? Accuracy { get; set; }
        public decimal? MF { get; set; }
        public DateTime? MeterInstallDate { get; set; }
        public DateTime? PresentReadingDate { get; set; }
        public decimal? PresentReading { get; set; }
        public DateTime? PreviousReadingDate { get; set; }
        public decimal? PreviousReading { get; set; }
        public decimal? Consumption { get; set; }
        public string? MeterTestingDate { get; set; }
        public decimal? MeterTestingReading { get; set; }
        public string? MeterStatus { get; set; }
        public string? ConsumerNo { get; set; }
        public decimal? InitialMeterUnit { get; set; }
    }

    public class Consumer360ConsumerChangeViewModel
    {
        public string? ConsumerNo { get; set; }
        public string? RequestNo { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? FieldName { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime? ChangeDate { get; set; }
        public string? ChangedBy { get; set; }
    }

    public class Consumer360ConsumerSupplyViewModel
    {
        public string? ConsumerNo { get; set; }
        public string? ConnectionType { get; set; }
        public string? Classification { get; set; }
        public string? TariffCategory { get; set; }
        public DateTime? TariffApplicableFrom { get; set; }
        public decimal SanctionLoad { get; set; }
        public decimal ConnectionLoad { get; set; }
        public decimal ContractDemandLoad { get; set; }
        public string? LoadType { get; set; }

    }

    public class Consumer360ConnectionHistoryViewModel
    {
        public string? ConsumerNo { get; set; }
        public string? ServiceAccountNo { get; set; }
        public DateTime? ConnectionStartDate { get; set; }
        public DateTime? ConnectionEndDate { get; set; }
        public string? ConnectionStatus { get; set; }
        public string? RequestNo { get; set; }
        public string? Remarks { get; set; }

    }
}
