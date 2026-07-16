namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class PaymentPrecedenceViewModel
    {
        public int PaymentPrecedenceid { get; set; }
        public int TariffCategoryId { get; set; }
        public long TariffComponentId { get; set; }
        public string? TariffComponentCode { get; set; }
        public string? TarriffComponentDesc { get; set; }
        public int PrecedenceOrder { get; set; }
        public long? TariffCategoryTariffComponentId { get; set; }
    }
}
