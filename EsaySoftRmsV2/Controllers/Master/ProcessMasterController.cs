using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProcessMasterController : BaseApiController
    {
        private readonly IProcessMasterService _processMasterService;
        private readonly ILogger<ProcessMasterController> _logger;
        public ProcessMasterController(IProcessMasterService processMasterService, ILogger<ProcessMasterController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _processMasterService = processMasterService;
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Div"></param>
        /// <param name="SubDiv"></param>
        /// <returns></returns>
        [HttpGet, Route("GetBillingGroupDivisionWise")]
        public async Task<IActionResult> GetBillingGroupDivisionWise(int adminHierarchyId, int parentAdminHierarchyId, int processtypeid)
        {
            return Ok(await _processMasterService.GetBillingGroupDivisionWise(adminHierarchyId, parentAdminHierarchyId, processtypeid));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        [HttpPost, Route("GetAllProcessMaster")]
        public async Task<IActionResult> GetAllProcessMaster(BaseSearchShortParams paramsObj)
        {
            return Ok(await _processMasterService.GetAllProcessMaster(paramsObj));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ProcessId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetProcessMasterById")]
        public async Task<IActionResult> GetProcessMasterById(long ProcessId)
        {
            return Ok(await _processMasterService.GetProcessMasterById(ProcessId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="processMasterviewmodel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveProcessMaster")]
        public async Task<IActionResult> SaveProcessMaster(List<ProcessMasterViewModel> processMasterviewmodel)
        {
            return Ok(await _processMasterService.SaveProcessMaster(processMasterviewmodel));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="processparam"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateProcessMaster")]
        public async Task<IActionResult> UpdateProcessMaster(UpdateProcessArguments processparam)
        {
            return Ok(await _processMasterService.UpdateProcessMaster(processparam));
        }

        [HttpPost]
        [Route("GetAllProcessSettingDataWithDetail")]

        public async Task<IActionResult> GetAllProcessSettingDataWithDetail(ProcessArguments paramsObj)
        {
            return Ok(await _processMasterService.GetAllProcessSettingDataWithDetail(paramsObj));
        }

        [HttpGet]
        [Route("GetAllProcessSummaryMonthWise")]
        public async Task<IActionResult> GetAllProcessSummaryMonthWise(int imonth, int iyear)
        {
            return Ok(await _processMasterService.GetAllProcessSummaryMonthWise(imonth, iyear));
        }

        [HttpGet]
        [Route("GetAllProcessDetailMonthWise")]
        public async Task<IActionResult> GetAllProcessDetailMonthWise(DateTime processdt)
        {
            return Ok(await _processMasterService.GetAllProcessDetailMonthWise(processdt));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="processparam"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateProcessTask")]
        public async Task<IActionResult> UpdateProcessTask(UpdateProcessTask processparam)
        {
            return Ok(await _processMasterService.UpdateProcessTask(processparam));
        }

        /// <summary>
        /// Get List of Process Types
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllProcessTypes")]
        public async Task<IActionResult> GetAllProcessTypes()
        {
            return Ok(await _processMasterService.GetAllProcesstypes());
        }

        [HttpGet, Route("GetJobStatus")]
        public async Task<IActionResult> GetJobStatus(DateTime fromDate, DateTime toDate, int billingGroupId)
        {
            if (fromDate == default || toDate == default)
                return BadRequest(ApiResponse<object>.ErrorResponse("From date and to date are required.", null, (int)HttpStatusCode.BadRequest));

            if (fromDate > toDate)
                return BadRequest(ApiResponse<object>.ErrorResponse("From date cannot be greater than to date.", null, (int)HttpStatusCode.BadRequest));

            return Ok(await _processMasterService.GetJobStatus(fromDate, toDate, billingGroupId));
        }
    }
}
