using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Rateslabdetail : BaseEntity
{
    public int Id { get; set; }
    public int? RateSlabId { get; set; }
    public int TariffComponentCategoryRateSlabId { get; set; }
    public decimal MinUnit { get; set; }
    public decimal MaxUnit { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal? UnitPercentage { get; set; }
    public int? UOMTypeId { get; set; }
    public long ComponentId { get; set; }
    public long? PercentComponentid { get; set; }
    public bool ValidationApplied { get; set; }
    public string? ValidationRule { get; set; }
    public decimal? ValidationValue { get; set; }
    public int? CalculationBasis { get; set; }
    public virtual Rateslab? Rateslab { get; set; }
    public virtual Tariffcomponentcategoryrateslab? TariffComponentCategoryRateSlab { get; set; }
    public virtual ICollection<BillingSlabDetail> BillSlabDetails { get; set; } = new List<BillingSlabDetail>();
}
