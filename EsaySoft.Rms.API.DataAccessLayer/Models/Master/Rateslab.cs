using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Rateslab : BaseEntity
{
    public int Rateslabid { get; set; }

    public Guid? Rateslabaltid { get; set; }

    public string? Rateslabsyscode { get; set; }

    public string? Rateslabshortdesc { get; set; }

    public string? Rateslablongdesc { get; set; }

    public string? Rateslabtype { get; set; }

    public DateTime? Startdate { get; set; }

    public DateTime? Enddate { get; set; }

    public int Serviceid { get; set; }
    public bool Istodapply { get; set; }
    public int? Uomid { get; set; }
    public string Uomdesc { get; set; } = string.Empty;
    public int? Rateslabtypeperiodid { get; set; }
    public virtual ICollection<Rateslabdetail> Rateslabdetails { get; set; } = new List<Rateslabdetail>();

    public virtual ICollection<Tariffcomponentcategoryrateslab> Tariffcomponentcategoryrateslabs { get; set; } = new List<Tariffcomponentcategoryrateslab>();
}
