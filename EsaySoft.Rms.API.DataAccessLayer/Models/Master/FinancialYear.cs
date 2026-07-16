using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class FinancialYear : BaseEntity
{
    public int Id { get; set; }
    public int Companyid { get; set; }
    public int Serviceid { get; set; }
    public string Finyearcode { get; set; } = string.Empty;
    public string Finyearname { get; set; } = string.Empty;
    public DateTime Startdate { get; set; }
    public DateTime Enddate { get; set; }
    public virtual ICollection<FinancialYearDetail> Financialyeardetails { get; set; } = new List<FinancialYearDetail>();
    public virtual ICollection<BillingHeader>? BillingHeaders { get; set; }
    public virtual ICollection<LocationWiseProcessSummary>? LocationWiseProcessSummaries { get; set; }
    public virtual ICollection<ConsumerAdvanceDetail>? ConsumerAdvanceDetails { get; set; }
}
