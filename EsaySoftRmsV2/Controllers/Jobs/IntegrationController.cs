using EsaySoft.Rms.API.Controllers.Master;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Job;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Controllers.Jobs
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IntegrationController : BaseApiController
    {
        private readonly ILogger<ConsumerInfoController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IIntegrationService _integrationService;

        public IntegrationController(ILogger<ConsumerInfoController> logger, IStringLocalizer<SharedResource> localizer, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions,
                                    IIntegrationService integrationService) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _localizer = localizer;
            _integrationService = integrationService;
        }

        /// <summary>
        /// Method for getting consumer info by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        [HttpGet("GetConsumerInfoByConsumerNo/{consumerNo}")]
        public async Task<IActionResult> GetConsumerInfoByConsumerNo(string consumerNo)
        {
            return Ok(ApiResponse<ConsumerDataViewModel>.SuccessResponse(await _integrationService.GetConsumerInfoByConsumerNo(consumerNo), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Method for getting consumer address info by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        [HttpGet, Route("GetConsumerAddressByConsumerNo/{consumerNo}")]
        public async Task<IActionResult> GetConsumerAddressByConsumerNo(string consumerNo)
        {
            return Ok(ApiResponse<ConsumerAddressDataViewModel>.SuccessResponse(await _integrationService.GetConsumerAddressInfoByConsumerNo(consumerNo), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Method for getting consumer tariff info by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        [HttpGet, Route("GetConsumerTariffByConsumerNo/{consumerNo}")]
        public async Task<IActionResult> GetConsumerTariffByConsumerNo(string consumerNo)
        {
            return Ok(ApiResponse<ConsumerTariffDataViewModel>.SuccessResponse(await _integrationService.GetConsumerTariffInfoByConsumerNo(consumerNo), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Method for getting consumer due bill details by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>

        [HttpGet, Route("GetConsumerDueBillDetails/{consumerNo}")]
        public async Task<IActionResult> GetConsumerDueBillDetails(string consumerNo)
        {
            return Ok(ApiResponse<ConsumerDueBillDetailsViewModel>.SuccessResponse(await _integrationService.GetConsumerDueBillDetails(consumerNo), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Method to update consumer name correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, Route("UpdateConsumerNameCorrectionData")]
        public async Task<IActionResult> UpdateConsumerNameCorrectionData(ConsumerNameCorrectionViewModel model)
        {
            return Ok(ApiResponse<long>.SuccessResponse(await _integrationService.UpdateConsumerNameCorrectionData(model), _localizer["UpdateSuccess"]));
        }

        /// <summary>
        /// Method to update consumer address correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, Route("UpdateConsumerAddressCorrectionData")]
        public async Task<IActionResult> UpdateConsumerAddressCorrectionData(ConsumerAddressCorrectionViewModel model)
        {
            return Ok(ApiResponse<long>.SuccessResponse(await _integrationService.UpdateConsumerAddressCorrectionData(model), _localizer["UpdateSuccess"]));
        }

        /// <summary>
        /// Method to update consumer email correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, Route("UpdateConsumerEmailCorrectionData")]
        public async Task<IActionResult> UpdateConsumerEmailCorrectionData(ConsumerEmailCorrectionViewModel model)
        {
            return Ok(ApiResponse<long>.SuccessResponse(await _integrationService.UpdateConsumerEmailCorrectionData(model), _localizer["UpdateSuccess"]));
        }

        /// <summary>
        /// Method to update consumer Mobilenok  correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, Route("UpdateConsumerMobileCorrectionData")]
        public async Task<IActionResult> UpdateConsumerMobileCorrectionData(ConsumerMobileCorrectionViewModel model)
        {
            return Ok(ApiResponse<long>.SuccessResponse(await _integrationService.UpdateConsumerMobileCorrectionData(model), _localizer["UpdateSuccess"]));
        }

        /// <summary>
        /// Method for updating consumer tariff correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, Route("UpdateConsumerTariffCorrectionData")]
        public async Task<IActionResult> UpdateConsumerTariffCorrectionData(ConsumerTariffCorrectionViewModel model)
        {
            return Ok(ApiResponse<long>.SuccessResponse(await _integrationService.UpdateConsumerTariffCorrectionData(model), _localizer["UpdateSuccess"]));
        }

        /// <summary>
        /// Method for updating consumer owner correction data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, Route("UpdateConsumerOwnerCorrectionData")]
        public async Task<IActionResult> UpdateConsumerOwnerCorrectionData(ConsumerOwnerCorrectionViewModel model)
        {
            return Ok(ApiResponse<long>.SuccessResponse(await _integrationService.UpdateConsumerOwnerCorrectionData(model), _localizer["UpdateSuccess"]));
        }

        /// <summary>
        /// Method for updating consumer temporary disconnection data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, Route("UpdateConsumerTempDisconnectionData")]
        public async Task<IActionResult> UpdateConsumerTempDisconnectionData(ConsumerConnectionStatusViewModel model)
        {
            return Ok(ApiResponse<long>.SuccessResponse(await _integrationService.UpdateConsumerConnectionStatusData(model, (int)ConsumerStatusEnum.TemporarilyDisconnected), _localizer["UpdateSuccess"]));
        }

        /// <summary>
        /// Method for updating consumer Permanent disconnection data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, Route("UpdateConsumerPermDisconnectionData")]
        public async Task<IActionResult> UpdateConsumerPermDisconnectionData(ConsumerConnectionStatusViewModel model)
        {
            return Ok(ApiResponse<long>.SuccessResponse(await _integrationService.UpdateConsumerConnectionStatusData(model, (int)ConsumerStatusEnum.PermanentlyDisconnected), _localizer["UpdateSuccess"]));
        }

        /// <summary>
        /// Method for updating consumer ReConnection data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, Route("UpdateConsumerReConnectionData")]
        public async Task<IActionResult> UpdateConsumerReConnectionData(ConsumerConnectionStatusViewModel model)
        {
            return Ok(ApiResponse<long>.SuccessResponse(await _integrationService.UpdateConsumerConnectionStatusData(model, (int)ConsumerStatusEnum.Active), _localizer["UpdateSuccess"]));
        }
    }
}
