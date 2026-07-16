using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Pfrule : BaseEntity
{
    public int Pfruleid { get; set; }

    public Guid Pfrulealtid { get; set; }

    public string? Pfrulesyscode { get; set; }

    public string? Pfruleshortdesc { get; set; }

    public string? Pfrulelongdesc { get; set; }

    public int? Tariffcategoryid { get; set; }

    public decimal? Pfruleminval { get; set; }

    public decimal? Pfrulemaxval { get; set; }

    public decimal? Pfruleflatprice { get; set; }

    public virtual Tariffcategory? Tariffcategory { get; set; }
}
