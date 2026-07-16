using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class Street : BaseEntity
    {
        public int StreetId { get; set; }
        public string? StreetName { get; set; }
        public string? StreetCode { get; set; }
        public int? CityId { get; set; }
        public virtual City? City { get; set; }

        public virtual ICollection<Person>?  Persons { get; set; }
        public virtual ICollection<ConsumerMeterInstallationInfo>? ConsumerMeterInstallationInfos { get; set; }
    }
}
