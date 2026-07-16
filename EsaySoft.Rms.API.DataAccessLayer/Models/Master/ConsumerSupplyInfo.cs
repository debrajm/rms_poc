using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerSupplyInfo : BaseEntity
    {
        public long ConsumerSupplyInfoId { get; set; }
        public long ConsumerId { get; set; } // Ensure this is long
        public int ConnectionTypeId { get; set; }
        public string? VoltageLevel { get; set; }
        public int TariffId { get; set; }
        public int CategoryId { get; set; }
        public string? Classification { get; set; }
        public int PaymentTypeId { get; set; }
        public int ConnectionStatusId { get; set; }
        public decimal SanctionedLoad { get; set; }
        public decimal ConnectedLoad { get; set; }
        public decimal ContractDemand { get; set; }
        public int LoadTypeId { get; set; }
        public int MeterLocationid { get; set; }
        public decimal ConnectedCTRatio { get; set; }
        public decimal ConnectedPTRatio { get; set; }
        public string ConnectedTo { get; set; } = string.Empty;
        public DateTime ServiceStartDate { get; set; }
        public DateTime? TariffApplicableOn { get; set; }
        public Consumer? Consumer { get; set; }
        public Tariffcategory? Tariff { get; set; }
        public Supplytype? ConnectionType { get; set; }
    }

}
