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
    public class RebateMasterController : BaseApiController
    {
        private readonly IRebateMasterService _rebateMasterService;
        private readonly ILogger<RebateMasterController> _logger;
        public RebateMasterController(IRebateMasterService rebateMasterService, ILogger<RebateMasterController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _rebateMasterService = rebateMasterService;
            _logger = logger;
        }

        /// <summary>
        /// Save Rebate Master
        /// </summary>
        /// <param name="rmasterViewModels"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveRebateMaster")]
        public async Task<IActionResult> SaveRebateMaster(List<RebateMasterViewModel> rmasterViewModels)
        {
            return Ok(await _rebateMasterService.SaveRebateMaster(rmasterViewModels));
        }

        [HttpPost]
        [Route("SaveRebate")]
        public async Task<IActionResult> SaveRebate(RebateMasterViewModel rebateViewModel)
        {
            return Ok(await _rebateMasterService.SaveRebate(rebateViewModel));
        }

        /// <summary>
        /// Get Rebate MasterId
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet, Route("GetRebateMasterId")]
        public async Task<IActionResult> GetRebateMasterId(long Id)
        {
            return Ok(await _rebateMasterService.GetRebateMasterId(Id));
        }

        /// <summary>
        /// Get All Rebate Master
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        [HttpPost, Route("GetAllRebateMaster")]
        public async Task<IActionResult> GetAllRebateMaster(BaseSearchShortParams paramsObj)
        {
            return Ok(await _rebateMasterService.GetAllRebateMaster(paramsObj));
        }

        /// <summary>
        /// Delete Rebate Master By Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteRebateMasterById")]
        public async Task<IActionResult> DeleteRebateMasterById(long Id)
        {
            return Ok(await _rebateMasterService.DeleteRebateMasterById(Id));
        }

        /// <summary>
        /// Get Rebate Master by Based On id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet, Route("GetRebateByBasedOnId")]
        public async Task<IActionResult> GetRebateByBasedOnId(int basedOnId)
        {
            return Ok(await _rebateMasterService.GetRebateByBasedOnId(basedOnId));
        }

        /// <summary>
        /// Delete Rebate Slab By SlabId and Rebate MasterId
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteRebateSlabBySlabID")]
        public async Task<IActionResult> DeleteRebateSlabBySlabID(long SlabId, long RebateMasterId)
        {
            return Ok(await _rebateMasterService.DeleteRebateSlabBySlabID(SlabId, RebateMasterId));
        }
    }
}
