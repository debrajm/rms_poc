using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Text.Json;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LookupController : BaseApiController
    {
        private readonly ILogger<LookupController> _logger;
        private readonly ILookupService _lookupService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public LookupController(ILogger<LookupController> logger, ILookupService lookupService, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions,
            IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _lookupService = lookupService;
            _localizer = localizer;
        }
        /// <summary>
        /// GetByLookupCategory
        /// </summary>
        /// <param name="lookUpObject"></param>
        /// <returns></returns>
        [HttpGet, Route("GetByLookupCategory")]
        public async Task<IActionResult> GetByLookupCategory(string lookupCategory)
        {
            return Ok(ApiResponse<List<LookupViewModel>>.SuccessResponse(
                await _lookupService.GetByLookupCategory(lookupCategory)));
        }

        [HttpGet, Route("GetPrerequisiteByKey")]
        public IActionResult GetPrerequisiteByKey(string key)
        {
            LocalizedString resource = _localizer[key];
            if (resource.ResourceNotFound)
                return NotFound(ApiResponse<object?>.SuccessResponse((object?)null));

            JsonDocument result = JsonDocument.Parse(resource);
            return Ok(ApiResponse<JsonDocument>.SuccessResponse(result));
        }
    }
}
