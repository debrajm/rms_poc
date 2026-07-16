using EsaySoft.Rms.API.DataAccessLayer.Models.Base;


namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class ApplicantAddress : BaseEntity
    {
        public long AddressId { get; set; }
        public long ApplicantId { get; set; }
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public int? CityId { get; set; }
        public string? District { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
        public int PinCode { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool? SameAsPrimary { get; set; }
        public int? AddressTypeId { get; set; }
        public virtual Applicant? Applicant { get; set; }

    }
}
