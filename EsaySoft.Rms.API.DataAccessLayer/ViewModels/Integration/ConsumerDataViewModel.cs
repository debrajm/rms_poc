namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration
{
    public class ConsumerDataViewModel
    {
        public long ConsumerId { get; set; }
        public string? ConsumerNo { get; set; }
        public string? ConsumerName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
        public string? TariffCategory { get; set; }
        public string? TariffCategoryCode { get; set; }
        public int TariffCategoryId { get; set; }
    }

    public class ConsumerAddressDataViewModel : ConsumerDataViewModel
    {
        public string? GuardianName { get; set; }
        public string? HouseNo { get; set; }
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string? Landmark { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public string TownVillage { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? DistrictId { get; set; }
        public int? TownVillageId { get; set; }
        public string? FullAddress { set; get; }
    }

    public class ConsumerTariffDataViewModel : ConsumerDataViewModel
    {
        public decimal SanctionedLoad { get; set; }
        public decimal ConnectedLoad { get; set; }
        public decimal ContractDemand { get; set; }
        public int LoadTypeId { get; set; }
        public string? LoadTypeDesciption { get; set; }
        public int ConsumerStatus { get; set; }
        public string? ConsumerStatusDescription { get; set; }
        public DateTime? ConsumerStatusDate { get; set; }
        public string? MeterNo { get; set; }
        public DateTime? LastReadingDate { get; set; }
    }

}