namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class ReportTariffDetailViewModel
    {
        public int? SubdivisionId { get; set; }

        public long? TariffComponentid { get; set; }

        public string? TariffComponentSysCode { get; set; }

        public decimal? ComponentAmount { get; set; }

        public decimal? ComponentPaidAmount { get; set; }
    }
}
