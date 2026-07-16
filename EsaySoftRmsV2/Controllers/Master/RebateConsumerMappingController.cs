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
    public class RebateConsumerMappingController : BaseApiController
    {
        private readonly IRebateConsumerMappingService _rebateConsumerMappingService;
        private readonly ILogger<RebateConsumerMappingController> _logger;
        public RebateConsumerMappingController(IRebateConsumerMappingService rebateConsumerMappingService, ILogger<RebateConsumerMappingController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _rebateConsumerMappingService = rebateConsumerMappingService;
            _logger = logger;
        }

        [HttpPost]
        [Route("SaveRebateConsumerMapping")]
        public async Task<IActionResult> SaveRebateConsumerMapping(List<RebateConsumerMappingViewModel> rmasterViewModels)
        {
            return Ok(await _rebateConsumerMappingService.SaveRebateConsumerMapping(rmasterViewModels));
        }

        /// <summary>
        /// Get Rebate Consumer Mapping By Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet, Route("GetRebateConsumerMappingById")]
        public async Task<IActionResult> GetRebateConsumerMappingById(int Id)
        {
            return Ok(await _rebateConsumerMappingService.GetRebateConsumerMappingById(Id));
        }

        /// <summary>
        /// Get All Rebate Consumer Mapping
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        [HttpPost, Route("GetAllRebateConsumerMapping")]
        public async Task<IActionResult> GetAllRebateConsumerMapping(BaseSearchShortParams paramsObj)
        {
            return Ok(await _rebateConsumerMappingService.GetAllRebateConsumerMapping(paramsObj));
        }

        /// <summary>
        /// Delete Rebate Consumer Mapping
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteRebateConsumerMapping")]
        public async Task<IActionResult> DeleteRebateConsumerMapping(long Id)
        {
            return Ok(await _rebateConsumerMappingService.DeleteRebateConsumerMapping(Id));
        }
    }
}
