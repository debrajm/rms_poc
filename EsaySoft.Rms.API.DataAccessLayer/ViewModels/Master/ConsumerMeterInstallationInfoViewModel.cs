namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerMeterInstallationInfoViewModel
    {
        public long ConsumerMeterInstallationInfoId { get; set; }
        public long ConsumerId { get; set; }
        public int MeterId { get; set; }
        public string? HouseNo { get; set; }
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string? Landmark { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public string TownVillage { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string FullAddress { get; set; } = string.Empty;
        public int? StreetId { get; set; }
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
    }
}
