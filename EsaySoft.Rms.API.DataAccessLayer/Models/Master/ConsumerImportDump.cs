using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerImportDump : BaseEntity
    {
        public long Id { get; set; }
        public string ConsumerId { get; set; } = string.Empty;
        public string ConsumerCode { get; set; } = string.Empty;
        public string? LegacyConsumerCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Salutation { get; set; }
        public string? ConsumerName { get; set; }
        public string? BillingAddressLine1 { get; set; }
        public string? BillingAddressLine2 { get; set; }
        public string? BillingLandmark { get; set; }
        public string? BillingPostCode { get; set; }
        public string? BillingTownVillage { get; set; }
        public string? BillingDistrict { get; set; }
        public string? BillingStateRegion { get; set; }
        public string? BillingCountry { get; set; }
        public string? BillingAddress { get; set; }
        public string? MobileNumber { get; set; }
        public string? AlternateMobileNumber { get; set; }
        public long LandlineNumber { get; set; }
        public string? EmailID { get; set; }
        public string? AlternateEmailID { get; set; }
        public string? ConsumerPriority { get; set; }
        public string? InstallationAddressLine1 { get; set; }
        public string? InstallationAddressLine2 { get; set; }
        public string? InstallationLandmark { get; set; }
        public string? InstallationPostCode { get; set; }
        public string? InstallationTownVillage { get; set; }
        public string? InstallationDistrict { get; set; }
        public string? InstallationStateRegion { get; set; }
        public string? InstallationCountry { get; set; }
        public string? InstallationAddress { get; set; }
        public double? Lattitude { get; set; }
        public double? Longitude { get; set; }
        public string? OfficeCode { get; set; }
        public string? OfficeName { get; set; }
        public string? AreaType { get; set; }
        public string? SubStationPRSCode { get; set; }
        public string? SubStationPRSName { get; set; }
        public string? FeederGasMainCode { get; set; }
        public string? FeederGasMainName { get; set; }
        public string? DTRegulatorCode { get; set; }
        public string? DTRegulatorName { get; set; }
        public string? ConnectionType { get; set; }
        public string? VoltageLevel { get; set; }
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
        public decimal? MeterCTRatio { get; set; }
        public decimal? MeterPTRatio { get; set; }
        public decimal? MF { get; set; }
        public string? DisplayDigit { get; set; }
        public string? CommunicationType { get; set; }
        public string? MeterLocation { get; set; }
        public decimal? ConnectedCTRatio { get; set; }
        public decimal? ConnectedPTRatio { get; set; }
        public string? ConnectedTo { get; set; }
        public DateTime? ServiceStartDate { get; set; }
        public string? BillDay { get; set; }
        public string? BillCycle { get; set; }
        public string? BillingGroup { get; set; }
        public string? UtilityType { get; set; }
        public bool? Isvalidate { get; set; }
        public bool? Isapprove { get; set; }
        public int? Isprocess { get; set; }
        public string? ValidationMessage { get; set; }
        public long? mdmconsumerid { get; set; }
        public DateTime? MeterInstallDate { get; set; }
        public string? GuardianName { get; set; }
        public decimal? MeterInitialReading { get; set; }
        public virtual ICollection<ConsumerImportValidationInfo>? ConsumerImportValidationInfos { get; set; }
    }
}
