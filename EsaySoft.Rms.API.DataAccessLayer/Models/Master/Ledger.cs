using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Ledger : BaseEntity
{
    public long Ledgerid { get; set; }
    public Guid Ledgeraltid { get; set; }
    public string? Ledgersyscode { get; set; }
    public string? Ledgershortdesc { get; set; }
    public string? Ledgerlongdesc { get;set; }
    public long? Ledgerparentid { get; set; }
    public bool Isgeneralledger { get; set;}
    public int? Serviceid { get; set; }
}

