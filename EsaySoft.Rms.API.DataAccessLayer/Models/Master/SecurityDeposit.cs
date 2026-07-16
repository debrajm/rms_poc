using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class SecurityDeposit : BaseEntity
    {
        public int Id { get; set; }
        public int TariffId { get; set; }
        public int SupplyTypeId { get; set; }
        public decimal FromLoad { get; set; }
        public decimal ToLoad { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int AmountTypeId { get; set; }
        public decimal FixedAmount { get; set; }
        public decimal MaxSecurityAmount { get; set; }
        public decimal LoadFactorRate { get; set; }
        public int MonthCount { get; set; }
        public string? Expression { get; set; }

        public Tariffcategory? Tariff { get; set; }
        public Supplytype? SupplyType { get; set; }
    }
}
