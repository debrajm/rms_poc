using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Service.IService.Security
{
    public interface IAuthenticationService
    {
        Task<ApiResponse<AuthenticateUserViewModel>> ValidateLoginUser(LoginViewModel loginViewModel);

        Task<UserRole> GetUserRole();
        Task<JwtToken> RefreshToken(string refreshToken);
    }
}
