namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security
{
    public class UserDetailViewModel
    {
        public string? UserName { get; set; }
        public List<string>? Role { get; set; }
        public List<ModuleViewModel>? Module { get; set; }
    }

    public class ModuleViewModel
    {
        public string? ModuleName { get; set; }
        public string? ModuleCode { get; set; }
        public string? ModuleDesc { get; set; }
        public string? IconName { get; set; }
        public string? Link { get; set; }
        public List<SubModuleViewModel>? SubMenus { get; set; }
    }

    public class SubModuleViewModel
    {
        public string? SubMenu { get; set; }
        public string? SubMenuCode { get; set; }
        public string? IconName { get; set; }
        public string? Link { get; set; }
        public List<SubMenuDetail>? SubMenus { get; set; }
    }

    public class SubMenuDetail
    {
        public string? SubMenuName { get; set; }
        public string? SubMenuCode { get; set; }
        public string? IconName { get; set; }
        public string? Link { get; set; }
        public List<SubMenuDetail>? SubMenus { get; set; }
    }
}
