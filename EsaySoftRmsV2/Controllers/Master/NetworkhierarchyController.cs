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
    public class NetworkhierarchyController : BaseApiController
    {
        private readonly INetworkhierarchyService _networkAdminhierarchyService;
        private readonly ILogger<NetworkhierarchyController> _logger;

        public NetworkhierarchyController(INetworkhierarchyService networkAdminhierarchyService, ILogger<NetworkhierarchyController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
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

        /// <summary>
        /// Save Network Hierarchy record
        /// </summary>
        /// <param name="Network hierarchy ViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveNetworkHierarchy")]
        public async Task<IActionResult> SaveNetworkHierarchy(NetworkAdminhierarchyViewModel NetworkHierarchyVM)
        {
            return Ok(await _networkAdminhierarchyService.SaveNetworkHierarchy(NetworkHierarchyVM));
        }

        /// <summary>
        /// Delete Network hierarchy record
        /// </summary>
        /// <param name="hierarchyID"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteNetworkHierarchy")]
        public async Task<IActionResult> DeleteNetworkHierarchy(int hierarchyID, int loggedInUser)
        {
            return Ok(await _networkAdminhierarchyService.DeleteNetworkHierarchy(hierarchyID, loggedInUser));
        }

        [HttpGet, Route("GetNetworkHierarchyById")]
        public async Task<IActionResult> GetNetworkHierarchyById(int networkHierarchyId)
        {
            return Ok(await _networkAdminhierarchyService.GetNetworkHierarchyById(networkHierarchyId));
        }
    }
}
