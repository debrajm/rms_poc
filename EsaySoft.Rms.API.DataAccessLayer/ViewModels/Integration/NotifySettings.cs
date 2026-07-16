using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration
{
    public class NotifySettings
    {
        public string BaseUrl { get; set; } = default!;

        public string TokenEndpoint { get; set; } = "api/identity/token";
        public string RefreshTokenEndpoint { get; set; } = "api/identity/refresh-token";
        public string SendEmailEndpoint { get; set; } = "v1/email/send";

        public TokenCredential TokenCredential { get; set; } = new();

        public string AppId { get; set; } = default!;

        public string ApiKeyId { get; set; } = default!;

        public string ApiKeySecret { get; set; } = default!;

        public string Credential { get; set; } = default!;
    }

    public class TokenCredential
    {
        public string Username { get; set; } = default!;

        public string Password { get; set; } = default!;

        public string DeviceID { get; set; } = "Esya-Email";
    }

}
