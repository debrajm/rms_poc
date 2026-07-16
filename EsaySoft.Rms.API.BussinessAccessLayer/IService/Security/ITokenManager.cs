using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;

namespace EsaySoft.Rms.API.Service.IService.Security
{
    public interface ITokenManager
    {
        JwtToken GenerateJwtToken(AuthenticateUserViewModel user);
    }
}
