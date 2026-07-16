namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class FinancialYearDetailViewModel
    {
        public int Id { get; set; }
        public int Finyearid { get; set; }
        public string Monthname { get; set; } = string.Empty;
        public string Monthcode { get; set; } = string.Empty;
        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }
        public int Monthno { get; set; }
        public string? Finyearname { get; set; }
    }
}
