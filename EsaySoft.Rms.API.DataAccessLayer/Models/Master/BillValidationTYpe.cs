using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class BillValidationType : BaseEntity
    {
        public int Id { get; set; }
        public string ShortCode { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string? LongDescription { get; set; }
        public ICollection<BillValidationTypeDetail> BillValidationTypeDetails { get; set; } = new List<BillValidationTypeDetail>();
        public ICollection<BillValidationSetup> BillValidationSetups { get; set; } = new List<BillValidationSetup>();

    }
}
