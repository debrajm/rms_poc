using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class CompanyViewModel 
{
    public int CompanyId { get; set; }
    public string? CompanySysCode { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyAddress1 { get; set; }
    public string? CompanyAddress2 { get; set; }
    public string? CompanyCity { get; set; }
    public string? CompanyDistrict { get; set; }
    public string? CompanyState { get; set; }
    public string? CompanyCountry { get; set; }
    public string? CompanyPincode { get; set; }
    public string? CompanyEmail { get; set; }
    public string? CompanyPhoneNo { get; set; }
    public string? CompanyTollNo { get; set; }
    public string? CompanyWebsite { get; set; }
    public string? CompanyLinkedin { get; set; }
    public string? CompanyTwitter { get; set; }
    public string? CompanyHSN { get; set; }
    public string? CompanyGSTN { get; set; }
    public string? CompanyPAN { get; set; }
    public string? CompanyVAT { get; set; }
    public string? CompanyContactPerson { get; set; }
    public string? CompanyLogo { get; set; }
    public string? LanguageCode { get; set; }
    public bool? IsAvgBill { get; set; }
    public decimal? MinPaymentAmount { get; set; }
    public int? CurrencyId { get; set; }
    public string? CurrencyName { get; set; }
    public string? DateFormat { get; set; }
    public int? CompanyBankId { get; set; }
    public string? BankName { get; set; } = string.Empty;
    public int? AccountType { get; set; }
    public string? AccountTypeName { get; set; }
    public string? AccountNo { get; set; } = string.Empty;
    public string? IFSCCode { get; set; } = string.Empty;
    public string? BranchAddress { get; set; }
    [JsonIgnore]
    public CurrencyViewModel? Currency { get; set; }
    public int? WeeklyOffDay { get; set; }
    public string? WeeklyOffDayName { get; set; }
    public int? WeeklyOtherOffDay { get; set; }
    public string? WeeklyOtherOffDayName { get; set; }
    public int? ServiceId { get; set; }
    public int? UtilityId { get; set; }
    public string? UtilityName { get; set; }
}
