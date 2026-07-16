using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class TODSetupDetail : BaseEntity
    {
        public int Id { get; set; }
        public int TODSetupId { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public int Duration { get; set; }
        public virtual TODSetup? TODSetup { get; set; }

    }
}
