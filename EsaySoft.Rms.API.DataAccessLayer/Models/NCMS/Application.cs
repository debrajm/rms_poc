using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class Application : BaseEntity
    {
        public long ApplicationId { get; set; }
        public string ApplicationNumber { get; set; } = string.Empty;
        public long ApplicantId { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int? ApplicationStatusId { get; set; }
        public int? ConnectionTypeId { get; set; }
        public int? OfficeSelectionId { get; set; }
        public int? SupplyTypeId { get; set; }
        public int? PurposeSupplyId { get; set; }
        public int? LoadTypeId { get; set; }
        public string? Phase { get; set; }
        public bool? NetMeter { get; set; }
        public long? TariffCategoryId { get; set; }
        public string? ExistingConnectionId { get; set; }
        public virtual Applicant? Applicant { get; set; }
        public virtual ICollection<ApplicationDocument>? ApplicationDocuments { get; set; }
        public virtual ICollection<ApplicationStatus>? ApplicationStatus { get; set; }

        //public virtual Payment Payment { get; set; }

    }
}
