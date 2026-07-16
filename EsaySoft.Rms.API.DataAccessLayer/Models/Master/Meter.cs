using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Meter : BaseEntity
{
    public int Id { get; set; }
    public string Meterid { get; set; } = string.Empty;
    public Guid Meteraltid { get; set; }
    public string? Metersyscode { get; set; }
    public string? Metershortdesc { get; set; }
    public string? Meterlongdesc { get; set; }
    public string Meterserialno { get; set; } = string.Empty;
    public string? Metermanufactureno { get; set; }
    public int? Metertype { get; set; }
    public string? Deviceno { get; set; }
    public int? Serviceid { get; set; }
    public string? Metermanufacturename { get; set; }
    public int? Phase { get; set; }
    public decimal? Accuracyclass { get; set; }
    public long? Displaydigit { get; set; }
    public string? Currentrating { get; set; }
    public int? Protocol { get; set; }
    public int? Ibval { get; set; }
    public int? Ibvalunit { get; set; }
    public int? Imaxval { get; set; }
    public int? Imaxvalunit { get; set; }
    public decimal? Volumeval { get; set; }
    public int? Volumevalunit { get; set; }
    public decimal? Qminval { get; set; }
    public int? Qminvalunit { get; set; }
    public decimal? Qtval { get; set; }
    public int? Qtvalunit { get; set; }
    public decimal? Qmaxval { get; set; }
    public int? Qmaxvalunit { get; set; }
    public decimal? Pmaxval { get; set; }
    public int? Pmaxvalunit { get; set; }
    public int? Communicationtype { get; set; }
    public int? Status { get; set; }
    public decimal? MF { get; set; }
    public decimal? InitialMeterUnit { get; set; }
    public int MeterCategory { get; set; }
    public string? TenderNo { get; set; }
    public virtual ICollection<ConsumerWiseMeter>? ConsumerWiseMeters { get; set; }
    public virtual ICollection<ConsumerMeterInstallationInfo>? ConsumerMeterInstallationInfos { get; set; }
}
