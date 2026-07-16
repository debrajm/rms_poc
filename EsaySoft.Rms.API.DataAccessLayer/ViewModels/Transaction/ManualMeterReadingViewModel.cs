namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class ManualMeterReadingViewModel
    {
        public int MeterReadingId { get; set; }

        public string? MeterId { get; set; }

        public int? FinyeardetailId { get; set; }

        public int? Finyearid { get; set; }

        public decimal? MeterPastReading { get; set; }

        public decimal? MeterCurrReading { get; set; }

        public decimal? MeterConsumeUnits { get; set; }

        public DateTime? MeterPastReadingDate { get; set; }

        public DateTime? MeterCurrentReadingdDate { get; set; }

        public DateTime? MeterReadingProcessDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public int? UpdatedBy { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public decimal? KwhValueActualpwr { get; set; }

        public decimal? KvahValueApparentpwr { get; set; }

        public decimal? PowerFactorRefValue { get; set; }

        public int MeterPhaseType { get; set; }

        public DateTime? MeterInitReadingDate { get; set; }

        public decimal? Rkvah { get; set; }
        public string? Status { get; set; }
        public decimal? Mdkva { get; set; }
        public decimal? Reliabilityindex { get; set; }
        public decimal? Avgmeterreading { get; set; }
        public decimal? Mdkw { get; set; }
        public DateTime? Mdkwts { get; set; }
        public DateTime? Mdkvats { get; set; }
        public int? Pwrondur { get; set; }
        public int? Validationstatus { get; set; }
        public bool IsAccept { get; set; }
        public bool IsModification { get; set; }
        public bool IsAssessment { get; set; }
        public decimal? Kwhimp1 { get; set; }
        public decimal? Kwhimp2 { get; set; }
        public decimal? Kwhimp3 { get; set; }
        public decimal? Kwhimp4 { get; set; }
        public decimal? Kwhimp5 { get; set; }
        public decimal? Kwhimp6 { get; set; }
        public decimal? Kwhimp7 { get; set; }
        public decimal? Kwhimp8 { get; set; }
        public decimal? Prvkvahimp { get; set; }
        public decimal? Kvahimp { get; set; }
        public decimal? Kvahimp1 { get; set; }
        public decimal? Kvahimp2 { get; set; }
        public decimal? Kvahimp3 { get; set; }
        public decimal? Kvahimp4 { get; set; }
        public decimal? Kvahimp5 { get; set; }
        public decimal? Kvahimp6 { get; set; }
        public decimal? Kvahimp7 { get; set; }
        public decimal? Kvahimp8 { get; set; }
        public decimal? pf { get; set; }
        public decimal cf { get; set; }
        public string? Servicetype { get; set; }
        public string? ValidationMessage { get; set; }
        public decimal? Minthresholdlimit { get; set; }
        public decimal? Maxthresholdlimit { get; set; }
        public string? Remarks { get; set; }
        public decimal? mf { get; set; }
    }
}
