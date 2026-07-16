using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EsaySoft.Rms.API.Controllers.Security
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly ILogger<AuthenticationController> _logger;
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService, ILogger<AuthenticationController> logger)
        {
            _logger = logger;
            _authenticationService = authenticationService;
        }

        [HttpPost, Route("ValidateLoginUser")]
        [AllowAnonymous]
        public async Task<IActionResult> ValidateLoginUser(LoginViewModel loginViewModel)
        {
            try
            {
                var response = await _authenticationService.ValidateLoginUser(loginViewModel);
                if (response.StatusCode == (int)HttpStatusCode.Unauthorized)
                    return Unauthorized(response);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = new UserViewModel(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }
    }
}
