namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class DataCounterModel
    {
        public int DataCounterId { get; set; }
        public long MaxId { get; set; }
        public long Count { get; set; }
        public string? Table { get; set; }
        public string? Profile { get; set; }
        public long? Limit { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? Createdby { get; set; }
    }
}
