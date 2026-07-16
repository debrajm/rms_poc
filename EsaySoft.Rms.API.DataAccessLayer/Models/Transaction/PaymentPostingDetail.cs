using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class PaymentPostingDetail : BaseEntity
    {
        public long PaymentPostingDetailId { get; set; }
        public long PaymentPostingId { get; set; }
        public int SerialNo { get; set; }
        public int TariffCategoryId { get; set; }
        public long TariffComponentId { get; set; }
        public int LedgerId { get; set; }
        public int? ParentLedgerId { get; set; }
        public decimal AmtCr { get; set; }
        public decimal AmtDr { get; set; }
        public string Narration { get; set; } = string.Empty;
        public int? RefPaymentPostingSerialNo { get; set; }
        public long? RefPaymentPostingDetailId { get; set; }

        public virtual PaymentPosting? PaymentPosting { get; set; }
        public virtual Tariffcategory? TariffCategory { get; set; }
        public virtual Tariffcomponent? TariffComponent { get; set; }
    }
}
