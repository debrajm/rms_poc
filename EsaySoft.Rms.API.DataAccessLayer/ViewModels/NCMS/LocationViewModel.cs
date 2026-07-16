namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS
{
    public class LocationViewModel
    {
        public int StreetId { get; set; }
        public string? StreetName { get; set; }
        public string? StreetCode { get; set; }
        public int CityId { get; set; }
        public string? CityName { get; set; }
        public string? CityCode { get; set; }
        public int StateId { get; set; }
        public string? StateName { get; set; }
        public string? StateCode { get; set; }
        public int CountryId { get; set; }
        public string? CountryName { get; set; }
        public string? CountryCode { get; set; }
    }
}
