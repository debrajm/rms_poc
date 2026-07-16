using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class CurrencyViewModel : BaseModel
    {
        public int CurrencyId { get; set; }
        public string CurrencyCountry { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public string CurrencyDescription { get; set; } = string.Empty;
        public string CurrencySymbol { get; set; } = string.Empty;
        public string SubCurrencyUnit { get; set; } = string.Empty;
        public int SubCurrencyValue { get; set; }
    }
}
