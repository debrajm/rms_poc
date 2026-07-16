using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS
{
    public class ApplicationDocumentViewModel : BaseModel
    {
        public long DocumentId { get; set; }
        public long ApplicationId { get; set; }
        public int? DocumentTypeId { get; set; }
        public string? DocumentName { get; set; }
        public long? DocumentSize { get; set; }
        public string? DocumentPath { get; set; }
        public DateTime? UploadedDate { get; set; }
        public bool? IsPrimaryDocument { get; set; }
                
    }
}
