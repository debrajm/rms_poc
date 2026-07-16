using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class BillingClassViewModel : BaseModel
    {
        public int Billingclassid { get; set; }
        public Guid Billingclassaltid { get; set; }
        public string? Billingclasssyscode { get; set; }
        public string? Billingclassshortdesc { get; set; }
        public string? Billingclasslongdesc { get; set; }
        public int? Serviceid { get; set; }
        public int? Supplytypeid { get; set; }
        public string? Supplytypedesc { get; set; }
        public int TotalRowNo { get; set; }
    }
}
