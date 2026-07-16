namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerWiseMeterViewModel
    {
        public long ConsumerWiseMeterId { get; set; }
        public long ConsumerId { get; set; }
        public string? ConsumerName { get; set; }
        public string? ConsumerNo { get; set; }
        public int MeterId { get; set; }
        public string MeterNo { get; set; } = string.Empty;
        public string? MeterMake { get; set; }
        public string? ConnectionType { get; set; }
        public string? Dtno { get; set; }
        public string? Poleno { get; set; }
        public string? Mruno { get; set; }
        public decimal? Connectionload { get; set; }
        public decimal? Sanctionload { get; set; }
        public decimal? InitialMeterUnit { get; set; }
        public decimal? LastMeterReadingUnit { get; set; }
        public string? Phase { get; set; }
        public decimal? MF { get; set; }
        public int CTRatio { get; set; }
        public int PTRatio { get; set; }
        public bool NetMeter { get; set; }
        public DateTime MeterInstallDate { get; set; }
        public DateTime? MeterLastUsedDate { get; set; }
        public bool IsActiveMeter { get; set; }
        public long? Displaydigit { get; set; }
        public string? CommunicationType { get; set; }
        public int? CommunicationTypeId { get; set; }
        public  string? Remarks { get; set; }
        public string? CommunicationTypeSysCode { get; set; }
        public int? MeterCategoryId { get; set; }
        public string? MeterCategoryDesc { get; set; }
        public int? MeterOwnerType { get; set; }
        public string? MeterOwnerTypeDesc { get; set; }
    }
}
