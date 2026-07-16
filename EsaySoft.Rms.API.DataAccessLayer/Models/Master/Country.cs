using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class Country : BaseEntity
    {
        public int CountryId { get; set; }
        public string? CountryName { get; set; }
        public string? IsoCode { get; set; }
        public string? CountryCode { get; set; }
        public string? PhoneCode { get; set; }
        public int PhoneNoLength { get; set; }

        public virtual ICollection<State>? States { get; set; }
        public virtual ICollection<Person>? Persons { get; set; }
        public virtual ICollection<ConsumerMeterInstallationInfo>? ConsumerMeterInstallationInfos { get; set; }
    }
}
