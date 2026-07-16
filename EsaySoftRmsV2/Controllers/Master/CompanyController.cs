using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CompanyController : BaseApiController
    {
        private ICompanyService _companyService;
        private readonly ILogger<CompanyController> _logger;
        private readonly string _maxSizeStr;
        private readonly long _maxSize;
        private readonly IConfiguration _configuration;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CompanyController(ICompanyService companyService, ILogger<CompanyController> logger, IHttpContextAccessor httpContextAccessor,
                                      TokenOptions tokenOptions, IConfiguration configuration, IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _companyService = companyService;
            _logger = logger;
            _configuration = configuration;
            _maxSizeStr = _configuration["Settings:UploadFileSize"] ?? "524288000";
            _maxSize = long.TryParse(_maxSizeStr, out var result) ? result : 524288000;
            _localizer = localizer;
        }

        [HttpGet]
        [Route("GetCompanyById")]
        public async Task<IActionResult> GetCompanyById()
        {
            var data = await _companyService.GetCompanyById();
            return Ok(ApiResponse<CompanyViewModel>.SuccessResponse(data));
        }

        [HttpPost]
        [Route("SaveCompany")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveCompany([FromForm] string data, IFormFile? logoFile)
        {
            var model = JsonConvert.DeserializeObject<CompanyViewModel>(data);
            var result = await _companyService.SaveCompany(model, logoFile);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }
    }
}
