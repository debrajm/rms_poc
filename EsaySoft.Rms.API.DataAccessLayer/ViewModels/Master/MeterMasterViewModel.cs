namespace EsaySoft.RMS.Api.ViewModel
{
    public class MeterMasterViewModel
    {
        public int Id { get; set; }

        public string? Meterid { get; set; }

        public Guid Meteraltid { get; set; }

        public string? Metersyscode { get; set; }

        public string? Metershortdesc { get; set; }

        public string? Meterlongdesc { get; set; }

        public DateTime? Meterinstallationdate { get; set; }

        public string? Meterserialno { get; set; }

        public string? Metermanufactureno { get; set; }

        public int? Metertype { get; set; }

        public string? Deviceno { get; set; }

        public bool Isactive { get; set; }
    }

    public class ConsumerMeterViewModel
    {
        public long ConsumerWiseMeterId { get; set; }
        public long ConsumerId { get; set; }
        public string? ConsumerName { get; set; }
        public string? ConsumerNo { get; set; }
        public int MeterId { get; set; }
        public string? MeterNo { get; set; }
        public string? MeterMake { get; set; }
        public int? Phase { get; set; }
        public DateTime MeterInstallDate { get; set; }
        public long? Displaydigit { get; set; }
        public string? Remarks { get; set; }
        public decimal? MF { get; set; }
        public decimal? LastReading { get; set; }
        public decimal? CurrentReading { get; set; }
        public long? MeterReadingId { get; set; }
        public bool? IsBillGenerated { get; set; }
        public int? MeterCategory { get; set; }
        public string? MeterCategoryDesc { get; set; }
        public int? MeterOwnerType { get; set; }
        public string? MeterOwnerTypeDesc { get; set; }
    }
}
