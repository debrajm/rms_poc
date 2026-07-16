using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Controllers.ReportDashboardView
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : BaseApiController
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly IDashboardService _dashboardService;
        private readonly IStringLocalizer<SharedResource> _localizer;


        public DashboardController(ILogger<DashboardController> logger, IDashboardService dashboardService, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions, 
                                    IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _dashboardService = dashboardService;
            _localizer = localizer;
        }

        /// <summary>
        /// Method for Fetch Dashboard Data
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost, Route("GetDashboardWidgetData")]
        public async Task<IActionResult> GetDashboardWidgetData(DashboardParamViewModel param)
        {
            return Ok(ApiResponse<DashboardViewModel>.SuccessResponse(await _dashboardService.GetDashboardWidgetData(param), _localizer["RetrieveSuccess"]));
        }
    }
}