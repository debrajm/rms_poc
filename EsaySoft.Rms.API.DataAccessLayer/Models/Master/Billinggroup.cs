using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Billinggroup : BaseEntity
{
    public long Billinggroupid { get; set; }

    public Guid Billinggroupaltid { get; set; }

    public string? Billinggroupsyscode { get; set; }

    public string? Billinggroupshortdesc { get; set; }

    public string? Billinggrouplongdesc { get; set; }

    public int? Serviceid { get; set; }

    public Guid? Adminhierarchyaltid { get; set; }

    public virtual ICollection<PaymentPosting>? PaymentPostings { get; set; }
    public virtual ICollection<BillingGroupMapping>? BillingGroupMappings { get; set; }
    public virtual ICollection<BillingHeader>? BillingHeaders { get; set;}
    public virtual ICollection<LocationWiseProcessSummary>? LocationWiseProcessSummaries { get; set; }
    public virtual ICollection<Consumer>? Consumers { get; set; }
    public  virtual ICollection<Paymentcollection>? Paymentcollections { get; set; }
}
