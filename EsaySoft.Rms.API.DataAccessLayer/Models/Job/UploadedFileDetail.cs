using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Job
{
    public class UploadedFileDetail : BaseEntity
    {
        public int Id { get; set; }
        public string? FileName { get; set; } = string.Empty;
        public string? FilePath { get; set; } = string.Empty;
        public string? OriginalFileName { get; set; } = string.Empty;
        public int? FileSize { get; set; }
        public string? FileUtilityType { get; set; } = string.Empty;
        public DateTime? UploadedAt { get; set; } = DateTime.UtcNow;
        public long? TotalInserted { get; set; }
        public long? TotalRecord { get; set; }
        public bool Success { get; set; }
        public string? Messages { get; set; } = string.Empty;
    }
}
