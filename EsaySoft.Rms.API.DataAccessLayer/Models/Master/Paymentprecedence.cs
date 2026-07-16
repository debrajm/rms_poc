using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Paymentprecedence : BaseEntity
{
    public int Paymentprecedenceid { get; set; }
    public int Tariffcategoryid { get; set; }
    public long Tariffcomponentid { get; set; }
    public int Precedenceno { get; set; }
    public long TariffCategoryTariffComponentId { get; set; }

    public virtual Tariffcategory? Tariffcategory { get; set; }
    public virtual Tariffcomponent? Tariffcomponent { get; set; }
    public virtual Tariffcategorytariffcomponent? TariffCategoryTariffComponent { get; set; }
}
