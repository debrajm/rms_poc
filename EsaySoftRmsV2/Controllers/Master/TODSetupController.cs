using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TODSetupController : BaseApiController
    {
        private readonly ITODSetupService _todSetupService;

        private readonly ILogger<TODSetupController> _logger;

        public TODSetupController(ITODSetupService todSetupService, ILogger<TODSetupController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions)
                                : base(httpContextAccessor, tokenOptions)
        {
            _todSetupService = todSetupService;
            _logger = logger;
        }

        /// <summary>
        /// Save Tod Meter Configuration
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveTODSetupData")]
        public async Task<IActionResult> SaveTODSetupData(TODSetupDataViewModel model)
        {
            var result = await _todSetupService.SaveTODSetup(model);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }
        /// <summary>
        /// Get Tod Meter Configuration By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet, Route("GetTODSetupById")]
        public async Task<IActionResult> GetTODSetupById(int id)
        {
            var data = await _todSetupService.GetTODSetupById(id);
            return Ok(ApiResponse<TODSetupViewModel>.SuccessResponse(data));
        }

        /// <summary>
        /// GetAllTodMeterConfiguration
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllTodSetupData")]
        public async Task<IActionResult> GetAllTodSetupData(BaseSearchShortParams paramsObj)
        {
            var (data, total) = await _todSetupService.GetAllTODSetup(paramsObj);
            return Ok(ApiResponse<List<TODSetupDataViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost, Route("SaveTODSetupDetail")]
        public async Task<IActionResult> SaveTODSetupDetail(TODSetupDetailViewModel model)
        {
            var result = await _todSetupService.SaveTODSetupDetail(model);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }
    }
}
