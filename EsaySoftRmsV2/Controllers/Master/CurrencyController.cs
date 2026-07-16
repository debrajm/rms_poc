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
    public class CurrencyController : BaseApiController
    {
        private readonly ICurrencyService _currencyService;
        private readonly ILogger<CurrencyController> _logger;
        public CurrencyController(ICurrencyService currencyService, ILogger<CurrencyController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _currencyService = currencyService;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetAllCurrencies")]
        public async Task<IActionResult> GetAllCurrencies()
        {
            var data = await _currencyService.GetAllCurrencies();
            return Ok(ApiResponse<List<CurrencyViewModel>>.SuccessResponse(data));
        }
    }
}
