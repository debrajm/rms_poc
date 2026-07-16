using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class BillValidationSetupDetail : BaseEntity
    {
        public int Id { get; set; }
        public int BillValidationSetupId { get; set; }
        public int BillValidationTypeDetailId { get; set; }

        public string Value { get; set; } = string.Empty;

        public virtual BillValidationSetup? BillValidationSetup { get; set; }
        public virtual BillValidationTypeDetail? BillValidationTypeDetail { get; set; }
    }
}
