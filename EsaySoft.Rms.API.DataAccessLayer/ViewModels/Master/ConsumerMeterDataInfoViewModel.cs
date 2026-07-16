namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerMeterDataInfoViewModel
    {
        public long ConsumerId { get; set; }
        public string? ConsumerNo { get; set; }
        public string? ConsumerName { get; set; }
        public string? ConsumerAddress { get; set; }
        public string? ConsumerStatus { get; set; }
        public string? ConsumerCategory { get; set; }
        public int MeterId { get; set; }
        public long ConsumerWiseMeterId { get; set; }
        public string? MeterNo { get; set; }
        public string? MeterMake { get; set; }
        public string? MeterPhase { get; set; }
        public string? MeterCategory { get; set; }
        public long? MeterDigit { get; set; }
        public decimal? MeterMF { get; set; }
        public decimal LastReading { get; set; }
    }
}
