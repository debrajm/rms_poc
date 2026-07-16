using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Tariffcategory : BaseEntity
{
    public int TariffCategoryId { get; set; }
    public string? TariffCategoryShortDesc { get; set; }
    public string? TariffCategoryLongDesc { get; set; }
    public int? SupplyTypeId { get; set; }
    public bool? IsSlab { get; set; }
    public string? TariffCategorySysCode { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int ServiceId { get; set; }
    public decimal? PowerFactor { get; set; }
    public bool? IsPFRuleApplied { get; set; }
    public string? LoadType { get; set; }
    public int? LoadFactorPercentage { get; set; }
    public int? PrepaidPostpaidType { get; set; }
    public long? LedgerId { get; set; }
    public int Noofdays { get; set; }
    public int? CategoryId { get; set; }

    public int DueDateBasis { get; set; }
    public int DueDay { get; set; }

    public virtual ICollection<Consumertariffcategorysupplytype> Consumertariffcategorysupplytypes { get; set; } = new List<Consumertariffcategorysupplytype>();
    public virtual ICollection<Tariffcategorytariffcomponent> Tariffcategorytariffcomponents { get; set; } = new List<Tariffcategorytariffcomponent>();
    public virtual ICollection<Tariffcomponentcategoryrateslab> Tariffcomponentcategoryrateslabs { get; set; } = new List<Tariffcomponentcategoryrateslab>();
    public virtual ICollection<Pfrule> Pfrules { get; set; } = new List<Pfrule>();
    public virtual ICollection<Paymentprecedence> Paymentprecedences { get; set; } = new List<Paymentprecedence>();
    public virtual ICollection<BillValidationSetup> BillValidationSetups { get; set; } = new List<BillValidationSetup>();
    public virtual ICollection<PaymentPostingDetail>? PaymentPostingDetaiils { get; set; }
    public virtual ICollection<RebateTariffMapping>? RebateTariffMappings { get; set; }
    public virtual ICollection<RebateTariffPlanMapping>? RebateTariffPlanMappings { get; set; }
    public virtual ICollection<TariffPlanComponentWiseMinPayAmount>? TariffPlanComponentWiseMinPayAmounts { get; set; }
    public virtual ICollection<TariffPlanWiseMinPayAmount>? TariffPlanWiseMinPayAmounts { get; set; }
    public virtual ICollection<BillingHeader>? BillingHeaders { get; set; }
    public virtual ICollection<BillingDetail>? BillingDetails { get; set; }
    public virtual ICollection<BillingRebateDetail>? BillingRebateDetails { get; set; }
    public virtual ICollection<ConsumerSupplyInfo>? ConsumerSupplyInfos { get; set; }
    public virtual ICollection<LocationWiseProcessSummary>? LocationWiseProcessSummaries { get; set; }
    public virtual ICollection<SecurityDeposit>? SecurityDeposits { get; set; }

}
