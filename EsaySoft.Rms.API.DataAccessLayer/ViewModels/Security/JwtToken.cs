using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security
{
    public class JwtToken
    {
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime ExpireDateTime { get; set; }
        public DateTime RefreshTokenExpireTime { get; set; }
    }

    public class TokenOptions
    {
        public string? Issuer { get; set; }
        public string? Audience { get; set; }
        public string? Secret { get; set; }
        public int AccessTokenExpiration { get; set; }
        [JsonIgnore]
        public int RefreshTokenExpiration { get; set; }
    }
}