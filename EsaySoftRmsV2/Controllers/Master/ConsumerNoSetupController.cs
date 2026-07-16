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
    public class ConsumerNoSetupController : BaseApiController
    {
        private readonly ILogger<RebateTariffMappingController> _logger;
        private readonly IConsumerNoSetupService _consumerNoSetupService;

        public ConsumerNoSetupController(IConsumerNoSetupService consumerNoSetupService, ILogger<RebateTariffMappingController> logger, IHttpContextAccessor httpContextAccessor,
                                        TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _consumerNoSetupService = consumerNoSetupService;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetConsumerNoSetupById")]
        public async Task<IActionResult> GetConsumerNoSetupById(int id)
        {
            var data = await _consumerNoSetupService.GetConsumerNoSetupById(id);
            return Ok(ApiResponse<ConsumerNoSetupViewModel>.SuccessResponse(data));
        }

        [HttpGet]
        [Route("GetAllConsumerNoSetups")]
        public async Task<IActionResult> GetAllConsumerNoSetups()
        {
            var data = await _consumerNoSetupService.GetAllConsumerNoSetups();
            return Ok(ApiResponse<List<ConsumerNoSetupViewModel>>.SuccessResponse(data));
        }

        [HttpGet]
        [Route("GetConsumerSetupFieldTypeList")]
        public async Task<IActionResult> GetConsumerSetupFieldTypeList()
        {
            var data = await _consumerNoSetupService.GetConsumerSetupFieldTypeList();
            return Ok(ApiResponse<List<FieldTypeInfo>>.SuccessResponse(data));
        }

        [HttpPost]
        [Route("SaveConsumerNoSetup")]
        public async Task<IActionResult> SaveConsumerNoSetup(ConsumerNoSetupViewModel model)
        {
            var result = await _consumerNoSetupService.SaveConsumerNoSetup(model);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }

        [HttpPost, Route("DeleteConsumerNoSetupFieldInfoById")]
        public async Task<IActionResult> DeleteConsumerNoSetupFieldInfoById(int id)
        {
            var result = await _consumerNoSetupService.DeleteConsumerNOSetupFieldInfoById(id);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }
    }
}
