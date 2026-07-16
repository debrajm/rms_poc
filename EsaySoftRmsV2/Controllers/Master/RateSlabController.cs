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
    public class RateSlabController : BaseApiController
    {
        private readonly IRateSlabService _rateSlabService;
        private readonly ILogger<RateSlabController> _logger;
        public RateSlabController(IRateSlabService rateSlabService, ILogger<RateSlabController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _rateSlabService = rateSlabService;
            _logger = logger;
        }

        /// <summary>
        /// Save Supply Type record
        /// </summary>
        /// <param name="rateslabViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveRateSlab")]
        public async Task<IActionResult> SaveRateSlab(RateSlabViewModel rateslabViewModel)
        {
            return Ok(await _rateSlabService.SaveRateSlab(rateslabViewModel));
        }

        /// <summary>
        /// Get All Supply Type
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllRateSlab")]
        public async Task<IActionResult> GetAllRateSlab(BaseSearchShortParams paramsObj)
        {
            return Ok(await _rateSlabService.GetAllRateSlab(paramsObj));
        }

        /// <summary>
        /// Get Supply Type By Id
        /// </summary>
        /// <param name="rateslabId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetRateSlabById")]
        public async Task<IActionResult> GetRateSlabById(int rateslabId)
        {
            return Ok(await _rateSlabService.GetRateSlabById(rateslabId));
        }

        /// <summary>
        /// Delete Supply Type record
        /// </summary>
        /// <param name="rateslabId"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteRateSlab")]
        public async Task<IActionResult> DeleteRateSlab(int rateslabId, int loggedInUser)
        {
            return Ok(await _rateSlabService.DeleteRateSlab(rateslabId, loggedInUser));
        }

        [HttpPost, Route("GetAllRateSlabUntagg")]
        public async Task<IActionResult> GetAllRateSlabUntagg(BaseSearchShortParams paramsObj)
        {
            return Ok(await _rateSlabService.GetAllRateSlabUntagg(paramsObj));
        }
    }
}
