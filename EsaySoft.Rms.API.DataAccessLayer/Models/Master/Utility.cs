using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Utility : BaseEntity
{
    public int Utilityid { get; set; }
    public string? Utilitysyscode { get; set; }
    public string? Utilityshortdesc { get; set; }
    public string? Utilitylongdesc { get; set; }
    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    public virtual ICollection<ConsumerNoSetup>? ConsumerNoSetups { get; set; }
}
