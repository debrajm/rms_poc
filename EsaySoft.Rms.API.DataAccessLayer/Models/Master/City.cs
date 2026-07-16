using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class City : BaseEntity
    {
        public int CityId { get; set; }
        public string? CityName { get; set; }
        public string? CityCode { get; set; }
        public int? StateId { get; set; }

        public virtual State? State { get; set; }
        public virtual ICollection<Street>? Streets { get; set; }
        public virtual ICollection<Bank>? Banks { get; set; }
        public virtual ICollection<Person>? Persons { get; set; }
        public virtual ICollection<ConsumerMeterInstallationInfo>? ConsumerMeterInstallationInfos { get; set; }
    }
}
