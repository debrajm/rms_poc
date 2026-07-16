using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NetworkAdminhierarchyController : BaseApiController
    {
        private readonly INetworkAdminhierarchyService _networkAdminhierarchyService;
        private readonly ILogger<NetworkAdminhierarchyController> _logger;

        public NetworkAdminhierarchyController(INetworkAdminhierarchyService networkAdminhierarchyService, ILogger<NetworkAdminhierarchyController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _networkAdminhierarchyService = networkAdminhierarchyService;
            _logger = logger;
        }

        /// <summary>
        /// Get All Network Admin Hierarchy For Consumer
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllNetworkHierarchyForConsumer")]
        public async Task<IActionResult> GetAllNetworkHierarchyForConsumer(int netadmhieid)
        {
            return Ok(await _networkAdminhierarchyService.GetAllNetworkHierarchyForConsumer(netadmhieid));
        }

        /// <summary>
        /// Get All Net work Hierarchy Data
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllNetworkHierarchyData")]
        public async Task<IActionResult> GetAllNetworkHierarchyData()
        {
            return Ok(await _networkAdminhierarchyService.GetAllNetworkHierarchyData());
        }

    }
}
