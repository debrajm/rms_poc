using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.ReportDashboardView
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ConsumerDashboardController : BaseApiController
    {
        private readonly ILogger<ConsumerDashboardController> _logger;
        private readonly IConsumerDashboardService _consumerDashboardService;

        public ConsumerDashboardController(ILogger<ConsumerDashboardController> logger, IConsumerDashboardService consumerDashboardService,
                                            IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _consumerDashboardService = consumerDashboardService;
        }

        [HttpPost]
        [Route("GetConsumer360Data")]
        public async Task<IActionResult> GetConsumer360Data(Consumer360SearchParam request)
        {
            var (data, total) = await _consumerDashboardService.GetConsumer360Data(request);
            return Ok(ApiResponse<List<Consumer360ViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("GetConsumer360BillingDetails")]
        public async Task<IActionResult> GetConsumer360BillingDetails(Consumer360SearchParam param)
        {
            var (data, total) = await _consumerDashboardService.GetConsumer360BillingDetails(param);
            return Ok(ApiResponse<List<Consumer360BillingViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("GetConsumer360CollectionDetails")]
        public async Task<IActionResult> GetConsumer360CollectionDetails(Consumer360SearchParam param)
        {
            var (data, total) = await _consumerDashboardService.GetConsumer360CollectionDetails(param);
            return Ok(ApiResponse<List<Consumer360PaymentViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("GetConsumer360BillRevisionDetails")]
        public async Task<IActionResult> GetConsumer360BillRevisionDetails(Consumer360SearchParam param)
        {
            var (data, total) = await _consumerDashboardService.GetConsumer360BillingDetails(param);
            return Ok(ApiResponse<List<Consumer360BillingViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("GetConsumer360MeterChangeData")]
        public async Task<IActionResult> GetConsumer360MeterChangeData(Consumer360SearchParam searchParam)
        {
            var (data, total) = await _consumerDashboardService.GetConsumer360MeterChangeData(searchParam);
            return Ok(ApiResponse<List<Consumer360MeterChangeViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("GetConsumer360MeterDetailData")]
        public async Task<IActionResult> GetConsumer360MeterDetailData(Consumer360SearchParam searchParam)
        {
            var (data, total) = await _consumerDashboardService.GetConsumer360MeterDetailData(searchParam);
            return Ok(ApiResponse<List<Consumer360MeterDetailViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("GetConsumer360ConsumerChangeData")]
        public async Task<IActionResult> GetConsumer360ConsumerChangeData(Consumer360SearchParam searchParam)
        {
            var (data, total) = await _consumerDashboardService.GetConsumer360ConsumerChangeData(searchParam);
            return Ok(ApiResponse<List<Consumer360ConsumerChangeViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("GetConsumer360TariffDetails")]
        public async Task<IActionResult> GetConsumer360TariffDetails(Consumer360SearchParam searchParam)
        {
            var (data, total) = await _consumerDashboardService.GetConsumer360TariffDetails(searchParam);
            return Ok(ApiResponse<List<Consumer360ConsumerSupplyViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("GetConsumerConnectionHistoryDetails")]
        public async Task<IActionResult> GetConsumerConnectionHistoryDetails(Consumer360SearchParam searchParam)
        {
            var (data, total) = await _consumerDashboardService.GetConsumerConnectionHistoryDetails(searchParam);
            return Ok(ApiResponse<List<Consumer360ConnectionHistoryViewModel>>.SuccessResponse(data, total));
        }
    }
}
