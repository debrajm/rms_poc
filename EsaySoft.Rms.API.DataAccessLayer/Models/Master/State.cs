using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class State : BaseEntity
    {
        public int StateId {  get; set; }
        public string? StateName { get; set; }
        public string? StateCode {  get; set; }
        public int? CountyId {  get; set; }
        
        public virtual Country? Country { get; set; }
        public virtual ICollection<City>? Cities { get; set; }
        public virtual ICollection<Bank>? Banks { get; set; }
        public virtual ICollection<Person>? Persons { get; set; }
        public virtual ICollection<ConsumerMeterInstallationInfo>? ConsumerMeterInstallationInfos { get; set; }
    }
}
