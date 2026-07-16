using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities;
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
    public class TariffCategoryController : BaseApiController
    {
        private readonly ITariffCategoryService _tariffCategoryService;
        private readonly ILogger<TariffCategoryController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public TariffCategoryController(ITariffCategoryService tariffCategoryService, ILogger<TariffCategoryController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions,
            IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _tariffCategoryService = tariffCategoryService;
            _logger = logger;
            _localizer = localizer;
        }

        /// <summary>
        /// Save Supply Type record
        /// </summary>
        /// <param name="tariffCategoryViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveTariffCategory")]
        public async Task<IActionResult> SaveTariffCategory(TariffCategoryViewModel tariffCategoryViewModel)
        {
            return Ok(await _tariffCategoryService.SaveTariff(tariffCategoryViewModel));
        }

        /// <summary>
        /// Get All Supply Type
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllTariffCategory")]
        public async Task<IActionResult> GetAllTariffCategory(BaseSearchShortParams paramsObj)
        {
            return Ok(await _tariffCategoryService.GetAllTariffCategory(paramsObj));
        }

        /// <summary>
        /// Get Supply Type By Id
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetTariffCategoryById")]
        public async Task<IActionResult> GetTariffCategoryById(int tariffCategoryId)
        {
            return Ok(await _tariffCategoryService.GetTariffCategoryById(tariffCategoryId));
        }

        /// <summary>
        /// Delete Tariff Category Type record
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteTariffCategory")]
        public async Task<IActionResult> DeleteTariffCategory(int tariffCategoryId, int loggedInUser)
        {
            return Ok(await _tariffCategoryService.DeleteTariff(tariffCategoryId, loggedInUser));
        }

        [HttpPost("TariffCategoryExport")]
        public async Task<IActionResult> TariffCategoryExport(string exportType, BaseSearchShortParams paramsObj)
        {
            if (!exportType.Equals(ExportType.Excel.ToString()) && !exportType.Equals(ExportType.Csv.ToString()))
                return BadRequest(_localizer["InvalidExport"]);
            
            FileResponse fileResponse = await _tariffCategoryService.TariffCategoryExport(exportType, paramsObj);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        /// <summary>
        /// method to get all tariff categories without pagination and filtering
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllTariffCategories")]
        public async Task<IActionResult> GetAllTariffCategories()
        {
            return Ok(ApiResponse<IList<TariffCategoryViewModel>>.SuccessResponse(await _tariffCategoryService.GetAllTariffCategories(), _localizer["RetrieveSuccess"]));
        }

    }
}
