using EsaySoft.Rms.API.DataAccessLayer.Arguments;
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
    public class BillingGroupController : BaseApiController
    {
        private readonly IBillingGroupService _billingGroupService;
        private readonly ILogger<BillingGroupController> _logger;

        public BillingGroupController(IBillingGroupService billingGroupService, ILogger<BillingGroupController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _billingGroupService = billingGroupService;
        }

        /// <summary>
        /// Get All BillingGroup
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllBillingGroup")]
        public async Task<IActionResult> GetAllBillingGroup(BaseSearchShortParams paramsObj)
        {
            return Ok(await _billingGroupService.GetAllBillingGroup(paramsObj));
        }

        /// <summary>
        /// Get BillingGroup By Id
        /// </summary>
        /// <param name="billinggroupId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetBillingGroupById")]
        public async Task<IActionResult> GetBillingGroupById(int billinggroupId)
        {
            return Ok(ApiResponse<BillingGroupViewModel>.SuccessResponse(await _billingGroupService.GetBillingGroupById(billinggroupId)));
        }

        /// <summary>
        /// Get All Billing Cycle
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllBillingCycle")]
        public async Task<IActionResult> GetAllBillingCycle()
        {
            return Ok(ApiResponse<List<BillingCycleViewModel>>.SuccessResponse(await _billingGroupService.GetAllBillingCycle()));
        }

        /// <summary>
        /// Save Billing Group
        /// </summary>
        /// <param name="billingviewmodel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveBillingGroup")]
        public async Task<IActionResult> SaveBillingGroup(BillingGroupViewModel billingviewmodel)
        {
            return Ok(await _billingGroupService.SaveBillingGroup(billingviewmodel));
        }

        /// <summary>
        /// Delete Billing Gorup record
        /// </summary>
        /// <param name="BillingGroupID"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteBillingGroup")]
        public async Task<IActionResult> DeleteBillingGroup(long BillingGroupID, int loggedInUser)
        {
            return Ok(await _billingGroupService.DeleteBillingGroup(BillingGroupID, loggedInUser));
        }
    }
}
