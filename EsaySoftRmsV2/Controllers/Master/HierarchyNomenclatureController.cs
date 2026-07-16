using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using HotChocolate.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    /// <summary>
    /// AdminHierchyController
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HierarchyNomenclatureController : BaseApiController
    {
        private readonly IHierarchyNomenclatureService _hierarchyNomenclatureService;
        private readonly ILogger<HierarchyNomenclatureController> _logger;

        public HierarchyNomenclatureController(IHierarchyNomenclatureService hierarchyNomenclatureService, ILogger<HierarchyNomenclatureController> logger, 
                                                IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _hierarchyNomenclatureService = hierarchyNomenclatureService;
            _logger = logger;
        }

        /// <summary>
        /// Admin Hierchy record
        /// </summary>
        /// <param name="hierarchynomenclatureViewModels"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveHierarchyNomenclature")]
        public async Task<IActionResult> SaveHierarchyNomenclature(HierarchyNomenclatureViewModel hierarchynomenclatureViewModels)
        {
            return Ok(await _hierarchyNomenclatureService.SaveHierarchyNomenclature(hierarchynomenclatureViewModels));
        }

        /// <summary>
        /// Get All Hierarchy Nomenclature
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllHierarchyNomenclature")]
        public async Task<IActionResult> GetAllHierarchyNomenclature(BaseSearchShortParams paramsObj)
        {
            return Ok(await _hierarchyNomenclatureService.GetAllHierarchyNomenclature(paramsObj));
        }

        /// <summary>
        /// Get Hierarchy Nomenclature By Id
        /// </summary>
        /// <param name="GetHierarchyNomenclatureById"></param>
        /// <returns></returns>
        [HttpGet, Route("GetHierarchyNomenclatureById")]
        public async Task<IActionResult> GetHierarchyNomenclatureById(int hierarchyNomenclatureId)
        {
            return Ok(await _hierarchyNomenclatureService.GetHierarchyNomenclatureById(hierarchyNomenclatureId));
        }
        
        /// <summary>
        /// Get Parentid in Hierarchy Nomenclature
        /// </summary>
        /// <returns></returns>
        [HttpGet, Route("GetHierarchyNomenclatureParentId")]
        public async Task<IActionResult> GetHierarchyNomenclatureParentId()
        {
            return Ok(await _hierarchyNomenclatureService.GetHierarchyNomenclatureParentId());
        }

        /// <summary>
        /// Bind Type Dropdown
        /// </summary>
        /// <param name="hierarchyType"></param>
        /// <returns></returns>
        [HttpGet, Route("BindTypeDropdownWithLookupCategory")]
        public async Task<IActionResult> BindTypeDropdownWithLookupCategory(string hierarchyType)
        {
            return Ok(await _hierarchyNomenclatureService.BindTypeDropdownWithLookupCategory(hierarchyType));
        }

        /// <summary>
        /// Delete Network hierarchy Nomenclature record
        /// </summary>
        /// <param name="hierarchyID"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteHierarchyNomenclature")]
        public async Task<IActionResult> DeleteHierarchyNomenclature(int hierarchyID, int loggedInUser)
        {
            return Ok(await _hierarchyNomenclatureService.DeleteHierarchyNomenclature(hierarchyID, loggedInUser));
        }
    }
}
