using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class PaymentCollectionImportValidationInfo : BaseEntity
    {
        public string PaymentCollectionImportValidationInfoId { get; set; } = string.Empty;
        public long PaymentCollectionImportDumpId { get; set; }
        public int? ValidationType { get; set; }
        public string? PropertyName { get; set; }
        public string? Message { get; set; }
        public virtual PaymentCollectionImportDump? PaymentCollectionImportDump { get; set; }
    }
}
