namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class PersonViewModel
    {
        public long PersonId { get; set; }
        public string? Salutation { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string FullName { set { } get { return Salutation + " " + FirstName + " " + LastName; } }
        public string? HouseNo { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? Landmark { get; set; }
        public string? PostalCode { get; set; }
        public string? TownVillage { get; set; }
        public string? District { get; set; }
        public string? StateName { get; set; }
        public string? CountryName { get; set; }

        public string? FullAddress { get; set; }
        public string? MobileNo { get; set; }
        public string? AlternateMobileNo { get; set; }
        public string? PhoneNo { get; set; }
        public string? EmailId { get; set; }
        public string? AlternateEmailId { get; set; }
        public int? StreetId { get; set; }
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
    }
}