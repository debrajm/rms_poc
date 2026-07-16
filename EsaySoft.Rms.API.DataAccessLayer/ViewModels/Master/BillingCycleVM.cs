using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class BillingCycleVM : BaseModel
    {
        public long Billingcycleid { get; set; }

        public Guid Billingcyclealtid { get; set; }

        public string? Billingcyclesyscode { get; set; }

        public string? Billingcycleshortdesc { get; set; }

        public string? Billingcyclelongdesc { get; set; }

        public int? Billingcycleinterval { get; set; }

        public DateTime? Billingcycletimes { get; set; }
        public int TotalRowNo { get; set; }
    }
}
