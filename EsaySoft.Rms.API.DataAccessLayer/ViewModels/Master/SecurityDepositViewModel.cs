using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class SecurityDepositViewModel
    {
        public int Id { get; set; }
        public int TariffId { get; set; }
        public string? TariffName { get; set; }
        public int SupplyTypeId { get; set; }
        public string? SupplyTypeName { get; set; }
        public decimal FromLoad { get; set; }
        public decimal ToLoad { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? AmountTypeId { get; set; }
        public string? AmountTypeName { get; set; }
        public decimal FixedAmount { get; set; }
        public decimal MaxSecurityAmount { get; set; }
        public decimal LoadFactorRate { get; set; }
        public int MonthCount { get; set; }
        public string? Expression { get; set; }
        [JsonIgnore]
        public DateTime CreatedOn { get; set; }
        [JsonIgnore]
        public string? CreatedBy { get; set; }
    }
}
