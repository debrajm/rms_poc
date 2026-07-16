using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class DataCounter: BaseEntity
    {
        public int DataCounterId { get; set; }
        public long MaxId { get; set; }
        public long Count { get; set; }
        public string? Table { get; set; }
        public string? Profile { get; set; }
        public long? Limit { get; set; }
    }
}
