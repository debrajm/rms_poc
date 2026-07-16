using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security
{
    public class AuthenticateUserViewModel
    {
        [JsonIgnore]
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? CompanyId { get; set; }
        public long MobilePhone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? CompanyName { get; set; }

        public int ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public int? UtilityId { get; set; }

        public string? UtilityName { get; set; }
        public string DisplayName => $"{FirstName} {LastName}";
        public string? LanguageCode { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencySymbol { get; set; }
        public string? CurrencyName { get; set; }
        public string? CurrencySubUnit { get; set; }
        public bool IsForcePasswordChange { get; set; }
        public JwtToken? Token { get; set; }
        public int StatusCode { get; set; }
        public string? DateFormat { get; set; }
    }
}
