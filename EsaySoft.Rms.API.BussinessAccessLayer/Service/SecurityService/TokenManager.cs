using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Security;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EsaySoft.Rms.API.Service.Service.SecurityService
{
    public class TokenManager : ITokenManager
    {

        private readonly TokenOptions _tokenOptions;

        public TokenManager(TokenOptions tokenOptions)
        {
            _tokenOptions = tokenOptions;
        }

        public JwtToken GenerateJwtToken(AuthenticateUserViewModel user)
        {
           
            var accessTokenExpiration = DateTime.UtcNow.AddSeconds(_tokenOptions.AccessTokenExpiration);
            var refreshTokenExpiration = DateTime.UtcNow.AddSeconds(_tokenOptions.RefreshTokenExpiration);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenOptions.Secret));
            var securityToken = new JwtSecurityToken
            (
                issuer: _tokenOptions.Issuer,
                audience: _tokenOptions.Audience,
                claims: GetClaims(user),
                expires: accessTokenExpiration,
                notBefore: DateTime.UtcNow,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(securityToken);

            // Generate a refresh token (for simplicity, using a GUID here)
            var refreshToken = Guid.NewGuid().ToString();

            return new JwtToken
            {
                Token = accessToken,
                RefreshToken = refreshToken,
                ExpireDateTime = accessTokenExpiration,
                RefreshTokenExpireTime = refreshTokenExpiration
            };
        }

        /// <summary>
        /// Get Claims
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private IEnumerable<Claim> GetClaims(AuthenticateUserViewModel user)
        {
            var claims = new List<Claim>
            {
                new Claim("userName", user.UserName),
                new Claim("userId", user.UserId.ToString(), ClaimValueTypes.Integer32),
                new Claim("roleId", user.RoleId.ToString(), ClaimValueTypes.Integer32),
                new Claim("roleName", user.RoleName),
                new Claim("userEmail", user.Email == null ? "" : user.Email),
                new Claim("displayName", user.DisplayName),
                new Claim("companyId", user.CompanyId.Value.ToString(), ClaimValueTypes.Integer32),
                new Claim("companyName", user.CompanyName),
                new Claim("serviceId", user.ServiceId.ToString(), ClaimValueTypes.Integer32),
                new Claim("serviceName", user.ServiceName),
                new Claim("utilityId", user.UtilityId.Value.ToString(), ClaimValueTypes.Integer32),
                new Claim("utilityName", user.UtilityName),
                new Claim("isActive", user.IsActive.ToString(), ClaimValueTypes.Boolean),
                new Claim("tokenGenerationTime", DateTime.UtcNow.ToString()),
                new Claim("dateformat", user.DateFormat)
            };

            return claims;
        }
    }
}
