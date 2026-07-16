using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class TariffComponentViewModel 
    {
        public long Tariffcomponentid { get; set; }
        public Guid? Tariffcomponentaltid { get; set; }
        public string? Tariffcomponentsyscode { get; set; }
        public string? Tariffcomponentshortdesc { get; set; }
        public string? Tariffcomponentlongdesc { get; set; }
        public int Serviceid { get; set; }
        public int TotalRowNo { get; set; }
        public long? SubLedgerId { get; set; }
        public bool IsTODApply { get; set; }
        public long? LedgerId { get; set; }
        public string? LedgerDesc { get; set; }
        public int? CategoryTypeId { get; set; }
        public string? CategoryTypeDesc { get; set; }
        public int? TODSetupId { get; set; }
        public string? TODSetupCode { get; set; }
        public string? TODSetupDesc { get; set; }
        public int? UOMId { get; set; }
        public string? UOMDesc { get; set; }
    }
}