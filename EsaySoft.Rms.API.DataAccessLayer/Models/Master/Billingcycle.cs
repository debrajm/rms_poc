using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Billingcycle : BaseEntity
{
    public long Billingcycleid { get; set; }

    public Guid Billingcyclealtid { get; set; }

    public string? Billingcyclesyscode { get; set; }

    public string? Billingcycleshortdesc { get; set; }

    public string? Billingcyclelongdesc { get; set; }

    public int? Billingcycleinterval { get; set; }

    public DateTime? Billingcycletimes { get; set; }
}
