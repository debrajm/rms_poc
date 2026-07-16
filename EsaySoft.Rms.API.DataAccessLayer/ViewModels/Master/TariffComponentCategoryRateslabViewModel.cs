using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class TariffComponentCategoryRateslabViewModel 
    {
        public int Tariffcomponentcategoryrateslabid { get; set; }
        public int Tariffcategoryid { get; set; }
        public long Tariffcomponentid { get; set; }
        public int? Rateslabid { get; set; }
        public Guid Tariffararchivalaltid { get; set; }
    }
}
