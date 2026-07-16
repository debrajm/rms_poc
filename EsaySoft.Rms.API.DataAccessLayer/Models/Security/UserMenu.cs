using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Security
{
    public class UserMenu : BaseEntity
    {
        public int UserMenuId { get; set; }
        public int UserId { get; set; }
        public int MenuId { get; set; }

        public virtual LoginUser? User { get; set; }
        public virtual Menu? Menu { get; set; }
    }
}
