using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Security
{
    public class Role : BaseEntity
    {
        public int RoleId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int RoleType { get; set; }

        public virtual ICollection<UserRole>? UserRoles { get; set; }
    }
}
