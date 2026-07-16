using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class DemandNote : BaseEntity
    {
        public long DemandNoteId { get; set; }
        public long ApplicationId { get; set; }
        public string UniqueNoteNumber { get; set; } = string.Empty;
        public long ApplicantId { get; set; }
        public int DivisionId { get; set; }
        public int SubdivisionId { get; set; }
        public double ProcessingFee { get; set; }
        public double SecurityFee { get; set; }
        public double Amount { get; set; }
        public DateTime GeneratedOn { get; set; }
        public bool IsPaid { get; set; }

    }
}
