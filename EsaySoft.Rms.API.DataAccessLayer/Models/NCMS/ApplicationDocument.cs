using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class ApplicationDocument : BaseEntity
    {
        public long DocumentId { get; set; }
        public long ApplicationId { get; set; }
        public int? DocumentTypeId { get; set; }
        public string? DocumentName { get; set; }
        public long? DocumentSize { get; set; }
        public string? DocumentPath { get; set; }
        public DateTime? UploadedDate { get; set; }
        public bool? IsPrimaryDocument { get; set; }

        public virtual Application? Application { get; set; }
    }
}
