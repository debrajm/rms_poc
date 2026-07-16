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
    public class ConnectionPurposeController : BaseApiController
    {
        private readonly IConnectionPurposeService _connectionPurposeService;
        private readonly ILogger<ConnectionPurposeController> _logger;

        public ConnectionPurposeController(IConnectionPurposeService connectionPurposeService, ILogger<ConnectionPurposeController> logger,
                                          IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _connectionPurposeService = connectionPurposeService;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetConnectionPurposeById")]
        public async Task<IActionResult> GetConnectionPurposeById(int id)
        {
            var data = await _connectionPurposeService.GetConsumerPurposeById(id);
            return Ok(ApiResponse<ConnectionPurposeViewModel>.SuccessResponse(data));
        }

        [HttpPost]
        [Route("GetConnectionPurposes")]
        public async Task<IActionResult> GetConnectionPurposes(DataAccessLayer.Arguments.BaseSearchShortParams searchParams)
        {
            var (data, total) = await _connectionPurposeService.GetAllConsumerPurposesAsync(searchParams);
            return Ok(ApiResponse<List<ConnectionPurposeViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("SaveConnectionPurpose")]
        public async Task<IActionResult> SaveConnectionPurpose(ConnectionPurposeViewModel connectionPurposeViewModel)
        {
            var result = await _connectionPurposeService.SaveConsumerPurposeData(connectionPurposeViewModel);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }

        [HttpPost]
        [Route("DeleteConnectionPurposeById")]
        public async Task<IActionResult> DeleteConnectionPurposeById(int id)
        {
            var result = await _connectionPurposeService.DeleteConsumerPurposeById(id);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }
    }
}