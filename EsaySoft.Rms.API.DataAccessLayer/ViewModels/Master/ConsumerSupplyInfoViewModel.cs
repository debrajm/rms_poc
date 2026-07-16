namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerSupplyInfoViewModel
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

        public string ConnectionTypeDesc { get; set; } = string.Empty;
        public string TariffCategoryDesc { get; set; } = string.Empty;
        public string CategoryDesc { get; set; } = string.Empty;
        public string PaymentTypeDesc { get; set; } = string.Empty;
        public string ConnectionStatusDesc { get; set; } = string.Empty;
        public string LoadTypeDesc { get; set; } = string.Empty;
        public string MeterLocation { get; set; } = string.Empty;
        public DateTime? ServiceStartDate { get; set; }

        public string? TariffCategorySysCode { get; set; }
        public string? SupplyTypeSysCode { get; set; }
        public string? CategorySysCode { get; set; }
        public string? PaymentTypeSysCode { get; set; }
        public string? ConnectionStatusSysCode { get; set; }
        public string? LoadTypeSysCode { get; set; }
        public string? MeterLocationSysCode { get; set; }

    }
}
