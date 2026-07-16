using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;

namespace EsaySoft.Rms.API.Service.IService.Security
{
    public interface ILoginUserService
    {
        Task<BaseViewModel> SaveUserInfo(UserViewModel userViewModel);
        Task<BaseViewModel> UpdateUserInfo(UserViewModel userViewModel);
        Task<BaseViewModel> DeleteUserInfo(int userId);
        Task<UserViewModel> GetUserInfo(int userId);
        Task<List<UserViewModel>> GetAllUsers(BaseSearchShortParams paramsObj);
        Task<BaseViewModel> UpdateUserLanguage(string languageCode);
        Task<Company> GetCurrentUserCompanyInfo();
        Task<BaseViewModel> UpdateUserPassword(int userId, string password, bool isTempPassword);
    }
}
