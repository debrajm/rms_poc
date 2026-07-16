using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CalendarYearMasterController : BaseApiController
    {
        private readonly ICalendarYearMasterService _calendarYearMasterService;
        private readonly ILogger<CalendarYearMasterController> _logger;
        public CalendarYearMasterController(ICalendarYearMasterService calendarYearMasterService, ILogger<CalendarYearMasterController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _calendarYearMasterService = calendarYearMasterService;
            _logger = logger;
        }

        /// <summary>
        /// Get List of Process Types
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllCalendarYears")]
        public async Task<IActionResult> GetAllCalendarYears()
        {
            return Ok(await _calendarYearMasterService.GetCalendaryearmasters());
        }
    }
}
