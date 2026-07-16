using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

public class Meterreadingthreephase : BaseEntity
{
    public long Meterreadingthreephaseid { get; set; }

    public string Meterserialno { get; set; } = string.Empty;

    public DateTime Ts { get; set; }

    public decimal? Pf { get; set; }

    public decimal? Kwhimp { get; set; }

    public decimal? Kwhimp1 { get; set; }

    public decimal? Kwhimp2 { get; set; }

    public decimal? Kwhimp3 { get; set; }

    public decimal? Kwhimp4 { get; set; }

    public decimal? Kwhimp5 { get; set; }

    public decimal? Kwhimp6 { get; set; }

    public decimal? Kwhimp7 { get; set; }

    public decimal? Kwhimp8 { get; set; }

    public decimal? Kvahimp { get; set; }

    public decimal? Kvahimp1 { get; set; }

    public decimal? Kvahimp2 { get; set; }

    public decimal? Kvahimp3 { get; set; }

    public decimal? Kvahimp4 { get; set; }

    public decimal? Kvahimp5 { get; set; }

    public decimal? Kvahimp6 { get; set; }

    public decimal? Kvahimp7 { get; set; }

    public decimal? Kvahimp8 { get; set; }

    public decimal? Mdkvaimp { get; set; }

    public DateTime? Mdkvaimpts { get; set; }

    public int? Pwrondur { get; set; }

    public decimal? Kwhexp { get; set; }

    public decimal? Kvahexp { get; set; }

    public decimal? Mdkwimp { get; set; }

    public DateTime? Mdkwimpts { get; set; }

    public decimal? Mdkwimp1 { get; set; }

    public DateTime? Mdkwimp1ts { get; set; }

    public decimal? Mdkwimp2 { get; set; }

    public DateTime? Mdkwimp2ts { get; set; }

    public decimal? Mdkwimp3 { get; set; }

    public DateTime? Mdkwimp3ts { get; set; }

    public decimal? Mdkwimp4 { get; set; }

    public DateTime? Mdkwimp4ts { get; set; }

    public decimal? Mdkwimp5 { get; set; }

    public DateTime? Mdkwimp5ts { get; set; }

    public decimal? Mdkwimp6 { get; set; }

    public DateTime? Mdkwimp6ts { get; set; }

    public decimal? Mdkwimp7 { get; set; }

    public DateTime? Mdkwimp7ts { get; set; }

    public decimal? Mdkwimp8 { get; set; }

    public DateTime? Mdkwimp8ts { get; set; }

    public decimal? Mdkvaimp1 { get; set; }

    public DateTime? Mdkvaimp1ts { get; set; }

    public decimal? Mdkvaimp2 { get; set; }

    public DateTime? Mdkvaimp2ts { get; set; }

    public decimal? Mdkvaimp3 { get; set; }

    public DateTime? Mdkvaimp3ts { get; set; }

    public decimal? Mdkvaimp4 { get; set; }

    public DateTime? Mdkvaimp4ts { get; set; }

    public decimal? Mdkvaimp5 { get; set; }

    public DateTime? Mdkvaimp5ts { get; set; }

    public decimal? Mdkvaimp6 { get; set; }

    public DateTime? Mdkvaimp6ts { get; set; }

    public decimal? Mdkvaimp7 { get; set; }

    public DateTime? Mdkvaimp7ts { get; set; }

    public decimal? Mdkvaimp8 { get; set; }

    public DateTime? Mdkvaimp8ts { get; set; }

    public decimal? Kvarhq1 { get; set; }

    public decimal? Kvarhq2 { get; set; }

    public decimal? Kvarhq3 { get; set; }

    public decimal? Kvarhq4 { get; set; }

    public decimal? Mdkwexp { get; set; }

    public DateTime? Mdkwexpts { get; set; }

    public decimal? Mdkvaexp { get; set; }

    public DateTime? Mdkvaexpts { get; set; }

    public int? Phase { get; set; }

    public decimal? Kwhvalueactualpwr { get; set; }

    public decimal? Kvahvalueapparentpwr { get; set; }
}
