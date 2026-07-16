using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Processingcycle : BaseEntity
{
    public int Id { get; set; }

    public Guid Processingcyclealtid { get; set; }

    public int? Processingcycleid { get; set; }

    public string? Processingcyclesyscode { get; set; }

    public string? Processingcycleshortdesc { get; set; }

    public string? Processingcyclelongdesc { get; set; }

    public int? Processingcycledate { get; set; }

    public int? Processingcycledatecutoff { get; set; }

    public int? Readingdateoffset { get; set; }

    public int? Readingcutoffdateoffset { get; set; }

    public int? Serviceid { get; set; }

    public virtual Service? Service { get; set; }
}
