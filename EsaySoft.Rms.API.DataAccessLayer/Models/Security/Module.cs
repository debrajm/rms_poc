using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Security
{
    public class Module : BaseEntity
    {
        public int ModuleId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string ModuleDesc { get; set; } = string.Empty;
        public string IconName { get; set; } = string.Empty;
        public string ModuleRoute { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public int OrderNo { get; set; }

        public  virtual ICollection<UserModule>? UserModules { get; set; }
        public virtual ICollection<Menu>? Menus { get; set; }
    }
}
