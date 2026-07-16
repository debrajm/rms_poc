using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class Applicant : BaseEntity
    {
        public long ApplicantId { get; set; }
        public string Salutation { get; set; } = string.Empty;
        public string ApplicantName { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public long MobileNo { get; set; }
        public long? AlternateMobileNo { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? UniqueIDType { get; set; }
        public string? UniqueIDNumber { get; set; }
        public long? NearestConsumerId { get; set; }

        public virtual Application? Application { get; set; }
        public virtual ICollection<ApplicantAddress>? ApplicantAddresses { get; set; }


    }
}
