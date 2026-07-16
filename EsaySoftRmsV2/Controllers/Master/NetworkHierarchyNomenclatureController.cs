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
    public class NetworkHierarchyNomenclatureController : BaseApiController
    {
        private readonly ILogger<NetworkHierarchyNomenclatureController> _logger;
        private readonly INetworkHierarchyNomenclatureService _NetworkHierarchyNomenclatureService;

        public NetworkHierarchyNomenclatureController(INetworkHierarchyNomenclatureService NetworkHierarchyNomenclatureService, ILogger<NetworkHierarchyNomenclatureController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _NetworkHierarchyNomenclatureService = NetworkHierarchyNomenclatureService;
            _logger = logger;
        }

        [HttpPost, Route("GetAllNetworkHierarchyNomenclature")]
        public async Task<IActionResult> GetAllNetworkHierarchyNomenclature(BaseSearchShortParams paramsObj)
        {
            return Ok(await _NetworkHierarchyNomenclatureService.GetAllNetworkHierarchyNomenclature(paramsObj));
        }

        [HttpGet, Route("GetNetworkHierarchyNomenclatureById")]
        public async Task<IActionResult> GetNetworkHierarchyNomenclatureById(int networkHierarchyId)
        {
            return Ok(await _NetworkHierarchyNomenclatureService.GetNetworkHierarchyNomenclatureById(networkHierarchyId));
        }


        /// <summary>
        /// Save Network Hierarchy Nomenclature record
        /// </summary>
        /// <param name="Network Nomenclature ViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveNetworkHierarchyNomenclature")]
        public async Task<IActionResult> SaveNetworkHierarchyNomenclature(NetworkHierarcyNomenclatureViewModel NetworkHierarchyVM)
        {
            return Ok(await _NetworkHierarchyNomenclatureService.SaveNetworkHierarchyNomenclature(NetworkHierarchyVM));
        }

        /// <summary>
        /// Delete Network hierarchy Nomenclature record
        /// </summary>
        /// <param name="hierarchyID"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteNetworkHierarchyNomenclature")]
        public async Task<IActionResult> DeleteNetworkHierarchyNomenclature(int hierarchyID, int loggedInUser)
        {
            return Ok(await _NetworkHierarchyNomenclatureService.DeleteNetworkHierarchyNomenclature(hierarchyID, loggedInUser));
        }

        /// <summary>
        /// Get Parentid in Network Hierarchy Nomenclature
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetNetworkHierarchyNomenclatureParentId")]
        public async Task<IActionResult> GetNetworkHierarchyNomenclatureParentId()
        {
            return Ok(await _NetworkHierarchyNomenclatureService.GetNetworkHierarchyNomenclatureParentId());
        }
    }
}
