namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class TPMeterReading
    {
        public List<ThreePhaseMeterReadingViewModel>? Tpmtrreadings { get; set; }
    }

    public class ThreePhaseMeterReadingViewModel
    {
        public string msn { get; set; } = string.Empty;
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
        public decimal? mdkvaimp { get; set; }
        public DateTime? mdkvaimpts { get; set; }
        public int? pwrondur { get; set; }
        public decimal? kwhexp { get; set; }
        public decimal? kvahexp { get; set; }
        public decimal? mdkwimp { get; set; }
        public DateTime? mdkwimpts { get; set; }
        public decimal? mdkwimp1 { get; set; }
        public DateTime? mdkwimp1ts { get; set; }
        public decimal? mdkwimp2 { get; set; }
        public DateTime? mdkwimp2ts { get; set; }
        public decimal? mdkwimp3 { get; set; }
        public DateTime? mdkwimp3ts { get; set; }
        public decimal? mdkwimp4 { get; set; }
        public DateTime? mdkwimp4ts { get; set; }
        public decimal? mdkwimp5 { get; set; }
        public DateTime? mdkwimp5ts { get; set; }
        public decimal? mdkwimp6 { get; set; }
        public DateTime? mdkwimp6ts { get; set; }
        public decimal? mdkwimp7 { get; set; }
        public DateTime? mdkwimp7ts { get; set; }
        public decimal? mdkwimp8 { get; set; }
        public DateTime? mdkwimp8ts { get; set; }
        public decimal? mdkvaimp1 { get; set; }
        public DateTime? mdkvaimp1ts { get; set; }
        public decimal? mdkvaimp2 { get; set; }
        public DateTime? mdkvaimp2ts { get; set; }
        public decimal? mdkvaimp3 { get; set; }
        public DateTime? mdkvaimp3ts { get; set; }
        public decimal? mdkvaimp4 { get; set; }
        public DateTime? mdkvaimp4ts { get; set; }
        public decimal? mdkvaimp5 { get; set; }
        public DateTime? mdkvaimp5ts { get; set; }
        public decimal? mdkvaimp6 { get; set; }
        public DateTime? mdkvaimp6ts { get; set; }
        public decimal? mdkvaimp7 { get; set; }
        public DateTime? mdkvaimp7ts { get; set; }
        public decimal? mdkvaimp8 { get; set; }
        public DateTime? mdkvaimp8ts { get; set; }
        public decimal? kvarhq1 { get; set; }
        public decimal? kvarhq2 { get; set; }
        public decimal? kvarhq3 { get; set; }
        public decimal? kvarhq4 { get; set; }
        public decimal? mdkwexp { get; set; }
        public DateTime? mdkwexpts { get; set; }
        public decimal? mdkvaexp { get; set; }
        public DateTime? mdkvaexpts { get; set; }
        public int phase { get; set; }
    }
}
