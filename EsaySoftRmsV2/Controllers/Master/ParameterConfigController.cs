using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ParameterConfigController : BaseApiController
    {
        private readonly ILogger<ParameterConfigController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IParameterConfigService _parameterConfigService;

        public ParameterConfigController(IParameterConfigService parameterConfigService, ILogger<ParameterConfigController> logger, IHttpContextAccessor httpContextAccessor,
                                       TokenOptions tokenOptions, IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _parameterConfigService = parameterConfigService;
            _logger = logger;
            _localizer = localizer;
        }

        [HttpGet]
        [Route("GetMetadatas")]
        public async Task<IActionResult> GetMetadatas()
        {
            var data = await _parameterConfigService.GetConfigKeyMetadataAsync();
            return Ok(ApiResponse<List<ConfigKeyMetadataViewModel>>.SuccessResponse(data));
        }

        [HttpGet]
        [Route("GetConfigKeyValuesByKeyName")]
        public async Task<IActionResult> GetConfigKeyValuesByKeyName(string keyName)
        {
            var data = await _parameterConfigService.GetConfigKeyValueByKeyName(keyName);
            return Ok(ApiResponse<ConfigKeyValue>.SuccessResponse(data));
        }

        [HttpPost]
        [Route("SaveConfigKeyValues")]
        public async Task<IActionResult> SaveConfigKeyValues(List<ConfigKeyMetadataViewModel> configKeyValueSaveViewModels)
        {
            var result = await _parameterConfigService.SaveConfigKeyValuesAsync(configKeyValueSaveViewModels);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }
    }
}
