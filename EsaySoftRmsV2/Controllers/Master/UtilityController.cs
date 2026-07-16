using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using HotChocolate.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/Utility")]
    [ApiController]
    [Authorize]
    public class UtilityController : BaseApiController
    {
        private readonly ILogger<UtilityController> _logger;
        private readonly IUtilityService _utilityService;

        public UtilityController(IUtilityService utilityService, ILogger<UtilityController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _utilityService = utilityService;
        }
        /// <summary>
        /// Get All Utility
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllUtility")]
        public async Task<IActionResult> GetAllUtility(BaseSearchShortParams paramsObj)
        {
            return Ok(await _utilityService.GetAllUtility(paramsObj));
        }

        /// <summary>
        /// Get Utility By Id
        /// </summary>
        /// <param name="utilityId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetUtilityById")]
        public async Task<IActionResult> GetUtilityById(int utilityId)
        {
            return Ok(await _utilityService.GetUtilityById(utilityId));
        }
    }
}
