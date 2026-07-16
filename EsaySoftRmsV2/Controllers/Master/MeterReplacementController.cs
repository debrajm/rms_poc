using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MeterReplacementController : BaseApiController
    {
        private readonly ILogger<BankController> _logger;
        private readonly IMeterReplacementService _meterReplacementService;

        public MeterReplacementController(IMeterReplacementService meterReplacementService, ILogger<BankController> logger, IHttpContextAccessor httpContextAccessor,
                                       TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _meterReplacementService = meterReplacementService;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetConsumerMeterInfo")]
        public async Task<IActionResult> GetConsumerMeterInfo(string consumerNo)
        {
            var data = await _meterReplacementService.GetConsumerMeterInfoByConsumerNo(consumerNo);
            return Ok(ApiResponse<ConsumerMeterDataInfoViewModel>.SuccessResponse(data));
        }

        [HttpPost]
        [Route("SaveMeterReplacementInfo")]
        public async Task<IActionResult> SaveMeterReplacementInfo(MeterReplacementViewModel model)
        {
            var data = await _meterReplacementService.SaveMeterReplacementInfo(model);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(data));
        }
    }
}
