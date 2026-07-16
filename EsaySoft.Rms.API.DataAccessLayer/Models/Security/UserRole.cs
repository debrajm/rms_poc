using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Security
{
    public class UserRole : BaseEntity
    {
        public int UserRoleId { get; set; }
        public int RoleId { get; set; }
        public int UserId { get; set; }
        public virtual LoginUser? User { get; set; }
        public virtual Role? Role { get; set; }
    }
}
