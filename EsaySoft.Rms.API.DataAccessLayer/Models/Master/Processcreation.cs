using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Processcreation : BaseEntity
{
    public long Id { get; set; }

    public string? Processname { get; set; }

    public int? Startdayofmonth { get; set; }

    public TimeOnly? Starttime { get; set; }

    public int Processtypeid { get; set; }

    public int? Cutoffday { get; set; }
    public int? StartDay { get; set; }

    public int? Startdayofffset { get; set; }

    public int? Enddayoffset { get; set; }
    public bool? IsAutomated { get; set; }

    public bool? RunTillEndOffset { get; set; }

    public long? Billgroupid { get; set; }

    public int? Finyearid { get; set; }

    public int? Finyeardetailid { get; set; }

    public virtual ICollection<Processcreationdetail>? Processcreationdetails { get; set; }

    public virtual Processtype Processtype { get; set; } = null!;


}
