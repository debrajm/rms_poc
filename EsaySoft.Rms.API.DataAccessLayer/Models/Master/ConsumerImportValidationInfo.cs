using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerImportValidationInfo : BaseEntity
    {
        public string ConsumerImportValidationInfoId { get; set; } = string.Empty;
        public long ConsumerImportDumpId { get; set; } 
        public int ValidationType { get; set; }
        public string PropertyName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public virtual ConsumerImportDump? ConsumerImportDump { get; set; }
    }

}
