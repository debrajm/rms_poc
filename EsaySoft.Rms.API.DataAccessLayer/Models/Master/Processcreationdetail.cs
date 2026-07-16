using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Processcreationdetail : BaseEntity
{
    public long Id { get; set; }

    public long Processcreationid { get; set; }

    public string? Processdetailname { get; set; }

    public DateTime? Startdate { get; set; }

    public TimeOnly? Starttime { get; set; }
    public DateTime? CustomeStartdate { get; set; }

    public TimeOnly? CustomeStarttime { get; set; }

    public int? Finyeardetailid { get; set; }
    public Processcreation? Processcreation { get; set; }

    public ICollection<ScheduleLog>? ScheduleLogs { get; set; }
}
