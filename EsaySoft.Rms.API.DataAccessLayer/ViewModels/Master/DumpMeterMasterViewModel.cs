namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class DumpMeterMasterViewModel
    {
        public string Meterserialno { get; set; } = string.Empty;
        public string Metermanufacturename { get; set; } = string.Empty;
        public string? Phase { get; set; }
        public string? Metertype { get; set; }
        public decimal? Accuracyclass { get; set; }
        public long? Displaydigit { get; set; }
        public string? Currentrating { get; set; }
        public string? Protocol { get; set; }
        public int? Ib { get; set; }
        public int? Ibunit { get; set; }
        public int? Imax { get; set; }
        public int? Imaxunit { get; set; }
        public decimal? Volume { get; set; }
        public int? Volumeunit { get; set; }
        public decimal? Qmin { get; set; }
        public int? Qminunit { get; set; }
        public decimal? Qt { get; set; }
        public int? Qtunit { get; set; }
        public decimal? Qmax { get; set; }
        public int? Qmaxunit { get; set; }
        public decimal? Pmax { get; set; }
        public int? Pmaxunit { get; set; }
        public string? Communicationtype { get; set; }
        public string? Status { get; set; }
        public string? Utilitytype { get; set; }
        public decimal? MF { get; set; }
        public decimal? InitialReading { get; set; }
    }
}
