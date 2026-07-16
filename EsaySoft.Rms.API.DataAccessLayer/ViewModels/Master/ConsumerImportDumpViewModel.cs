using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using System.ComponentModel.DataAnnotations.Schema;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerImportDumpViewModel
    {
        public long Id { get; set; }
        public string ConsumerId { get; set; } = string.Empty;
        public string ConsumerCode { get; set; } = string.Empty;
        public string? LegacyConsumerCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Salutation { get; set; }
        public string? EmailID { get; set; }
        public string? OfficeCode { get; set; }
        public string? OfficeName { get; set; }
        public string? TariffCode { get; set; }
        public string? Category { get; set; }
        public string? Classification { get; set; }
        public string? PaymentType { get; set; }
        public string? NetMeter { get; set; }
        public string? ConnectionStatus { get; set; }
        public string? SanctionedLoad { get; set; }
        public string? ConnectedLoad { get; set; }
        public string? ContractDemand { get; set; }
        public string? LoadType { get; set; }
        public string? Phase { get; set; }
        public string? MSN { get; set; }
        public string? MeterMake { get; set; }

        [NotMapped]
        public int TotalRowNo { get; set; }
        public List<ConsumerValidationInfoViewModel>? ValidationDetails { get; set; }
    }

    public class ConsumerValidationInfoViewModel
    {
        public int ValidationType { get; set; }
        public string? PropertyName { get; set; }
        public string? Message { get; set; }
        public long? ConsumerImportDumpId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? ConsumerCode { get; set; }
    }

    public class ConsumerImportDumpDisplayViewModel : ConsumerImportDump
    {
        [NotMapped]
        public int TotalRowNo { get; set; }
    }
    
}
