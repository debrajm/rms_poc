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
    public class RebateTariffMappingController : BaseApiController
    {
        private readonly IRebateTariffMappingService _rebateTariffMappingService;
        private readonly ILogger<RebateTariffMappingController> _logger;
        public RebateTariffMappingController(IRebateTariffMappingService rebateTariffMappingService, ILogger<RebateTariffMappingController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _rebateTariffMappingService = rebateTariffMappingService;
            _logger = logger;
        }

        [HttpPost]
        [Route("SaveRebateTariffMapping")]
        public async Task<IActionResult> SaveRebateTariffMapping(List<RebateTariffMappingViewModel> rmasterViewModels)
        {
            return Ok(await _rebateTariffMappingService.SaveRebateTariffMapping(rmasterViewModels));
        }

        /// <summary>
        /// Get Rebate Consumer Mapping By Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet, Route("GetRebateTariffMappingById")]
        public async Task<IActionResult> GetRebateTariffMappingById(int Id)
        {
            return Ok(await _rebateTariffMappingService.GetRebateTariffMappingById(Id));
        }

        /// <summary>
        /// Get All Rebate Consumer Mapping
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        [HttpPost, Route("GetAllRebateTariffMapping")]
        public async Task<IActionResult> GetAllRebateTariffMapping(BaseSearchShortParams paramsObj)
        {
            return Ok(await _rebateTariffMappingService.GetAllRebateTariffMapping(paramsObj));
        }

        /// <summary>
        /// Delete Rebate Consumer Mapping
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteRebateTariffMapping")]
        public async Task<IActionResult> DeleteRebateTariffMapping(long Id)
        {
            return Ok(await _rebateTariffMappingService.DeleteRebateTariffMapping(Id));
        }
    }
}
