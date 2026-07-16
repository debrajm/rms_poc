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
    public class BillingClassController : BaseApiController
    {
        private readonly ILogger<BillingClassController> _logger;
        private readonly IBillingClassService _billingClassService;

        public BillingClassController(IBillingClassService billingClassService, ILogger<BillingClassController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _billingClassService = billingClassService;
        }
        /// <summary>
        /// Save Billing Class record
        /// </summary>
        /// <param name="BillingClassViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveBillingClass")]
        public async Task<IActionResult> SaveBillingClass(BillingClassViewModel billingClassViewModel)
        {
            return Ok(await _billingClassService.SaveBillingClass(billingClassViewModel));
        }

        [HttpPost, Route("GetAllBillingClass")]
        public async Task<IActionResult> GetAllBillingClass(BaseSearchShortParams paramsObj)
        {
            return Ok(await _billingClassService.GetAllBillingClass(paramsObj));
        }

        [HttpGet, Route("GetBillingClassById")]
        public async Task<IActionResult> GetBillingClassById(int billingClassId)
        {
            return Ok(await _billingClassService.GetBillingClassById(billingClassId));
        }
    }
}
