using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerChangeHistory : BaseEntityModel
    {
        public long Id { get; set; }
        public long ConsumerId { get; set; }
        public string? RequestNo { get; set; }
        public DateTime? RequestDate { get; set; }
        public string PropertyName { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? ChangeValue { get; set; }
        public DateTime ChangedOn { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
        public string? Remarks { get; set; }

        public virtual Consumer? Consumer { get; set; }
    }
}
