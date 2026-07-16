namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class SPMeterReading
    {
        public List<SinglePhaseMeterReadingViewModel>? Spmtrreadings { get; set; }
    }
    public class SinglePhaseMeterReadingViewModel
    {
        public string? msn { get; set; }
        public DateTime ts { get; set; }
        public decimal pf { get; set; }
        public decimal? kwhimp { get; set; }
        public decimal? kwhimp1 { get; set; }
        public decimal? kwhimp2 { get; set; }
        public decimal? kwhimp3 { get; set; }
        public decimal? kwhimp4 { get; set; }
        public decimal? kwhimp5 { get; set; }
        public decimal? kwhimp6 { get; set; }
        public decimal? kwhimp7 { get; set; }
        public decimal? kwhimp8 { get; set; }
        public decimal? kvahimp { get; set; }
        public decimal? kvahimp1 { get; set; }
        public decimal? kvahimp2 { get; set; }
        public decimal? kvahimp3 { get; set; }
        public decimal? kvahimp4 { get; set; }
        public decimal? kvahimp5 { get; set; }
        public decimal? kvahimp6 { get; set; }
        public decimal? kvahimp7 { get; set; }
        public decimal? kvahimp8 { get; set; }
        public decimal? mdkwimp { get; set; }
        public DateTime? mdkwimpts { get; set; }
        public decimal? mdkvaimp { get; set; }
        public DateTime? mdkvaimpts { get; set; }
        public int? pwrondur { get; set; }
        public decimal? kwhexp { get; set; }
        public decimal? kvahexp { get; set; }
        public decimal? mdkwexp { get; set; }
        public DateTime? mdkwexpts { get; set; }
        public decimal? mdkvaexp { get; set; }
        public DateTime? mdkvaexpts { get; set; }
        public int phase { get; set; }
    }
}
