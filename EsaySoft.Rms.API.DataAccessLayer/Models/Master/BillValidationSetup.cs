using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class BillValidationSetup : BaseEntity
    {
        public int Id { get; set; }
        public int BillValidationTypeId { get; set; }
        public string? Description { get; set; }
        public int TariffCategoryId { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }

        public virtual Tariffcategory? Tariffcategory { get; set; }
        public virtual BillValidationType? BillValidationType { get; set; }

        public ICollection<BillValidationSetupDetail> BillValidationSetupDetails { get; set; } = new List<BillValidationSetupDetail>();
    }
}
