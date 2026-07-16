using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Job
{
    public class MeterReadingFailed: BaseEntityModel
    {
        public long Id { get; set; }
        public string MSN { get; set; } = string.Empty;
        public string PayloadJson { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public string JobName { get; set; } = string.Empty;
        public int? BatchNumber { get; set; }
        public bool IsProcessed { get; set; } = false;
        public int RetryCount { get; set; } = 0;
    }
}
