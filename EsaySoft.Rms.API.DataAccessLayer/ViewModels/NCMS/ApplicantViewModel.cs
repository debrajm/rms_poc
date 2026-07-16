using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS
{
    public class ApplicantViewModel : BaseModel
    {
        public long ApplicantId { get; set; }
        public string? Salutation { get; set; }
        public string? ApplicantName { get; set; }
        public string? Gender { get; set; }
        public long MobileNo { get; set; }
        public long? AlternateMobileNo { get; set; }
        public string? Email { get; set; }
        public string? UniqueIDType { get; set; }
        public string? UniqueIDNumber { get; set; }
        public long? NearestConsumerId { get; set; }
        public ICollection<ApplicantAddressViewModel>? ApplicantAddresses { get; set; }
    }
}
