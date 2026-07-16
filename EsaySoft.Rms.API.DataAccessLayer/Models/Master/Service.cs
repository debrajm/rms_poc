using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Service : BaseEntity
{
    public int Serviceid { get; set; }

    public Guid Servicealtid { get; set; }

    public string? Servicesyscode { get; set; }

    public string? Serviceshortdesc { get; set; }

    public string? Servicelongdesc { get; set; }

    public int? Companyid { get; set; }

    public int? Utilityid { get; set; }

    public DateTime? Serviceinstallationdate { get; set; }

    public string? Servicecontactperson { get; set; }

    public string? Servicecontactpersonphoneno { get; set; }

    public string? Servicecontactpersonemail { get; set; }
    public virtual Company? Company { get; set; }
    public virtual Utility? Utility { get; set; }

    public virtual ICollection<Adminhierarchy> Adminhierarchies { get; set; } = new List<Adminhierarchy>();
    public virtual ICollection<Hierarchynomenclature> Hierarchynomenclatures { get; set; } = new List<Hierarchynomenclature>();
    public virtual ICollection<Holidaycalendar> Holidaycalendars { get; set; } = new List<Holidaycalendar>();
    public virtual ICollection<Processingcycle> Processingcycles { get; set; } = new List<Processingcycle>();
    public virtual ICollection<Supplytype> Supplytypes { get; set; } = new List<Supplytype>();
    public virtual ICollection<BillingClass> BillingClasses { get; set; } = new List<BillingClass>();
    public virtual ICollection<NetworkHierarchynomenclature> NetworkHierarchynomenclatures { get; set; } = new List<NetworkHierarchynomenclature>();
    public virtual ICollection<NetworkAdminhierarchy> NetworkAdminhierarchies { get; set; } = new List<NetworkAdminhierarchy>();
    public virtual ICollection<ConsumerNoSetup>? ConsumerNoSetups { get; set; }
}
