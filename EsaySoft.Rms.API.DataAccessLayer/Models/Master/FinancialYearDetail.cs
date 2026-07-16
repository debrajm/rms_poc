using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class FinancialYearDetail : BaseEntity
{
    public int Id { get; set; }
    public int Finyearid { get; set; }
    public string Monthname { get; set; } = string.Empty;
    public string Monthcode { get; set; } = string.Empty;
    public int Monthno { get; set; }
    public DateTime Startdate { get; set; }
    public DateTime Enddate { get; set; }
    public bool IsProcessed { get; set; }
    public virtual FinancialYear? Financialyear { get; set; }
    public virtual ICollection<RebateTariffMapping>? RebateTariffFromDateMappings { get; set; }
    public virtual ICollection<RebateTariffMapping>? RebateTariffToDateMappings { get; set; }
    public virtual ICollection<RebateConsumerMapping>? RebateConsumerMappings { get; set; }
    public virtual ICollection<RebateTariffPlanMapping>? RebateTariffPlanFromDateMappings { get; set; }
    public virtual ICollection<RebateTariffPlanMapping>? RebateTariffPlanEndDateMappings { get; set; }
    public virtual ICollection<BillingHeader>? BillingHeaders { get; set; }
    public virtual ICollection<LocationWiseProcessSummary>? LocationWiseProcessSummaries { get; set; }
    public virtual ICollection<ConsumerAdvanceDetail>? ConsumerAdvanceDetails { get; set; }
}
