using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Tariffcategorytariffcomponent : BaseEntity
{
    public long Id { get; set; }
    public int Tariffcategoryid { get; set; }
    public long Tariffcomponentid { get; set; }
    public int Serviceid { get; set; }
    public bool? IsRebateApplicable { get; set; }

    public virtual Tariffcategory Tariffcategory { get; set; } = null!;
    public virtual Tariffcomponent Tariffcomponent { get; set; } = null!;
    public virtual ICollection<Tariffcomponentcategoryrateslab>? Tariffcomponentcategoryrateslabs { get; set; }
    public  virtual ICollection<Paymentprecedence>? Paymentprecedences { get; set; }
    public virtual ICollection<RebateTariffMapping>? RebateTariffMappings { get; set; }
    
}
