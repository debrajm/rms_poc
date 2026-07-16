using EsaySoft.Rms.API.DataAccessLayer.Arguments;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class MeterDataValidationViewModel
    {
        public int Year { get; set; }
        public string? MonthName { get; set; }
        public string? BillingGroupTitle { get; set; }
        public string? BillingCycleTitle { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalMeterCount { get; set; }
        public int ValidCount { get; set; }
        public int WarningCount { get; set; }
        public int AverageCount { get; set; }
        public int PendingCount { get; set; }
        public DateTime? ValidationDateTime { get; set; }
    }

    public class MeterDataValidationStatusViewModel
    {
        public string? BillingGroupTitle { get; set; }
        public string? BillingCycleTitle { get; set; }
        public string? ConsumerNo { get; set; }
        public string? MeterId { get; set; }
        public int ValidationStatus { get; set; }
        public DateTime? ValidationDateTime { get; set; }
        public long ConsumerId { get; set; }
    }

    public class MeterDataValidationRunViewModel
    {
        public int AdminHierarchyId { get; set; }
        public int BillingGroupId { get; set; }
        public int BillingCycleId { get; set; }
        public int Finyeardetailid { get; set; }
        public int Finyearid { get; set; }
    }

    public class MeterValidateDataViewMode
    {
        public long MeterReadingId { get; set; }
        public long ConsumerId { get; set; }
        public string? ConsumerNo { get; set; }
        public decimal? PastMeterReading { get; set; }
        public decimal? CurrentMeterReading { get; set; }
        public decimal? CurrentConsumedUnit { get; set; }
        public string? Status { get; set; }
        public decimal? Mdkva { get; set; }
        public DateTime? MeterReadingDate { get; set; }
        public bool IsAccept { get; set; }
        public bool IsModification { get; set; }
        public bool IsAssessment { get; set; }
        public string? MeterId { get; set; }
        public int TotalRowNo { get; set; }
        public string? Remarks { get; set; }
    }


    public class MeterValidationSearchParam : BaseSearchShortParams
    {
        public int AdminHierarchyId { get; set; }
        public int BillingGroupId { get; set; }
        public int BillingCycleId { get; set; }
        public int Finyearid { get; set; }
        public int finyeardetailid { get; set; }
        public int ValidationStatusId { get; set; }

    }
}
