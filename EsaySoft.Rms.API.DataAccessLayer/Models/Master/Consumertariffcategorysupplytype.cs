using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Consumertariffcategorysupplytype : BaseEntity
{
    public int Consumertariffcategorysupplytypeid { get; set; }

    public long? Consumerid { get; set; }

    public int? Supplytypeid { get; set; }

    public int? Tariffcategoryid { get; set; }
    public int? Billingclassid { get; set; }
    public virtual Supplytype? Supplytype { get; set; }
    public virtual BillingClass? BillingClass { get; set; }
    public virtual Tariffcategory? Tariffcategory { get; set; }
    public virtual Consumer? Consumer { get; set; }
}
