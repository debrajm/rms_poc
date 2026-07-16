using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Calendaryearmaster : BaseEntity
{
    public int Id { get; set; }

    public string Calendaryeardescription { get; set; } = null!;

    public string Startmonth { get; set; } = null!;

    public string Endmonth { get; set; } = null!;
  
}
