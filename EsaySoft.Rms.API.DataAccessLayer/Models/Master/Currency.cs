using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class Currency : BaseEntity
    {
        public int CurrencyId { get; set; }
        public string CurrencyCountry { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public string CurrencyDescription { get; set; } = string.Empty;
        public string CurrencySymbol { get; set; } = string.Empty;
        public string SubCurrencyUnit { get; set; } = string.Empty;
        public int SubCurrencyValue { get; set; }

        public virtual ICollection<Company>? Companies { get; set; }
    }
}