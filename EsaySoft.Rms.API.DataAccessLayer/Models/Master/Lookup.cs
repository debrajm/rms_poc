using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Lookup : BaseEntity
{
    public int Id { get; set; }

    public string? Syscode { get; set; }

    public string? Shortdescription { get; set; }

    public string? Longdescription { get; set; }

    public string? Lookupcategory { get; set; }

    public int? Lookupvalue { get; set; }

    public int? Sortorder { get; set; }

    public int? Parentid { get; set; }

    public bool Isdelete { get; set; }

    public string? UtilityType { get; set; }
    public string? SpecialCode { get; set; }
}
