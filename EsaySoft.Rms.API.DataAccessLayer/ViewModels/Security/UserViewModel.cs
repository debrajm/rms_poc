namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security
{
    public class UserViewModel
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? CompanyId { get; set; }
        public long MobilePhone { get; set; }
        public string? Email { get; set; }
        public bool IsForcePasswordReset { get; set; }
        public bool IsActive { get; set; }
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? CompanyName { get; set; }
        public int TotalRowNo { get; set; }
        public int? AdminHirarchyId { get; set; }
        public string? AdminHirarchyDesc { get; set; }
        public int? LocationTypeId { get; set; }
    }

    public class  LoginViewModel
    {
        public string? UserName { get; set; }

        public string? Password { get; set; }

    }
}
