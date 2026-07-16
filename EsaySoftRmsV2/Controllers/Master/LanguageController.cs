using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LanguageController : BaseApiController
    {
        private readonly ILanguageService _languageService;
        private readonly ILogger<LanguageController> _logger;

        public LanguageController(ILanguageService languageService, ILogger<LanguageController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _languageService = languageService;
            _logger = logger;
        }

        /// <summary>
        /// Get All Language
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllLanguage")]
        public async Task<IActionResult> GetAllLanguage()
        {
            return Ok(await _languageService.GetAllLanguagesAsync());
        }

    }
}