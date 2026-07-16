using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Meterdataparser : BaseEntity
{
    public long Parserid { get; set; }
    public Guid Parseraltid { get; set; }
    public bool? Ispicked { get; set; }
    public bool? Isparsed { get; set; }
    public string? Jsondatastring { get; set; } = string.Empty;
    public int? Meterphasetype { get; set; }
    public string? Faileddatastring { get; set; } = string.Empty;
    public string? Parsestatus { get; set; } = string.Empty;
    public string? UtilityType { get; set; } = string.Empty;
    public string? FileName { get; set; } = string.Empty;
    public string? FilePath { get; set; } = string.Empty;
    public string? OriginalFileName { get; set; } = string.Empty;
    public int? FileSize { get; set; }
    public DateTime? UploadedAt { get; set; } = DateTime.UtcNow;
    public long? TotalInserted { get; set; }
    public long? TotalRecord { get; set; }
    public string? Messages { get; set; } = string.Empty;
}
