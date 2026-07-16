using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class TariffCategoryTariffComponentViewModel 
    {
        public long Id { get; set; }
        public int Tariffcategoryid { get; set; }
        public long Tariffcomponentid { get; set; }
        public int Serviceid { get; set; }
        public string? Tariffcategorycomponentdesc { get; set; }
        public string? Isvariable { get; set; }
    }
}
