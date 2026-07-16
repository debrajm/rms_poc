using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Security
{
    public class LoginUser : BaseEntity
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int? CompanyId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public long MobilePhone { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? VerificationCode { get; set; }
        public DateTime? VerificationDate { get; set; }
        public DateTime? VerificationExpiryDate { get; set; }
        public bool IsSystemUser { get; set; }
        public bool IsForcePasswordReset { get; set; }
        public bool IsSuperAdmin { get; set; }
        public string? ProfileImage { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public string? LanguageCode { get; set; }
        public Company? Company { get; set; }
        public virtual ICollection<UserRole>? UserRoles { get; set; }
        public virtual ICollection<UserModule>? UserModules { get; set; }
        public virtual ICollection<UserMenu>? UserMenus { get; set; }
        public virtual ICollection<UserWiseAdminHierarchy>? UserWiseAdminHierarchies { get; set; }

    }
}
