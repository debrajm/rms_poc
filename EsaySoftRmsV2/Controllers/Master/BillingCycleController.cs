using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BillingCycleController : BaseApiController
    {
        private readonly ILogger<BillingCycleController> _logger;
        private readonly IBillingCycleService _billingCycleService;

        public BillingCycleController(IBillingCycleService billingCycleService, ILogger<BillingCycleController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _billingCycleService = billingCycleService;
        }

        [HttpGet, Route("GetBillingCycleById")]
        public async Task<IActionResult> GetBillingCycleById(long billingCycleId)
        {
            return Ok(await _billingCycleService.GetBillingCycleById(billingCycleId));
        }

        [HttpPost, Route("GetAllBillingCycles")]
        public async Task<IActionResult> GetAllBillingCycles(BaseSearchShortParams paramsObj)
        {
            return Ok(await _billingCycleService.GetAllBillingCycles(paramsObj));
        }

        /// <summary>
        /// Save Billing Cycle record
        /// </summary>
        /// <param name="BillingCycleViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveBillingCycle")]
        public async Task<IActionResult> SaveBillingCycle(BillingCycleVM billingCycleViewModel)
        {
            return Ok(await _billingCycleService.SaveBillingCycle(billingCycleViewModel));
        }

        /// <summary>
        /// Delete Billing Cycle record
        /// </summary>
        /// <param name="BillingCycleID"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteBillingCycle")]
        public async Task<IActionResult> DeleteBillingCycle(long BillingCycleID, int loggedInUser)
        {
            return Ok(await _billingCycleService.DeleteBillingCycle(BillingCycleID, loggedInUser));
        }
    }
}
