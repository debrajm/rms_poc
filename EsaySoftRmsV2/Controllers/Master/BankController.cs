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
    public class BankController : BaseApiController
    {
        private IBankService _bankService;
        private readonly ILogger<BankController> _logger;
        private readonly string _maxSizeStr;
        private readonly long _maxSize;
        private readonly IConfiguration _configuration;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public BankController(IBankService bankService, ILogger<BankController> logger, IHttpContextAccessor httpContextAccessor,
                                      TokenOptions tokenOptions, IConfiguration configuration, IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _bankService = bankService;
            _logger = logger;
            _configuration = configuration;
            _maxSizeStr = _configuration["Settings:UploadFileSize"] ?? "524288000";
            _maxSize = long.TryParse(_maxSizeStr, out var result) ? result : 524288000;
            _localizer = localizer;
        }

        [HttpGet]
        [Route("GetBankById")]
        public async Task<IActionResult> GetBankById(int id)
        {
            var data = await _bankService.GetBankDataById(id);
            return Ok(ApiResponse<BankViewModel>.SuccessResponse(data));
        }

        [HttpPost]
        [Route("GetBanks")]
        public async Task<IActionResult> GetBanks(BaseSearchShortParams searchParams)
        {
            var (data, total) = await _bankService.GetAllBanksAsync(searchParams);
            return Ok(ApiResponse<List<BankViewModel>>.SuccessResponse(data, total));
        }

        [HttpPost]
        [Route("SaveBank")]
        public async Task<IActionResult> SaveBank(BankViewModel bankViewModel)
        {
            var result = await _bankService.SaveBankData(bankViewModel);
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(result));
        }

        [HttpPost]
        [Route("UploadBankMasterFromCsv")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadBankMasterFromCsv(IFormFile file)
        {
            // to be handle by fluid model validation
            if (file == null || file.Length == 0)
            {
                var errors = new List<string> { _localizer["CsvFileRequired"] ?? "CSV file is required." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
            if (file.Length > _maxSize) // 500MB limit
            {
                var errors = new List<string> { _localizer["FileSizeExceedsLimit"] ?? "File size exceeds 500MB limit." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
            var result = await _bankService.UploadBankMasterFromCsv(file);
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);
        }
        [HttpPost, Route("DeleteBank")]
        public async Task<IActionResult> DeleteBank(int bankId)
        {
            return Ok(await _bankService.DeleteBankById(bankId));
        }



    }
}
