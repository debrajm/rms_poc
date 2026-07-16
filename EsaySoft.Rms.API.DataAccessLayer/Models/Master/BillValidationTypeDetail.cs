using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class BillValidationTypeDetail : BaseEntity
    {
        public int Id { get; set; }
        public int BillValidationTypeId { get; set; }
        public string ShortCode { get; set; } = string.Empty;
        public string CaptionDescription { get; set; } = string.Empty;
        public int  SequenceNo { get; set; }
        public int ControlType { get; set; }
        public int DataType { get; set; }
        public bool IsRequired { get; set; }
        public string? DataSource { get; set; }
        public virtual BillValidationType? BillValidationType { get; set; }
        public virtual ICollection<BillValidationSetupDetail> BillValidationSetupDetails { get; set; } = new List<BillValidationSetupDetail>();
    }
}
