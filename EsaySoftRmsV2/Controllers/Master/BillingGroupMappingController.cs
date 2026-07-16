using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BillingGroupMappingController : BaseApiController
    {
        private readonly IBillingGroupMappingService _billingGroupMappingService;
        private readonly ILogger<BillingGroupMappingController> _logger;
        private readonly ISignedInUserService _signedInUserService;
        public BillingGroupMappingController(IBillingGroupMappingService billingGroupMappingService, ILogger<BillingGroupMappingController> logger, IHttpContextAccessor httpContextAccessor,
                                            TokenOptions tokenOptions, ISignedInUserService signedInUserService) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _billingGroupMappingService = billingGroupMappingService;
            _signedInUserService = signedInUserService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllBillingGroupMapping")]
        public async Task<IActionResult> GetAllBillingGroupMapping(BaseSearchShortParams paramsObj)
        {
            return Ok(await _billingGroupMappingService.GetAllBillingGroupMapping(paramsObj));
        }

        /// <summary>
        /// Get BillingGroupMapping By Id
        /// </summary>
        /// <param name="billinggroupId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetBillingGroupMappingById")]
        public async Task<IActionResult> GetBillingGroupMappingById(int billinggroupId)
        {
            return Ok(ApiResponse<BillingGroupMappingViewModel>.SuccessResponse(await _billingGroupMappingService.GetBillingGroupById(billinggroupId)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="billingviewmodel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveBillingGroupMapping")]
        public async Task<IActionResult> SaveBillingGroupMapping(List<BillingGroupMappingViewModel> billingviewmodel)
        {
            return Ok(await _billingGroupMappingService.SaveBillingGroupMapping(billingviewmodel));
        }

        /// <summary>
        /// Delete Billing Group Mapping
        /// </summary>
        /// <param name="BilllingGroupMappingId"></param>
        /// <returns></returns>
        [HttpPost, Route("DeleteBillingGroupMapping")]
        public async Task<IActionResult> DeleteBillingGroupMapping(int BilllingGroupMappingId)
        {
            return Ok(await _billingGroupMappingService.DeleteBillingGroupMapping(BilllingGroupMappingId, _signedInUserService.CurrentUserName()));
        }

        [HttpGet, Route("GetBillingGroupMappingByAdminHierarchyId")]
        public async Task<IActionResult> GetBillingGroupMappingByAdminHierarchyId(int adminHierarchyId)
        {
            return Ok(ApiResponse<IList<BillingGroupMappingViewModel>>.SuccessResponse(await _billingGroupMappingService.GetBillingGroupMappingByAdminHierarchyId(adminHierarchyId)));
        }
    }
}
