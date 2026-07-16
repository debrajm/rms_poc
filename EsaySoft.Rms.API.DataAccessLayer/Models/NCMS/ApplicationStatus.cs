using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class ApplicationStatus : BaseEntity
    {
        public int ApplicationStatusId { get; set; }
        public long ApplicationId { get; set; }
        public int StatusId { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public virtual Application? Application { get; set; }
    }
}
