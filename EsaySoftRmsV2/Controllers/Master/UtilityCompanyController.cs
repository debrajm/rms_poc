using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UtilityCompanyController : BaseApiController
    {
        private readonly ILogger<BankController> _logger;
        private IUtilityCompanyService _utilityCompanyService;

        public UtilityCompanyController(IUtilityCompanyService utilityCompanyService, ILogger<BankController> logger, IHttpContextAccessor httpContextAccessor,
                                       TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _utilityCompanyService = utilityCompanyService;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetUtilityCompany")]
        public async Task<IActionResult> GetUtilityCompany()
        {
            var data = await _utilityCompanyService.GetAllUtilityCompany();
            return Ok(ApiResponse<List<UtilityCompanyViewModel>>.SuccessResponse(data));
        }

        [HttpPost]
        [Route("SaveUtilityCompany")]
        public async Task<IActionResult> SaveUtilityCompany(UtilityCompanyViewModel utilityCompanyViewModel)
        {
            var result = await _utilityCompanyService.SaveUtilityCompanyInfo(utilityCompanyViewModel);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }
    }
}
