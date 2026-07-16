using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class BillingGroupViewModel : BaseModel
    {
        public long Billinggroupid { get; set; }
        public Guid? Billinggroupaltid { get; set; }
        public string? Billinggroupsyscode { get; set; }
        public string? Billinggroupshortdesc { get; set; }
        public string? Billinggrouplongdesc { get; set; }
        public int? Serviceid { get; set; }
        public int TotalRowNo { get; set; }
    }
    public class BillingCycleViewModel
    {
        public long Billingcycleid { get; set; }
        public Guid? Billingcyclealtid { get; set; }
        public string? Billingcyclesyscode { get; set; }
        public string? Billingcycleshortdesc { get; set; }
        public string? Billingcyclelongdesc { get; set; }
        public bool Isactive { get; set; }
    }
}
