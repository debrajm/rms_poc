using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Adminhierarchy : BaseEntity
{
    public int Adminhierarchyid { get; set; }

    public Guid Adminhierarchyaltid { get; set; }

    public string? Adminhierarchysyscode { get; set; }

    public string? Adminhierarchyshortdesc { get; set; }

    public string? Adminhierarchylongdesc { get; set; }

    public int? Adminhierarchyparentid { get; set; }

    public int? Adminhierarchyorderno { get; set; }

    public int? Hierarchynomenclatureid { get; set; }

    public int? Serviceid { get; set; }

    public string? Adminhierarchyaddress { get; set; }

    public string? Adminhierarchyphoneno { get; set; }
    public string? AdminhierarchyEmail { get; set; }

    public virtual Hierarchynomenclature? Hierarchynomenclature { get; set; }
    public virtual Service? Service { get; set; }
    public virtual ICollection<AdminhierarchyContact>? AdminhierarchyContacts { get; set; }
    public virtual ICollection<BillingGroupMapping>? BillingGroupMappings { get; set; }
    public virtual ICollection<BillingGroupMapping>? ParentBillingGroupMappings { get; set; }
    public virtual ICollection<UserWiseAdminHierarchy>? UserWiseAdminHierarchies { get; set; }
    public virtual ICollection<LocationWiseProcessSummary>? LocationWiseProcessSummaries { get; set; }
    public virtual ICollection<Paymentcollection>? Paymentcollections { get; set; }
    public virtual ICollection<BillingHeader>? BillingHeaders { get; set; }
    public virtual ICollection<Consumer>? Consumers { get; set; }
}
