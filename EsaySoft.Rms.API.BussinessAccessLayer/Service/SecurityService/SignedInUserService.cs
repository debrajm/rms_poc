using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EsaySoft.Rms.API.Service.Service.SecurityService
{
    public class SignedInUserService : ISignedInUserService
    {
        private int _currentUserId;
        private int _currentCompanyId;
        private string _currentUserEmail;
        private int _currentRoleId;
        private string _currentUserName;
        private string _currentUserFullName;
        private int _currentServiceId;
        private int _currentUtilityId;
        private string _currentUtilityName; 
        private string _currentDateFormat;

        private IHttpContextAccessor _httpContextAccessor { get; set; }

        private TokenOptions _tokenOptions { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="context"></param>
        public SignedInUserService(IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions)
        {
            this._httpContextAccessor = httpContextAccessor;
            this._tokenOptions = tokenOptions;
            GetToken();
        }

        /// <summary>
        /// Method to get Current Company ID
        /// </summary>
        /// <returns></returns>
        public int CurrentCompanyId()
        {
            return _currentCompanyId;
        }

        /// <summary>
        /// Method to get Current Role ID
        /// </summary>
        /// <returns></returns>
        public int CurrentRoleId()
        {
            return _currentRoleId;
        }

        /// <summary>
        /// Method to get Current Service ID
        /// </summary>
        /// <returns></returns>
        public int CurrentServiceId()
        {
            return _currentServiceId;
        }

        /// <summary>
        /// Method to get Current User Email
        /// </summary>
        /// <returns></returns>
        public string CurrentUserEmail()
        {
            return _currentUserEmail;
        }

        /// <summary>
        /// Method to get Current User Full Name
        /// </summary>
        /// <returns></returns>
        public string CurrentUserFullName()
        {
            return _currentUserFullName;
        }

        /// <summary>
        /// Method to get Current User ID
        /// </summary>
        /// <returns></returns>
        public int CurrentUserId()
        {
            return _currentUserId;
        }

        /// <summary>
        /// Method to get Current User Name
        /// </summary>
        /// <returns></returns>
        public string CurrentUserName()
        {
            return _currentUserName;
        }

        /// <summary>
        /// Method to get Current Utility ID
        /// </summary>
        /// <returns></returns>
        public int CurrentUtilityId()
        {
            return _currentUtilityId;
        }

        /// <summary>
        /// Method to get Current Utility Name
        /// </summary>
        /// <returns></returns>
        public string CurrentUtilityName()
        {
            return _currentUtilityName;
        }

        /// <summary>
        /// Get Token 
        /// </summary>
        private void GetToken()
        {
            try
            {
                var context = _httpContextAccessor.HttpContext;
                if (context != null)
                {
                    var token = Convert.ToString(context.Request?.Query["token"]) ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(token))
                        token = Convert.ToString(context.Request?.Headers["X-AUTH-TOKEN"]);
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        context.Request?.Headers.TryGetValue("Authorization", out var authorizationHeader);
                        var bearerToken = authorizationHeader.SingleOrDefault()?.Replace("Bearer ", "");
                        if (!string.IsNullOrWhiteSpace(bearerToken))
                        {
                            token = bearerToken;
                        }
                    }


                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        ValidateToken(token);
                    }
                }
            }
            catch (Exception) { throw; }
        }

        /// <summary>
        /// Get the claim from token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private ClaimsPrincipal GetPrincipal(string token)
        {
            try
            {
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwtToken = (JwtSecurityToken)tokenHandler.ReadToken(token);
                if (jwtToken == null)
                    return null;
                TokenValidationParameters parameters = new TokenValidationParameters()
                {
                    RequireExpirationTime = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenOptions.Secret))
                };
                SecurityToken securityToken;
                ClaimsPrincipal principal = tokenHandler.ValidateToken(token, parameters, out securityToken);
                return principal;
            }
            catch (Exception)
            {

                return null;
            }
        }

        /// <summary>
        /// Returns the User entity from Token
        /// </summary>
        /// <param name="token"></param>
        private void ValidateToken(string token)
        {
            ClaimsPrincipal principal = GetPrincipal(token);
            if (principal == null)
                return;

            ClaimsIdentity identity = null;
            try
            {
                identity = (ClaimsIdentity)principal.Identity;
            }
            catch (NullReferenceException)
            {
                return;
            }
            _currentCompanyId = Convert.ToInt32(identity.FindFirst("companyId")?.Value);
            _currentUserId = Convert.ToInt32(identity.FindFirst("userId")?.Value);
            _currentUserEmail = identity.FindFirst("userEmail")?.Value;
            _currentUserName = identity.FindFirst("userName")?.Value;
            _currentRoleId = Convert.ToInt32(identity.FindFirst("roleId")?.Value);
            _currentUserFullName = identity.FindFirst("displayName")?.Value;
            _currentServiceId = Convert.ToInt32(identity.FindFirst("serviceId")?.Value);
            _currentUtilityId = Convert.ToInt32(identity.FindFirst("utilityId")?.Value);
            _currentUtilityName = identity.FindFirst("utilityName")?.Value;
            _currentDateFormat = identity.FindFirst("dateformat")?.Value;
        }

        #region Generate Random String
        /// <summary>
        /// method for creating random password
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public string CreateRandomPassword(int length = 10)
        {
            string upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string lowerChars = "abcdefghijklmnopqrstuvwxyz";
            string numberChars = "0123456789";
            string specialChars = "!@#$%&*";
            string allChars = upperChars + lowerChars + numberChars + specialChars;

            Random random = new Random();
            StringBuilder password = new StringBuilder();

            // Ensure at least one character from each category
            password.Append(upperChars[random.Next(upperChars.Length)]);
            password.Append(lowerChars[random.Next(lowerChars.Length)]);
            password.Append(numberChars[random.Next(numberChars.Length)]);
            password.Append(specialChars[random.Next(specialChars.Length)]);

            // Fill the rest of the password length with random characters from all categories
            for (int i = 4; i < 10; i++)
            {
                password.Append(allChars[random.Next(allChars.Length)]);
            }

            // Shuffle the characters in the password to randomize their order
            char[] passwordArray = password.ToString().ToCharArray();
            Shuffle(passwordArray, random);

            string result = new string(passwordArray);

            return result;
        }

        /// <summary>
        /// method for shuffling the password
        /// </summary>
        /// <param name="array"></param>
        /// <param name="random"></param>
        private void Shuffle(char[] array, Random random)
        {
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                // Swap
                char temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }

        /// <summary>
        /// method for current user date format
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string CurrentDateFormat()
        {
            return _currentDateFormat;
        }

        #endregion
    }
}
