namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConnectionPurposeViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string? LongDescription { get; set; }
    }
}
