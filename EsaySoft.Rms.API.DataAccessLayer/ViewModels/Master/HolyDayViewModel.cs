namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class HolyDayViewModel
    {
        public int Holidaycalendarid { get; set; }
        public Guid Holidaycalendaraltid { get; set; }
        public string Holidaycalendarsyscode { get; set; } = string.Empty;
        public string Holidaycalendarshortdesc { get; set; } = string.Empty;
        public string Holidaycalendarlongdesc { get; set; } = string.Empty;
        public int Holidaycalendartype { get; set; }
        public int Holidaycalendaryear { get; set; }
        public int Holidaycalendarmonth { get; set; }
        public int Holidaycalendarday { get; set; }
        public DateTime Holidaycalendardate { get; set; }
        public int Serviceid { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public string? Updatedby { get; set; }
        public DateTime? Updateddate { get; set; }
        public bool Isactive { get; set; }
        public bool Isdelete { get; set; }
        public int TotalRowNo { get; set; }
        public string DayOfWeek { get; set; } = string.Empty;
        public string LookupName { get; set; } = string.Empty;
    }

    public class HolidayList
    {
        public DateTime WeekenDate { get; set; }
        public int HolidayType { get; set; }
        public string HolidayName { get; set; } = string.Empty;

    }

    public class WeekEndViewModel
    {
        public string dayOfWeek { get; set; } = string.Empty;
        public int Holidaycalendartype { get; set; }
        public int Holidaycalendarday { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Serviceid { get; set; }
        public int Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public int Updatedby { get; set; }
        public DateTime? Updateddate { get; set; }

    }
}
