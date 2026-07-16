using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Transaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace EsaySoft.Rms.API.Controllers.Transaction
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MeterDataValidationController : BaseApiController
    {
        private readonly IMeterDataValidationService _meterValidationService;
        private readonly ILogger<MeterDataValidationController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public MeterDataValidationController(IMeterDataValidationService meterValidationService, ILogger<MeterDataValidationController> logger,
            IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _meterValidationService = meterValidationService;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Get Meter Data Validation Header Data
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetMeterDataForValidation")]
        public async Task<IActionResult> GetMeterDataForValidation(int adminHierarchyId, int billingGroupId, int billingCycleId, int finyeardetailid, int finyearid)
        {
            try
            {
                return Ok(await _meterValidationService.GetMeterDataForValidation(adminHierarchyId, billingGroupId, billingCycleId, finyeardetailid, finyearid));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetMeterDataForValidation");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<MeterDataValidationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Run Meter Data Validation Process
        /// </summary>
        /// <param name="rateslabViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("RunMeterDataValidationProcess")]
        public async Task<IActionResult> RunMeterDataValidationProcess(MeterDataValidationRunViewModel validationRunViewModel)
        {
            try
            {
                var token = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(token) as JwtSecurityToken;
                var claims = jsonToken?.Claims;
                var utilityNameClaim = claims?.FirstOrDefault(c => c.Type == "utilityName")?.Value;
                return Ok(await _meterValidationService.RunMeterDataValidationProcess(validationRunViewModel,Convert.ToString(utilityNameClaim).ToUpper()));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RunMeterDataValidationProcess");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<RateSlabViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Meter Data Validation Header Data
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetMeterDataValidationList")]
        public async Task<IActionResult> GetMeterDataValidationList(int adminHierarchyId, int billingGroupId, int billingCycleId, int finyeardetailid, int finyearid, int validationStatusId)
        {
            try
            {
                return Ok(await _meterValidationService.GetMeterDataValidationList(adminHierarchyId, billingGroupId, billingCycleId, finyeardetailid, finyearid, validationStatusId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetMeterDataValidationList");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<MeterValidateDataViewMode>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Meter Data Validation Header Data
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetMeterDataValidationList")]
        public async Task<IActionResult> GetAllMeterDataValidationList(MeterValidationSearchParam searchParam)
        {
            try
            {
                return Ok(await _meterValidationService.GetMeterDataValidationList(searchParam));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetMeterDataValidationList");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<MeterValidateDataViewMode>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Run Meter Data Validation Process
        /// </summary>
        /// <param name="rateslabViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveMeterValidationData")]
        public async Task<IActionResult> SaveMeterValidationData(List<MeterValidateDataViewMode> meterValidateDatas)
        {
            try
            {
                return Ok(await _meterValidationService.SaveMeterValidationData(meterValidateDatas));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveMeterValidationData");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<MeterValidateDataViewMode>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Run Meter Data Validation Process
        /// </summary>
        /// <param name="rateslabViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ProcessPendingMeterReadingValidation")]
        public async Task<IActionResult> ProcessPendingMeterReadingValidation()
        {
            try
            {
                return Ok(await _meterValidationService.ProcessPendingMeterReadingValidation());

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProcessPendingMeterReadingValidation");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<MeterValidateDataViewMode>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }
    }
}
