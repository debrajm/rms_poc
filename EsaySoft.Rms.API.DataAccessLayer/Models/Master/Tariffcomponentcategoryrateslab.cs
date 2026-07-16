using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Tariffcomponentcategoryrateslab : BaseEntity
{
    public int Tariffcomponentcategoryrateslabid { get; set; }
    public int Tariffcategoryid { get; set; }
    public long Tariffcomponentid { get; set; }
    public int? Rateslabid { get; set; }
    public long TariffCategoryTariffComponentId { get; set; }

    public virtual Rateslab? Rateslab { get; set; }
    public virtual Tariffcategory? Tariffcategory { get; set; }
    public virtual Tariffcomponent? Tariffcomponent { get; set; }
    public virtual Tariffcategorytariffcomponent? TariffCategoryTariffComponent { get; set; }
    public virtual ICollection<Rateslabdetail>? Rateslabdetails { get; set; }
}
