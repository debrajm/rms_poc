using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

public class Meterreadingsinglephase : BaseEntity
{
    public long Meterreadingsinglephaseid { get; set; }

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

    public decimal? Mdkwimp { get; set; }

    public DateTime? Mdkwimpts { get; set; }

    public decimal? Mdkvaimp { get; set; }

    public DateTime? Mdkvaimpts { get; set; }

    public int? Pwrondur { get; set; }

    public decimal? Kwhexp { get; set; }

    public decimal? Kvahexp { get; set; }

    public decimal? Mdkwexp { get; set; }

    public DateTime? Mdkwexpts { get; set; }

    public decimal? Mdkvaexp { get; set; }

    public DateTime? Mdkvaexpts { get; set; }

    public int? Phase { get; set; }

    public decimal? Kwhvalueactualpwr { get; set; }

    public decimal? Kvahvalueapparentpwr { get; set; }
}
