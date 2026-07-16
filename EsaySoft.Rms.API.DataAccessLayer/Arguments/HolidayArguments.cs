namespace EsaySoft.Rms.API.DataAccessLayer.Arguments
{
    public class HolidayArguments : BaseSearchShortParams
    {
        public int Year { get; set; } 
        public int Month { get; set; }
        public string? DayName { get; set; }
    }
}
