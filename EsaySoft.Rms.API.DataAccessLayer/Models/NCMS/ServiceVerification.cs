using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class ServiceVerification : BaseEntity
    {
        public long ServiceVerificationId { get; set; }
        public long ApplicationId { get; set; }
        public int StatusId { get; set; }
        public string? Remarks { get; set; }
        public string? ActionBy { get; set; }
        public DateTime ActionDate { get; set; }
    }
}
