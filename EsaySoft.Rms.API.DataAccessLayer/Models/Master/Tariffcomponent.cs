using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Tariffcomponent : BaseEntity
{
    public long TariffComponentId { get; set; }
    public string? TariffComponentSysCode { get; set; }
    public string? TariffComponentShortDesc { get; set; }
    public string? TariffComponentLongDesc { get; set; }
    public int ServiceId { get; set; }
    public long? SubLedgerId { get; set; }
    public bool IsTODApply { get; set; }
    public bool IsRequired { get; set; }
    public long? LedgerId { get; set; }
    public int? CategoryTypeId { get; set; }
    public int? TODSetupId { get; set; }
    public int? UOMId { get; set; }

    public virtual TODSetup? TODSetup { get; set; }
    public virtual ICollection<Tariffcategorytariffcomponent> Tariffcategorytariffcomponents { get; set; } = new List<Tariffcategorytariffcomponent>();
    public virtual ICollection<Tariffcomponentcategoryrateslab> Tariffcomponentcategoryrateslabs { get; set; } = new List<Tariffcomponentcategoryrateslab>();
    public virtual ICollection<Paymentprecedence> Paymentprecedences { get; set; } = new List<Paymentprecedence>();
    public virtual ICollection<PaymentPostingDetail>? PaymentPostingDetaiils { get; set; }
    public virtual ICollection<RebateTariffMapping> RebateTariffMappings { get; set; } = new List<RebateTariffMapping>();
    public virtual ICollection<TariffPlanComponentWiseMinPayAmount>? TariffPlanComponentWiseMinPayAmounts { get; set; }
    public virtual ICollection<BillingDetail>? BillingDetails { get; set; }
}
