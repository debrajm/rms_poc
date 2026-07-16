using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class MeterReadingDTO
    {
        public ConfigurationViewModel? ConfigurationVM { get; set; }
        public ConsumerDetailsViewModel? ConsumerDetailsVM { get; set; }
        public ManualMeterEntryGasViewModel? ManualMeterEntryGasViewModel { get; set; }
        public ManualMeterReadingDetailViewModel? MeterReadingDetailVM { get; set; }
        //public ManualMeterEntryViewModel ManualMeterEntryVM { get; set; }

        public bool isBillGenerated { get; set; }
    }

    public class ConfigurationViewModel
    {
        public int BillMonth { get; set; }
        public int BillYear { get; set; }
        public DateTime BillPeriodFrom { get; set; }
        public DateTime BillPeriodTo { get; set; }
        public DateTime ReadingDate { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime BillGenerationDate { get; set; }
        public DateTime BillPrintingDate { get; set; }
        public DateTime PaymentDueDate { get; set; }
        public DateTime CutOffDate { get; set; }
    }

    public class ConsumerDetailsViewModel
    {
        public string? ConsumerNo { get; set; }
        public string? ConsumerMSN { get; set; }
        public string? ConsumerName { get; set; }
        public string? AdminHierarchyDesc { get; set; }
        public string? SupplyType { get; set; }
        public int? MeterPhaseType { get; set; }
        public decimal? LastReadingKwh { get; set; }
        public DateTime? Meterinstallationdate { get; set; }
        public string? MeterId { get; set; }
        public int? TariffCategoryId { get; set; }
        public string? TariffCategory { get; set; }
        public decimal? MF { get; set; }
        public long? ConsumerId { get; set; }
        public string? MeterPhase { get; set; }
        public string? UtilityType { get; set; }
        public decimal? Minthresholdlimit { get; set; }
        public decimal? Maxthresholdlimit { get; set; }
    }

    public class ManualMeterReadingDetailViewModel
    {
        public decimal? LastReadingKwh { get; set; }
        public decimal? LastReadingKvah { get; set; }
        public decimal? LastReadingRKvah { get; set; }
        public int? MeterPhaseType { get; set; }
        public string? MeterPhase { get; set; }
        public decimal? LastReadingScm { get; set; }
        public bool? isBillGenerate { get; set; }
        public decimal? mf { get; set; }
        public string? ReadingStatus { get; set; }
        public string? Remarks { get; set; }
        public DateTime? MeterReadingDate { get; set; }
        public DateTime? LastRedingDate { get; set; }
        public decimal? LastConsumeUnit { get; set; }
    }


    public class ManualMeterEntryViewModel //MeterReadingDTO
    {
        public int KWH { get; set; }
        public int KVAH { get; set; }
        public int RKVAH { get; set; }
        public int MDKVA { get; set; }
        public int ReliabilityIndex { get; set; }
        public DateTime ReadingDate { get; set; }
        public DateTime MDReadingDate { get; set; }
    }

    public class ManualMeterEntryGasViewModel    //MeterReadingDTO
    {
        public decimal? SCM { get; set; }
        public decimal mf { get; set; }
        public int KVAH { get; set; }
        public decimal RKVAH { get; set; }
        //public int MDKVA { get; set; }
        public decimal? ReliabilityIndex { get; set; }
        public DateTime? MDReadingDate { get; set; }
        public DateTime? ReadingDate { get; set; }
        public bool? isBillGenerate { get; set; }

    }
    public class MeterReadingDataDto
    {
        public int MDMId { get; set; }
        public string? MSN { get; set; }
        public DateTime RTC { get; set; }
        public int? MonthYear { get; set; }
        public decimal TotalVB { get; set; }
        public string? ConsumerNo { get; set; }
        public string? ReadingObservation { get; set; }
    }

    public class ManualMeterReadingGASViewModel 
    {
        public long Meterreadingid { get; set; }
        public string Meterid { get; set; } = string.Empty;
        public int? Meterreadingmonth { get; set; }
        public int? Meterreadingyear { get; set; }
        public decimal? Meterpastreading { get; set; }
        public decimal? Metercurrreading { get; set; }
        public decimal? Meterconsumeunits { get; set; }
        public DateTime? Meterpastreadingdate { get; set; }
        public DateTime? Metercurrentreadingddate { get; set; }
        public DateTime? Meterreadingprocessdate { get; set; }
        public decimal? Kwhvalueactualpwr { get; set; }
        public decimal? Kvahvalueapparentpwr { get; set; }
        public decimal? Powerfactorrefvalue { get; set; }
        public int Meterphasetype { get; set; }
        public decimal? Rkvah { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal? Mdkva { get; set; }
        public decimal? Reliabilityindex { get; set; }
        public decimal? Avgmeterreading { get; set; }
        public decimal? Mdkw { get; set; }
        public int? Pwrondur { get; set; }
        public int? Validationstatus { get; set; }
        public bool? IsAccept { get; set; }
        public bool? IsModification { get; set; }
        public bool? IsAssessment { get; set; }
        public DateTime ValidationDate { get; set; }
        public decimal? pf { get; set; }
        public decimal cf { get; set; }
        public decimal? mf { get; set; }
        public string? Servicetype { get; set; }
        public string? ValidationMessage { get; set; }
        public decimal? Minthresholdlimit { get; set; }
        public decimal? Maxthresholdlimit { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public string? ReadingObservation { get; set; }
        public int? MDMId { get; set; }
        public bool IsManualEntry { get; set; }
        public string? Remarks { get; set; }
    }
}
