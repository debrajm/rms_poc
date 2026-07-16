using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerTransferInfo : BaseEntity
    {
        public long Id { get; set; }
        public long ConsumerId { get; set; }
        public int ConsumerTransferTypeId { get; set; }
        public string NewConsumerNo { get; set; } = string.Empty;
        public string? PremiseNo { get; set; }
        public string? BusinessPartnetNo { get; set; }
        public int UtilityCompanyId { get; set; }
        public string? UtilityCompanyName { get; set; }
        public DateTime TransferFromDate { get; set; }
        public DateTime? TransferEndDate { get; set; }
        public string? Remarks { get; set; }

        public virtual Consumer? Consumer { get; set; }
        public virtual UtilityCompany? UtilityCompany { get; set; }
    }
}