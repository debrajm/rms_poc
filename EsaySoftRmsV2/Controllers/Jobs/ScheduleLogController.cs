using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Job;
using EsaySoft.Rms.API.Service.IService.Transaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EsaySoft.Rms.API.Controllers.Jobs
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ScheduleLogController : BaseApiController
    {

        private readonly IScheduleLogService _scheduleLogService;
        private readonly ILogger<ScheduleLogController> _logger;
        private readonly ILocationWiseProcessSummaryService _locationWiseProcessSummaryService;
        public ScheduleLogController(IScheduleLogService scheduleLogService, ILogger<ScheduleLogController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions,
                                    ILocationWiseProcessSummaryService locationWiseProcessSummaryService) : base(httpContextAccessor, tokenOptions)
        {
            _scheduleLogService = scheduleLogService;
            _logger = logger;
            _locationWiseProcessSummaryService = locationWiseProcessSummaryService;
        }

        /// <summary>
        /// Save Schedule Log
        /// </summary>
        /// <param name="CustomerId"></param>
        /// <param name="ServiceId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveScheduleLog")]
        public async Task<IActionResult> SaveScheduleLog()
        {
            try
            {
                var currentUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
                return Ok(await _scheduleLogService.SaveSchedulerLog(currentUrl));

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BaseViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpGet, Route("GetUnScheduledTask")]
        public async Task<IActionResult> GetUnScheduledTask()
        {
            try
            {
                return Ok(await _scheduleLogService.GetUnScheduledTask());
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = Enumerable.Empty<ScheduleLogViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Save Schedule Log
        /// </summary>
        /// <param name="CustomerId"></param>
        /// <param name="ServiceId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateScheduleLogStatus")]
        public async Task<IActionResult> UpdateScheduleLogStatus(ScheduleLogProcessTypeViewModel logProcessTypeViewModel)
        {
            try
            {
                return Ok(await _scheduleLogService.UpdateScheduleLogStatus(logProcessTypeViewModel));

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BaseViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpPost, Route("GeneratePendingLocationWiseSummary")]
        public async Task<IActionResult> GeneratePendingLocationWiseSummary()
        {
            await _locationWiseProcessSummaryService.ExecuteCounterUpdateSummary();
            return Ok(new
            {
                Data = "Location wise process summary generation initiated successfully.",
                StatusCode = HttpStatusCode.OK,
                StatusMessage = "Success"
            });

        }
    }
}