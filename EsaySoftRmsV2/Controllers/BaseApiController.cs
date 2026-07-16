using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EsaySoft.Rms.API.Controllers
{
    [Consumes("application/json")]
    [Produces("application/json")]
    public abstract class BaseApiController : ControllerBase
    {

        #region Initializers
        //The token
        private string _token;
        private long _currentCompanyId;
        private long _currentUserId;

        /// <summary>
        /// Set the token to call internally
        /// </summary>
        public string Token
        {
            get { return _token; }
            set { _token = value; }
        }

        /// <summary>
        /// Set the authenticated user if token is available
        /// </summary>
        public AuthenticateUserViewModel CurrentUser { get; set; }


        /// <summary>
        /// The context to be set either current or any custom
        /// </summary>
        public IHttpContextAccessor Context { get; set; }

        /// <summary>
        /// Token Options
        /// </summary>
        public TokenOptions TokenOptions { get; set; }

        #endregion

        /// <summary>
        /// The constructor to set the context
        /// </summary>
        /// <param name="context"></param>
        public BaseApiController(IHttpContextAccessor context, TokenOptions tokenOptions)
        {
            this.Context = context;
            this.TokenOptions = tokenOptions;
            Initialize();
        }

        /// <summary>
        /// To be called from constructor
        /// </summary>
        private void Initialize()
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                Context.HttpContext.Response.StatusCode = 401; //set Unauthorized code
                return;
            }

            if (Context != null && CurrentUserId == 0)
            {
                SetCurrentUserCustomer();

            }
        }

        // <summary>
        /// Get the user from token
        /// </summary>
        private void SetCurrentUserCustomer()
        {
            try
            {
                var userId = Context.HttpContext.User.Claims.Where(c => c.Type == "userId").FirstOrDefault()?.Value;
                if (userId != null)
                {
                    CurrentUserId = Convert.ToInt64(userId);
                }
                var companyId = Context.HttpContext.User.Claims.Where(c => c.Type == "companyId").FirstOrDefault()?.Value;
                if (companyId != null)
                {
                    CurrentCompanyId = Convert.ToInt64(companyId);
                }


            }
            catch (Exception)
            {
                if (Context != null && Context.HttpContext.Response != null)
                {
                    Context.HttpContext.Response.StatusCode = 403;
                }
            }
        }

        protected ClaimsPrincipal ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(this.TokenOptions.Secret); // Use the same key as in your JWT configuration

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer =this.TokenOptions.Issuer,
                    ValidAudience = this.TokenOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                }, out SecurityToken validatedToken);

                return principal;
            }
            catch
            {
                return null;
            }
        }

        protected ClaimsPrincipal GetCurrentUser()
        {
            var authHeader = Context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                return ValidateToken(token);
            }
            return null;
        }

        public long CurrentUserId
        {
            get
            {
                return _currentUserId;
            }
            set
            {
                _currentUserId = value;
            }
        }

        public long CurrentCompanyId
        {
            get
            {
                return _currentCompanyId;
            }
            set
            {
                _currentCompanyId = value;
            }
        }
    }
}
