using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class TODSetupDataViewModel
    {
        public int Id { get; set; }
        public string? TODSysCode { get; set; }
        public string? TODShortDesc { get; set; }
        public string? TODLongDesc { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public int Duration { get; set; }
        public int SequenceNo { get; set; }
    }

    public class TODSetupViewModel
    {
        public int Id { get; set; }
        public string? TODSysCode { get; set; }
        public string? TODShortDesc { get; set; }
        public string? TODLongDesc { get; set; }
        public int SequenceNo { get; set; }
        [JsonIgnore]
        public string? CreatedBy { get; set; }
        [JsonIgnore]
        public DateTime? CreatedOn { get; set; }

        public List<TODSetupDetailViewModel>? TODSetupDetails { get; set; }
    }

    public class TODSetupDetailViewModel
    {
        public int Id { get; set; }
        public int TODSetupId { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public int Duration { get; set; }
    }
}
