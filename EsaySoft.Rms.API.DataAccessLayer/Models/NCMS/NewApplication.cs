using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class NewApplication : BaseEntity
    {
        public Application? ApplicationModel { get; set; }
        public Applicant? ApplicantModel { get; set; }
        public virtual ICollection<ApplicantAddress>? ApplicationAddressesModel { get; set; }
        public virtual ICollection<ApplicationDocument>? ApplicationDocumentsModel { get; set; }
        public ApplicationStatus? ApplicationStatusModel { get; set; }
        public ApplicationConnection? ConnectionModel { get; set; }
    }
}
