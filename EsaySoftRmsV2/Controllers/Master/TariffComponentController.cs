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
    public class TariffComponentController : BaseApiController
    {
        private readonly ITariffComponentService _tariffComponentService;
        private readonly ILogger<TariffComponentController> _logger;
        public TariffComponentController(ITariffComponentService tariffComponentService, ILogger<TariffComponentController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _tariffComponentService = tariffComponentService;
            _logger = logger;
        }

        /// <summary>
        /// Save Tariff Component record
        /// </summary>
        /// <param name="tariffComponentViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveTariffComponent")]
        public async Task<IActionResult> SaveTariffComponent(TariffComponentViewModel tariffComponentViewModel)
        {
            return Ok(await _tariffComponentService.SaveTariffComponent(tariffComponentViewModel));
        }

        /// <summary>
        /// Get All Tariff Component
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllTariffComponent")]
        public async Task<IActionResult> GetAllTariffComponent(BaseSearchShortParams paramsObj)
        {
            return Ok(await _tariffComponentService.GetAllTariffComponent(paramsObj));
        }

        /// <summary>
        /// Get Tariff Component By Id
        /// </summary>
        /// <param name="tariffComponentId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetTariffComponentById")]
        public async Task<IActionResult> GetTariffComponentById(long tariffComponentId)
        {
            return Ok(await _tariffComponentService.GetTariffComponentById(tariffComponentId));
        }

        /// <summary>
        /// Delete Tariff Component record
        /// </summary>
        /// <param name="tariffComponentId"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteTariffComponent")]
        public async Task<IActionResult> DeleteTariffComponent(long tariffComponentId, int loggedInUser)
        {
            return Ok(await _tariffComponentService.DeleteTariffComponent(tariffComponentId, loggedInUser));
        }
    }
}
