using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class BillingClass : BaseEntity
    {
        public int Billingclassid { get; set; }

        public Guid Billingclassaltid { get; set; }

        public string? Billingclasssyscode { get; set; }

        public string? Billingclassshortdesc { get; set; }

        public string? Billingclasslongdesc { get; set; }

        public int? Serviceid { get; set; }
        public int? Supplytypeid { get; set; }
        public virtual ICollection<Consumertariffcategorysupplytype> Consumertariffcategorysupplytypes { get; set; } = new List<Consumertariffcategorysupplytype>();

        public virtual Service? Service { get; set; }
    }
}
