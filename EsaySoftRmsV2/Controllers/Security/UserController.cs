using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Net;

namespace EsaySoft.Rms.API.Controllers.Security
{
    [Route("api/[controller]")]
    [ApiController]

    [Authorize]
    public class UserController : BaseApiController
    {
        private readonly ILoginUserService _loginUserService;
        private readonly ILogger<UserController> _logger;
        private ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public UserController(ILoginUserService loginUserService, ILogger<UserController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions, ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _loginUserService = loginUserService;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }

        /// <summary>
        /// Save User record
        /// </summary>
        /// <param name="userViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveUser")]
        public async Task<IActionResult> SaveUserInfo(UserViewModel userViewModel)
        {
            try
            {
                return Ok(await _loginUserService.SaveUserInfo(userViewModel));
            }
            catch (Exception ex)
            {
                _logger.LogError("SaveUser", ex);
                return BadRequest(new
                {
                    Data = Enumerable.Empty<LedgerViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Update User record
        /// </summary>
        /// <param name="userViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateUser")]
        public async Task<IActionResult> UpdateUser(UserViewModel userViewModel)
        {
            try
            {
                return Ok(await _loginUserService.UpdateUserInfo(userViewModel));
            }
            catch (Exception ex)
            {
                _logger.LogError("UpdateUser", ex);
                return BadRequest(new
                {
                    Data = Enumerable.Empty<LedgerViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("GetUser")]
        public async Task<IActionResult> GetUser(int userId)
        {
            try
            {
                return Ok(await _loginUserService.GetUserInfo(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError("GetUser", ex);
                return BadRequest(new
                {
                    Data = Enumerable.Empty<LedgerViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers(BaseSearchShortParams paramsObj)
        {
            try
            {
                return Ok(await _loginUserService.GetAllUsers(paramsObj));
            }
            catch (Exception ex)
            {
                _logger.LogError("GetAllUsers", ex);
                return BadRequest(new
                {
                    Data = Enumerable.Empty<UserViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("UpdateUserLanguage")]
        public async Task<IActionResult> UpdateUserLanguage([FromBody] string languageCode)
        {
            try
            {
                return Ok(await _loginUserService.UpdateUserLanguage(languageCode));
            }
            catch (Exception ex)
            {
                _logger.LogError("UpdateUserLanguage", ex);
                return BadRequest(new
                {
                    Data = Enumerable.Empty<LedgerViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("GetCurrentUserCompanyInfo")]
        public async Task<IActionResult> GetCurrentUserCompanyInfo()
        {
            try
            {
                return Ok(await _loginUserService.GetCurrentUserCompanyInfo());
            }
            catch (Exception ex)
            {
                _logger.LogError("GetCurrentUserCompanyInfo", ex);
                return BadRequest(new
                {
                    Data = Enumerable.Empty<LedgerViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpPost("ResetUserTemporaryPassword")]
        public async Task<IActionResult> ResetUserTemporaryPassword([FromBody] int userId)
        {
            var _password = _signedInUserService.CreateRandomPassword();

            var result = await _loginUserService.UpdateUserPassword(userId, _password, true);

            if (result.StatusCode == HttpStatusCode.OK.ToString())
            {
                return Ok(new
                {
                    Data = _password,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = _localizer["PassworddResetSuccess"]         // "Password reset successfully"
                });
            }
            else
            {
                return BadRequest(new
                {
                    Data = result,
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = _localizer["FailResetPassword"]     //"Failed to reset password"
                });
            }
        }

        [HttpPost("ChangeUserPassword")]
        public async Task<IActionResult> ChangeUserPassword(LoginViewModel loginViewModel)
        {
            var _password = loginViewModel.Password;

            var result = await _loginUserService.UpdateUserPassword(_signedInUserService.CurrentUserId(), _password, false);

            if (result.StatusCode == HttpStatusCode.OK.ToString())
            {
                return Ok(new
                {
                    Data = result,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = _localizer["PassworddResetSuccess"]       
                });
            }
            else
            {
                return BadRequest(new
                {
                    Data = result,
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = _localizer["FailResetPassword"]
                });
            }
        }
    }
}
