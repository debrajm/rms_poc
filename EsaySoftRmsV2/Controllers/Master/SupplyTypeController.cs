using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/SupplyType")]
    [ApiController]
    [Authorize]
    public class SupplyTypeController : BaseApiController
    {
        private readonly ILogger<SupplyTypeController> _logger;
        private readonly ISupplyTypeService _supplyTypeService;

        public SupplyTypeController(ISupplyTypeService supplyTypeService, ILogger<SupplyTypeController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _supplyTypeService = supplyTypeService;
        }

        /// <summary>
        /// Get All Supply Type
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllSupplyType")]
        public async Task<IActionResult> GetAllSupplyType()
        {
            return Ok(ApiResponse<IList<SupplyTypeViewModel>>.SuccessResponse(
                await _supplyTypeService.GetAllSupplyTypes()));
        }

        [HttpPost, Route("GetAllSupplyType")]
        public async Task<IActionResult> GetAllSupplyType(BaseSearchShortParams paramsObj)
        {
            return Ok(await _supplyTypeService.GetAllSupplyType(paramsObj));
        }

        /// <summary>
        /// Get Supply Type By Id
        /// </summary>
        /// <param name="supplyTypeId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetSupplyTypeById")]
        public async Task<IActionResult> GetDetailsSupplyTypeById(int supplyTypeId)
        {
            return Ok(await _supplyTypeService.GetDetailsSupplyTypeById(supplyTypeId));
        }

        /// <summary>
        /// Save Supply Type record
        /// </summary>
        /// <param name="SupplyTypeViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveSupplyType")]
        public async Task<IActionResult> SaveSupplyType(SupplyTypeViewModel supplyTypeVM)
        {
            return Ok(await _supplyTypeService.SaveSupplyType(supplyTypeVM));
        }

        /// <summary>
        /// Delete Supply Type record
        /// </summary>
        /// <param name="supplyTypeId"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteSupplyType")]
        public async Task<IActionResult> DeleteSupplyType(int supplyTypeId, int loggedInUser)
        {
            return Ok(await _supplyTypeService.DeleteSupplyType(supplyTypeId, loggedInUser));
        }
    }
}
