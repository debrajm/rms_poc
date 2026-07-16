using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class RateSlabViewModel : BaseModel
    {
        public int Rateslabid { get; set; }

        public Guid? Rateslabaltid { get; set; }

        public string? Rateslabsyscode { get; set; }

        public string? Rateslabshortdesc { get; set; }

        public string? Rateslablongdesc { get; set; }

        public string? Rateslabtype { get; set; }

        public DateTime? Startdate { get; set; }

        public DateTime? Enddate { get; set; }

        public bool IsSlab { get; set; }
        public int Serviceid { get; set; }
        public int TotalRowNo { get; set; }
        public  bool Istodapply { get; set; }
        public int? Uomid { get; set; }
        public string? Uomdesc { get; set; }
        public int? RateSlabTypePeriodId { get; set; }
        public string? RateSlabTypePeriodDesc { get; set; }
        public List<RateSlabDetailViewModel>? RateSlabDetailViewModels { get; set; }

    }
}
