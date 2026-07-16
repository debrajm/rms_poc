using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class FieldInspection : BaseEntity
    {
        public long FieldInspecionId { get; set; }
        public long ApplicationId { get; set; }
        public int StatusId { get; set; }
        public string? Remarks { get; set; }
        public long? DocumentId1 { get; set; }
        public long? DocumentId2 { get; set; }
        public long? DocumentId3 { get; set; }
        public long? DocumentId4 { get; set; }
        public long? DocumentId5 { get; set; }

        public string? ActionBy { get; set; }
        public DateTime ActionDate { get; set; }
    }
}
