using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Security
{
    public interface ILoginUserRepository : IRepository<LoginUser>
    {
        Task<int> GetLastUserId();
        Task<LoginUser> GetById(int userId);
        Task<UserViewModel> GetUserById(int userId);
        Task<List<UserViewModel>> GetAllUsers(BaseSearchShortParams paramsObj);
        Task<LoginUser> GetLoginUserByUserName(string userName);
        Task<List<LoginUser>> GetLoginUsersByUserName(string userName);
        Task<LoginUser> GetLoginUserByRefreshToken(string refreshToken);
    }
}
