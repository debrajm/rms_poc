using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.Service.MasterService;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdminHierarchyController : BaseApiController
    {
        private readonly IAdminHierarchyService _adminHierarchyService;
        private readonly ILogger<AdminHierarchyController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AdminHierarchyController(IAdminHierarchyService adminHierarchyService, ILogger<AdminHierarchyController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions,
                                        IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _adminHierarchyService = adminHierarchyService;
            _logger = logger;
            _localizer = localizer;
        }

        /// <summary>
        /// Admin Hierchy record
        /// </summary>
        /// <param name="adminHierarchyViewModels"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveAdminHierarchy")]
        public async Task<IActionResult> SaveAdminHierarchy(AdminHierarchyViewModel adminhierarchyViewModels)
        {
            return Ok(await _adminHierarchyService.SaveAdminHierarchy(adminhierarchyViewModels));
        }

        /// <summary>
        /// Get Admin Hierarchy By Id
        /// </summary>
        /// <param name="GetAdminHierarchyById"></param>
        /// <returns></returns>
        [HttpGet, Route("GetAdminHierarchyById")]
        public async Task<IActionResult> GetAdminHierarchyById(int adminHierarchyId)
        {
            return Ok(await _adminHierarchyService.GetAdminHierarchyById(adminHierarchyId));
        }

        /// <summary>
        /// Get All Admin Hierarchy
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllAdminHierarchy")]
        public async Task<IActionResult> GetAllAdminHierarchy()
        {
            return Ok(await _adminHierarchyService.GetAllAdminHierarchy());
        }

        /// <summary>
        /// Delete Admin Hierarchy
        /// </summary>
        /// <param name="adminHierarchyId"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteAdminHierarchy")]
        public async Task<IActionResult> DeleteAdminHierarchy(int adminHierarchyId, int loggedInUser)
        {
            return Ok(await _adminHierarchyService.DeleteAdminHierarchy(adminHierarchyId, loggedInUser));
        }

        /// <summary>
        /// Get Admin Hierarchical Data
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet, Route("GetAdminHierarchicalData")]
        public async Task<IActionResult> GetAdminHierarchicalData(string type)
        {
            return Ok(await _adminHierarchyService.GetAdminHierarchicalData(type));
        }

        /// <summary>
        /// Get All Admin Hierarchy For Consumer
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetAllAdminHierarchyForConsumer")]
        public async Task<IActionResult> GetAllAdminHierarchyForConsumer(int admhieid)
        {
            return Ok(await _adminHierarchyService.GetAllAdminHierarchyForConsumer(admhieid));
        }

        [HttpGet, Route("GetAdminHierarchiesAsync")]
        public async Task<IActionResult> GetAdminHierarchiesAsync(int lookupType, int? parentId)
        {
            return Ok(ApiResponse<IList<AdminHierarchyViewModel>>.SuccessResponse(await _adminHierarchyService.GetAdminHierarchiesAsync(lookupType, parentId), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Get All Admin Hierarchy for current user
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetCurrentUserAllAdminHierarchy")]
        public async Task<IActionResult> GetCurrentUserAllAdminHierarchy()
        {
            return Ok(ApiResponse<IList<AdminHierarchyUserViewModel>>.SuccessResponse(await _adminHierarchyService.GetCurrentUserAllAdminHierarchy(), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Get lowest-level Adminhierarchy nodes with their parent chain
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetLowestNodeIdsForParentsAsync")]
        public async Task<IActionResult> GetLowestNodeIdsForParentsAsync(IList<int> parentAdminHierarchyIds)
        {
            return Ok(ApiResponse<IList<int>>.SuccessResponse(await _adminHierarchyService.GetLowestNodeIdsForParentsAsync(parentAdminHierarchyIds), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// method for getting admin hierarchies by nomenclature id
        /// </summary>
        /// <param name="nomenclatureId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetAdminHierarchiesByNomenclatureId")]
        public async Task<IActionResult> GetAdminHierarchiesByNomenclatureId(int nomenclatureId)
        {
            return Ok(ApiResponse<IList<AdminHierarchyViewModel>>.SuccessResponse(await _adminHierarchyService.GetAdminHierarchiesByNomenclatureId(nomenclatureId), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Method for getting lowest level admin hierarchy for current user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetCurrentUserLowestLevelAdminHierarchy")]
        public async Task<IActionResult> GetCurrentUserLowestLevelAdminHierarchy()
        {
            return Ok(ApiResponse<IList<AdminHierarchyUserViewModel>>.SuccessResponse(await _adminHierarchyService.GetCurrentUserLowestLevelAdminHierarchy(3), _localizer["RetrieveSuccess"]));
        }
        
        /// <summary>
        /// Get Admin Hierarchy based on Billing Group id
        /// </summary>
        /// <param name="processGroupId"></param>
        /// <returns></returns>
        [HttpPost, Route("GetAdminHierarchyByProcessGroupId")]
        public async Task<IActionResult> GetAdminHierarchyByProcessGroupId(int processGroupId)
        {
            var result = await _adminHierarchyService.GetAdminHierarchyByProcessGroupIdAsync(processGroupId);
            var response = ApiResponse<List<ConsumerAdminHierarchyViewModel>>.SuccessResponse(result);
            return Ok(response);
        }
    }
}
