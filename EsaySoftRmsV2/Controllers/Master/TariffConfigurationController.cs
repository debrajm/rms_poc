using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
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
    public class TariffConfigurationController : BaseApiController
    {
        private readonly ITariffConfigurationService _tariffConfigurationService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public TariffConfigurationController(ITariffConfigurationService tariffConfigurationService, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions,
                                                IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _tariffConfigurationService = tariffConfigurationService;
            _localizer = localizer;
        }

        #region Old Tariff Configuration Implementation
        [HttpPost]
        [Route("SaveTariffConfiguration")]
        public async Task<IActionResult> SaveTariffConfiguration(TariffConfigurationOldViewModel tariffConfigurationViewModel)
        {
            return Ok(await _tariffConfigurationService.SaveOldTariffConfiguration(tariffConfigurationViewModel));
        }

        /// <summary>
        /// Get TariffConfiguration By Id
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetTariffConfigurationById")]
        public async Task<IActionResult> GetTariffConfigurationById(int tariffCat)
        {
            return Ok(await _tariffConfigurationService.GetOldTariffConfigurationById(tariffCat));
        }
        #endregion

        #region Payment Sequence Related Methods
        /// <summary>
        /// Method for getting payment sequence by category id
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>

        [HttpGet, Route("GetPaymentSequenceByCategoryId")]
        public async Task<IActionResult> GetPaymentSequenceByCategoryId(int tariffCategoryId)
        {
            return Ok(ApiResponse<IList<PaymentPrecedenceViewModel>>.SuccessResponse(await _tariffConfigurationService.GetPaymentSequenceByCategoryId(tariffCategoryId), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Method for saving payment precedence
        /// </summary>
        /// <param name="paymentPrecedenceViewModels"></param>
        /// <returns></returns>
        [HttpPost, Route("SavePaymentPrecedence")]
        public async Task<IActionResult> SavePaymentPrecedence(List<PaymentPrecedenceViewModel> paymentPrecedenceViewModels)
        {
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(await _tariffConfigurationService.SavePaymentPrecedence(paymentPrecedenceViewModels)));
        }
        #endregion

        #region New Tariff Configuration Implementation
        [HttpPost]
        [Route("GetAllTariffConfigurations")]
        public async Task<IActionResult> GetAllTariffConfigurations(BaseSearchShortParams paramObj)
        {
            var (tariffConfigurations, totalCount) = await _tariffConfigurationService.GetAllTariffConfigurations(paramObj);
            return Ok(ApiResponse<List<TariffConfigurationListViewModel>>.SuccessResponse(tariffConfigurations, totalCount));
        }

        [HttpGet]
        [Route("GetTariffConfigurationDetailsById")]
        public async Task<IActionResult> GetTariffConfigurationDetailsById(int tariffCategoryId)
        {
            var _data = await _tariffConfigurationService.GetTariffCategoryComponentList(tariffCategoryId);
            var totalCount= _data.Count;
            return Ok(ApiResponse<List<TariffConfigurationComponentViewModel>>.SuccessResponse(_data, totalCount));
        }

        [HttpGet]
        [Route("GetPendingTariffComponentList")]
        public async Task<IActionResult> GetPendingTariffComponentList(int tariffCategoryId)
        {
            var _data = await _tariffConfigurationService.GetPendingTariffComponentList(tariffCategoryId);
            var totalCount = _data.Count;
            return Ok(ApiResponse<List<TariffConfigurationComponentViewModel>>.SuccessResponse(_data, totalCount));
        }

        [HttpPost]
        [Route("SaveTariffConfigurationV2")]
        public async Task<IActionResult> SaveTariffConfigurationV2(TariffConfigurationViewModel model)
        {
            var result = await _tariffConfigurationService.SaveTariffConfiguration(model);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }

        [HttpGet]
        [Route("GetTariffConfigurationInfoById")]
        public async Task<IActionResult> GetTariffConfigurationInfoById(long id)
        {
            var result = await _tariffConfigurationService.GetTariffConfigurationInfoById(id);
            return Ok(ApiResponse<TariffConfigurationViewModel>.SuccessResponse(result, _localizer["RetrieveSuccess"]));
        }
        #endregion

    }
}