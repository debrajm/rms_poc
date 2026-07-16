using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerWiseMeter : BaseEntity
    {
        public long ConsumerWiseMeterId { get; set; }
        public long ConsumerId { get; set; }
        public int MeterId { get; set; }
        public string MeterNo { get; set; } = string.Empty;
        public string? ConnectionType { get; set; }
        public string? Dtno { get; set; }
        public string? Poleno { get; set; }
        public string? Mruno { get; set; }
        public decimal? Connectionload { get; set; }
        public decimal? Sanctionload { get; set; }
        public decimal? InitialmMeterunits { get; set; }
        public decimal? LastMeterReadingUnit { get; set; }
        public string? Phase { get; set; }
        public int? MF { get; set; }
        public int CTRatio { get; set; }
        public int PTRatio { get; set; }
        public bool NetMeter { get; set; }
        public DateTime MeterInstallDate { get; set; }
        public DateTime? MeterLastUsedDate { get; set; }
        public bool IsActiveMeter { get; set; }
        public string? Remarks { get; set; }
        public int MeterOwnerType { get; set; }
        public string? MeterSealNo { get; set; }
        public string? MeterTerminalNo { get; set; }
        public string? MeterBoxSealNo { get; set; }
        public int? MeterManufacturerYear { get; set; }
        public string? OrderNo { get; set; }
        public DateTime? OrderDate { get; set; }
        public bool IsReplacement { get; set; }
        public DateTime? MCODateTime { get; set; }
        public int? ReplacementReadonId { get; set; }
        public virtual Consumer? Consumer { get; set; }
        public virtual Meter? Meter { get; set; }

    }
}
