namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs
{
    public class MdmIntegrationViewModel
    {
        public string Profile { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public int? ConsumerId { get; set; }
        public int? StartId { get; set; }
        public int? Limit { get; set; }
        public int? JobId { get; set; }
        public string JobName { get; set; } = string.Empty;

    }
}
