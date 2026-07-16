using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class IntegrationAPIDetail : BaseEntity
    {
        public int Id { get; set; }
        public string IntegrationCode { get; set; } = string.Empty;
        public string IntegrationDescription { get; set; } = string.Empty;
        public string APIUrl { get; set; } = string.Empty;
        public string APIType { get; set; } = string.Empty;
        public string APIVersion { get; set; } = string.Empty;
        public string? APIParameters { get; set; }
    }
}
