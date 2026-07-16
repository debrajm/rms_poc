namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ProcessTypeSettingViewModel
    {
        public int Id { get; set; }

        public int Calendaryearid { get; set; }

        public int Processtypeid { get; set; }

        public string? ProcessTypeTitle { get; set; }

        public int? Cutoffday { get; set; }

        public int? Startdayofffset { get; set; }
        public int? Enddayoffset { get; set; }

        public bool? Isactive { get; set; }

        public string? CalenderName { get; set; }
        public int? Startday { get; set; }
        public bool? IsAutomated { get; set; }
    }
}
