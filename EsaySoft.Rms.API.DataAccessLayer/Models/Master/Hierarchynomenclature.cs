using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Hierarchynomenclature : BaseEntity
{
    public int Hierarchynomenclatureid { get; set; }
    public Guid Hierarchynomenclaturealtid { get; set; }
    public string? Hierarchynomenclaturesyscode { get; set; }
    public string? Hierarchynomenclatureshortdesc { get; set; }
    public string? Hierarchynomenclaturelongdesc { get; set; }
    public int? Hierarchynomenclatureparentid { get; set; }
    public int? Serviceid { get; set; }
    public string? Hierarchynomenclaturetype { get; set; }
    public virtual Service? Service { get; set; }

    public int? Hierarchynomenclaturelookupid { get; set; }

    public virtual ICollection<Adminhierarchy> Adminhierarchies { get; set; } = new List<Adminhierarchy>();
    public virtual ICollection<ConsumerNoSetupDetail>? ConsumerNoSetupDetails { get; set; }

}
