using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SecurityDepositController : BaseApiController
    {
        private readonly ISecurityDepositService _securityDepositService;
        private readonly ILogger<SecurityDepositController> _logger;

        public SecurityDepositController(ISecurityDepositService securityDepositService, ILogger<SecurityDepositController> logger, IHttpContextAccessor httpContextAccessor,
                                        TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _securityDepositService = securityDepositService;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetSecurityDepositById")]
        public async Task<IActionResult> GetSecurityDepositById(int id)
        {
            var data = await _securityDepositService.GetSecurityDepositById(id);
            return Ok(ApiResponse<SecurityDepositViewModel>.SuccessResponse(data));
        }

        [HttpPost]
        [Route("GetSecurityDeposits")]
        public async Task<IActionResult> GetSecurityDeposits(BaseSearchShortParams searchParams)
        {
            var (data, total) = await _securityDepositService.GetSecurityDeposits(searchParams);
            return Ok(ApiResponse<List<SecurityDepositViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("SaveSecurityDeposit")]
        public async Task<IActionResult> SaveSecurityDeposit(SecurityDepositViewModel securityDepositViewModel)
        {
            var result = await _securityDepositService.SaveSecurityDeposit(securityDepositViewModel);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }

        /// <summary>
        /// Delete Tariff Category Type record
        /// </summary>
        [HttpPost, Route("DeleteSecurityDeposit")]
        public async Task<IActionResult> DeleteSecurityDeposit(int securityDepositId)
        {
            return Ok(await _securityDepositService.DeleteSecurityDeposit(securityDepositId));
        }
    }
}