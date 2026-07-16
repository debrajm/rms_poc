using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Company : BaseEntity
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
    public string? DateFormat { get; set; }
    public int WeeklyOffDay { get; set; }
    public int? WeeklyOtherOffDay { get; set; }
    public virtual Currency? Currency { get; set; }
    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    public virtual ICollection<LoginUser> LoginUsers { get; set; } = new List<LoginUser>();
    public virtual ICollection<ConsumerNoSetup>? ConsumerNoSetups { get; set; }
    public virtual ICollection<CompanyBank>? CompanyBanks { get; set; }
    public virtual ICollection<ConfigKeyValue>? ConfigKeyValues { get; set; }
}