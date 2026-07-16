using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerConnectionHistory : BaseEntityModel
    {
        public long Id { get; set; }
        public long ConsumerId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public DateTime? AppliedToDate { get; set; }
        public int ConnectionStatusId { get; set; }
        public string? ServiceRequestNo { get; set; }
        public string? Remarks { get; set; }

        public virtual Consumer? Consumer { get; set; }
    }
}
