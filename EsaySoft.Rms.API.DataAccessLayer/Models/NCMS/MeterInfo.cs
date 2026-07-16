using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class MeterInfo : BaseEntity
    {
        public long MeterId { get; set; }
        public long ConnectionId { get; set; }
        public string MeterNumbner { get; set; } = string.Empty;
        public string MeterType { get; set; } = string.Empty;
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Phase { get; set; } = string.Empty;
        public decimal? VoltageRating { get; set; }
        public decimal? CurrentRating { get; set; }
        public DateTime MeterInstallationDate { get; set; }

    }
}
