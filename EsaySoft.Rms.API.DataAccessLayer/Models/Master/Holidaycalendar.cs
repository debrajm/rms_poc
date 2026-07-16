using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Holidaycalendar : BaseEntity
{
    public int Holidaycalendarid { get; set; }

    public Guid Holidaycalendaraltid { get; set; }

    public string? Holidaycalendarsyscode { get; set; }

    public string? Holidaycalendarshortdesc { get; set; }

    public string? Holidaycalendarlongdesc { get; set; }

    public int Holidaycalendartype { get; set; }

    public int Holidaycalendaryear { get; set; }

    public int Holidaycalendarmonth { get; set; }

    public DateTime? Holidaycalendardate { get; set; }

    public int? Serviceid { get; set; }

    public virtual Service? Service { get; set; }
}
