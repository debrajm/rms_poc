namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerTariffCategorySupplyTypeViewModel
    {
        public int Consumertariffcategorysupplytypeid { get; set; }

        public int? Consumerid { get; set; }

        public int? Supplytypeid { get; set; }
        public string? Supplytypedesc { get; set; }

        public int? Tariffcategoryid { get; set; }
        public string? Tariffcategorydesc { get; set; }
    }
}
