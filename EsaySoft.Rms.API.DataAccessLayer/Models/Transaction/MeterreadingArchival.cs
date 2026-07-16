using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

public class MeterreadingArchival : BaseEntity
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

    public DateTime? Mdkwts { get; set; }

    public DateTime? Mdkvats { get; set; }

    public int? Pwrondur { get; set; }
    public int? Validationstatus { get; set; }

    public bool? IsAccept { get; set; }
    public bool? IsModification { get; set; }
    public bool? IsAssessment { get; set; }
    public DateTime ValidationDate { get; set; }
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
    public bool IsCancelled { get; set; }
    public int CancelledBy { get; set; }
    public string? CancelReason { get; set; }
    public int? Finyearid { get; set; }
    public int? Finyeardetailid { get; set; }
    public int CancelReasonId { get; set; }
}
