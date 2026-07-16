using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.NCMS
{
    public class SystemUsers : BaseEntity
    {
        public long SystemUserId { get; set; }
        public string UserName { get; set; }
        public string Designation { get; set; }
        public long AssignedApplicationId { get; set; }

    }
}
