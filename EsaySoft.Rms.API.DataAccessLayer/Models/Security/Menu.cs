using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Security
{
    public class Menu : BaseEntity
    {
        public int MenuId { get; set; }
        public int? ModuleId { get; set; }
        public string MenuCode { get; set; } = string.Empty;
        public string MenuName { get; set; } = string.Empty;
        public string MenuRoute { get; set; } = string.Empty;
        public int? ParentMenuId { get; set; }
        public string? IconName { get; set; }
        public int OrderNo { get; set; }

        public virtual Module? Module { get; set; }
        public virtual ICollection<UserMenu>? UserMenus { get; set; }

    }
}
