using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Supplytype : BaseEntity
{
    public int Supplytypeid { get; set; }
    public Guid Supplytypealtid { get; set; }
    public string? Supplytypesyscode { get; set; }
    public string? Supplytypeshortdesc { get; set; }
    public string? Supplytypelongdesc { get; set; }
    public int? Serviceid { get; set; }
    public virtual Service? Service { get; set; }

    public virtual ICollection<Consumertariffcategorysupplytype> Consumertariffcategorysupplytypes { get; set; } = new List<Consumertariffcategorysupplytype>();
    public virtual ICollection<ConsumerSupplyInfo>? ConsumerSupplyInfos { get; set; }
    public virtual ICollection<SecurityDeposit>? SecurityDeposits { get; set; }

}
