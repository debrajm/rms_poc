using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Security
{
    public class UserModule : BaseEntity
    {
        public int UserModuleId { get; set; }
        public int UserId { get; set; }
        public int ModuleId { get; set; }

        public virtual LoginUser? User { get; set; }
        public virtual Module? Module { get; set; }
    }
}
