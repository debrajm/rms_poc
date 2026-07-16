namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class BankViewModel
    {
        public int Id { get; set; }
        public string BankSysCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string IFSCCode { get; set; } = string.Empty;
        public string? BranchAddress { get; set; }
        public int? CityId { get; set; }
        public string? CityName { get; set; }
        public int? StateId { get; set; }
        public string? StateName { get; set; }
    }
}
