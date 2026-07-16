namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerChangeManagementViewModel
    {
        public int ConsumerId { get; set; }
        public string ConsumerNo { get; set; } = string.Empty;
        public string RequestNo { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime? ChangedOn { get; set; }

    }

    public class ConsumerNameCorrectionViewModel : ConsumerChangeManagementViewModel
    {
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public string FullName { get; set; } = string.Empty;
    }

    public class ConsumerAddressCorrectionViewModel : ConsumerChangeManagementViewModel
    {
        public string AddressLine1 { get; set; } = string.Empty;
        public string? HouseNo { get; set; }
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

    public class ConsumerEmailCorrectionViewModel : ConsumerChangeManagementViewModel
    {
        public string Email { get; set; } = string.Empty;
    }

    public class ConsumerMobileCorrectionViewModel : ConsumerChangeManagementViewModel
    {
        public string Mobileno { get; set; } = string.Empty;
    }

    public class ConsumerTariffCorrectionViewModel : ConsumerChangeManagementViewModel
    {
        public string TariffCategory { get; set; } = string.Empty;
        public string TariffCategoryCode { get; set; } = string.Empty;
        public int TariffCategoryId { get; set; } 
        public decimal SanctionedLoad { get; set; }
        public decimal ConnectedLoad { get; set; }
        public decimal ContractDemand { get; set; }
        public int LoadTypeId { get; set; }
        public string LoadTypeDesciption { get; set; } = string.Empty;
    }

    public class ConsumerOwnerCorrectionViewModel : ConsumerChangeManagementViewModel
    {
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? GuardianName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Mobileno { get; set; } = string.Empty;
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
        public int? CityId { get; set; }
        public int? StreetId { get; set; }

        public string? FullAddress { set; get; } = string.Empty;
    }

    public class ConsumerConnectionStatusViewModel : ConsumerChangeManagementViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
