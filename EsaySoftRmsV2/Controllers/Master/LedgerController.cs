using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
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
    public class LedgerController : BaseApiController
    {
        private readonly ILedgerService _ledgerService;
        private readonly ILogger<LedgerController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IConfiguration _configuration;
        private readonly ISignedInUserService _signedInUserService;
        private readonly string _maxSizeStr;
        private readonly long _maxSize;
        public LedgerController(ILedgerService ledgerService, ILogger<LedgerController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions,
            IStringLocalizer<SharedResource> localizer,IConfiguration configuration, ISignedInUserService signedInUserService) : base(httpContextAccessor, tokenOptions)
        {
            _ledgerService = ledgerService;
            _logger = logger;
            _localizer = localizer;
            _configuration = configuration;
            _signedInUserService = signedInUserService;
            _maxSizeStr = _configuration["Settings:UploadFileSize"] ?? "524288000";
            _maxSize = long.TryParse(_maxSizeStr, out var result) ? result : 524288000;
        }

        /// <summary>
        /// Save Ledger record
        /// </summary>
        /// <param name="ledgerViewModels"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveLedger")]
        public async Task<IActionResult> SaveLedger(LedgerViewModel ledgerViewModels)
        {
            return Ok(await _ledgerService.SaveLedger(ledgerViewModels));
        }
        /// <summary>
        /// Get Ledger By Id
        /// </summary>
        /// <param name="GetLedgerById"></param>
        /// <returns></returns>
        [HttpGet, Route("GetLedgerById")]
        public async Task<IActionResult> GetLedgerById(int ledgerId)
        {
            return Ok(await _ledgerService.GetLedgerById(ledgerId));
        }

        [HttpGet, Route("GetLedgers")]
        public async Task<IActionResult> GetLedgers()
        {
            return Ok(ApiResponse<List<LedgerViewModel>>.SuccessResponse(
                await _ledgerService.GetLedgers(), _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("GetAllLedgerByParam")]
        public async Task<IActionResult> GetAllLedgerByParam(BaseSearchShortParams paramsObj)
        {
            var (ledgers, total) = await _ledgerService.GetAllLedgerByParam(paramsObj);
            return Ok(ApiResponse<List<LedgerViewModel>>.SuccessResponse(ledgers, total, _localizer["RetrieveSuccess"]));
        }


        /// <summary>
        /// Delete Ledger
        /// </summary>
        /// <param name="ledgerId"></param>
        /// <param name="loggedInUser"></param>
        [HttpPost, Route("DeleteLedger")]
        public async Task<IActionResult> DeleteLedger(int ledgerId, int loggedInUser)
        {
            return Ok(await _ledgerService.DeleteLedger(ledgerId, loggedInUser));
        }

        /// <summary>
        /// Upload Ledger Master From CSV file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadLedgerFromCSV"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadLedgerFromCSV([FromForm] FileInputModel file)
        {
            //return Ok(await _ledgerService.UploadLedgerCSV(file));
            if (file == null || file.UploadFile == null || file.UploadFile.Length == 0)
            {
                var errors = new List<string> { _localizer["CsvFileRequired"] ?? "CSV file is required." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
            if (file.UploadFile.Length > _maxSize) // 500MB limit
            {
                var errors = new List<string> { _localizer["FileSizeExceedsLimit"] ?? "File size exceeds 500MB limit." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
            var result = await _ledgerService.UploadLedgerCSV(file.UploadFile);
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);
        }

        /// <summary>
        /// Get All main Ledger Heads
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllLedgerHeads")]
        public async Task<IActionResult> GetAllLedgerHeads(BaseSearchShortParams paramsObj)
        {
            return Ok(await _ledgerService.GetAllLedgerHeads(paramsObj));
        }

        /// <summary>
        /// Get All Sub Ledger Heads
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllSubLedgerHeads")]
        public async Task<IActionResult> GetAllSubLedgerHeads(BaseSearchShortParams paramsObj, long? LedgerId)
        {
            return Ok(await _ledgerService.GetAllSubLedgerHeads(paramsObj, LedgerId));
        }
        public class FileInputModel
        {
            public IFormFile UploadFile { get; set; }
        }
    }
}
