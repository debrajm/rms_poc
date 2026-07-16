using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Processtype : BaseEntity
{
    public int Id { get; set; }

    public string Processdescription { get; set; } = null!;

    public string? ApiName { get; set; }
    public string? ApiType { get; set; }
    public string? ApiParameters { get; set; }   
    public virtual ICollection<Processcreation> Processcreations { get; set; } = new List<Processcreation>();
}
