using EsaySoft.Rms.API.Controllers.Imports;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MeterMasterController : BaseApiController
    {
        private readonly EsaysoftRmsContext _context;
        private readonly IMeterService _meterService;
        private readonly ILogger<MeterMasterController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ISignedInUserService _signedInUserService;

        public MeterMasterController(IMeterService meterService, ILogger<MeterMasterController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions, 
                                    IStringLocalizer<SharedResource> localizer, ISignedInUserService signedInUserService) : base(httpContextAccessor, tokenOptions)
        {
            _meterService = meterService;
            _logger = logger;
            _localizer = localizer;
            _signedInUserService = signedInUserService;
        }

        /// <summary>
        /// Upload Meter Master From CSV file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadMeterMasterFromCSV"), DisableRequestSizeLimit]
        public async Task<IActionResult> UploadMeterMasterFromCSV([FromForm] FileInputModel file)
        {
            var stream = file.UploadFile.OpenReadStream();
            var csv = new List<string[]>();
            MemoryStream ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            stream.Close();
            var outputFileString = System.Text.Encoding.UTF8.GetString(ms.ToArray());

            if (outputFileString != null)
            {
                int i = 0;
                foreach (var item in outputFileString.Split(Environment.NewLine))
                {
                    Meter objData = new Meter();

                    if (i > 0)
                    {
                        if (item != null)
                        {
                            if (item.ToString().Contains(','))
                            {
                                #region Single phase meter
                                string[] str = item.ToString().Split(',');

                                objData.Meterid = str[0];
                                objData.Meteraltid = new Guid(str[1]);
                                objData.Metersyscode = str[2];
                                objData.Metershortdesc = str[3];
                                objData.Meterlongdesc = str[4];
                                objData.Meterserialno = str[6];
                                if (str[7] != "" && str[7].ToLower() != "null")
                                    objData.Metermanufactureno = str[7];
                                if (str[8] != "")
                                    objData.Metertype = Convert.ToInt32(str[8]);
                                if (str[9] != "" && str[9].ToLower() != "null")
                                    objData.Deviceno = str[9];
                                objData.Createdby = _signedInUserService.CurrentUserName();

                                _context.Meters.Add(objData);
                                await _context.SaveChangesAsync();

                                #endregion

                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    i++;

                }
            }

            return Ok(ApiResponse<int>.SuccessResponse(1, _localizer["FileUpload"] ?? "File uploaded successfully"));
        }

        /// <summary>
        /// Get Meter By Id
        /// </summary>
        /// <param name="GetMeterById"></param>
        /// <returns></returns>
        [HttpGet, Route("GetMeterById")]
        public async Task<IActionResult> GetMeterById(string meterId)
        {
            return Ok(await _meterService.GetMeterById(meterId));
        }

        /// <summary>
        /// Get All Meter Data
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetAllMeterData")]
        public async Task<IActionResult> GetAllMeterData(BaseSearchShortParams paramsObj)
        {
            return Ok(await _meterService.GetAllMeterData(paramsObj));
        }

        /// <summary>
        /// Dump Meter Data Posting
        /// </summary>
        /// <returns></returns>

        [HttpPost, Route("DumpMeterDataPosting")]
        public async Task<IActionResult> DumpMeterDataPosting()
        {
            return Ok(await _meterService.DumpMeterDataPosting());
        }

        /// <summary>
        /// Checking Meter Import Dump
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("MeterDumpDataChecking")]
        public async Task<IActionResult> MeterDumpDataChecking()
        {
            MeterInfoValidationStatusViewModel meterInfoValidationStatus = await _meterService.MeterDumpDataChecking();
            var validationCount = await _meterService.GetMeterValidationCount();

            if (validationCount.Invalid > 0)
            {
                return Ok(ApiResponse<MeterInfoValidationStatusViewModel>.SuccessResponse(meterInfoValidationStatus,
                string.Format(_localizer["MsgInvalidRecordFound"])));
            }
            else
            {
                return Ok(ApiResponse<MeterInfoValidationStatusViewModel>.SuccessResponse(meterInfoValidationStatus,
                string.Format(_localizer["ValidateProcessMsgFormat"], CheckMasterPageCode.Meter)));
            }


        }

        /// <summary>
        /// Approval Meter Import Dump
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("MeterDumpDataApproval")]
        public async Task<IActionResult> MeterDumpDataApproval()
        {
            return Ok(ApiResponse<int>.SuccessResponse(
                await _meterService.MeterDumpDataApproval(),
                string.Format(_localizer["ApprovalProcessMsgFormat"], CheckMasterPageCode.Meter)));
        }

        /// <summary>
        /// Get All MeterBUInput data uploaded From CSV file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetAllMeterDumpData"), DisableRequestSizeLimit]
        public async Task<IActionResult> GetAllMeterDumpData(BaseSearchShortParams paramsObj)
        {
            return Ok(await _meterService.GetAllMeterDumpData(paramsObj));
        }

        /// <summary>
        /// Get Dump Meter Info By Id
        /// </summary>
        /// <param name="GetDumpMeterById"></param>
        /// <returns></returns>
        [HttpGet, Route("GetDumpMeterById")]
        public async Task<IActionResult> GetDumpMeterById(string meterId)
        {
            return Ok(await _meterService.GetDumpMeterById(meterId));
        }

        [HttpGet]
        [Route("GetMeterValidationCount")]
        public async Task<IActionResult> GetMeterValidationCount()
        {
            return Ok(ApiResponse<ValidationCount>.SuccessResponse(
                await _meterService.GetMeterValidationCount()));
        }

        [HttpPost]
        [Route("GetMeterDataFromDumpAfterUpload")]
        public async Task<IActionResult> GetMeterDataFromDumpAfterUpload(BaseSearchShortParams searchParam, int itype)
        {
            var (MeterImportDataDump, total) = await _meterService.GetMeterDataFromDumpAfterUpload(searchParam, itype);
            return Ok(ApiResponse<List<MeterImportDumpDisplayViewModel>>.SuccessResponse(MeterImportDataDump, total));
        }

        [HttpGet]
        [Route("GetUnassignedMeterByMSN")]
        public async Task<IActionResult> GetUnassignedMeterByMSN(string? msn)
        {
            var data = await _meterService.GetUnassignedMeterByMSN(msn);
            return Ok(ApiResponse<List<MeterMasterViewModel>>.SuccessResponse(data));
        }

        [HttpGet, Route("GetMeterValidationInfo")]
        public async Task<IActionResult> GetMeterValidationInfo()
        {
            var result = await _meterService.GetMeterValidationInfo();
            var response = ApiResponse<object>.SuccessResponse(result);
            return Ok(response);
        }

        [HttpPost("MeterExport")]
        public async Task<IActionResult> MeterExport(string exportType, BaseSearchShortParams paramsObj)
        {
            if (!exportType.Equals(ExportType.Excel.ToString()) && !exportType.Equals(ExportType.Csv.ToString()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = _meterService.MeterExport(exportType, paramsObj);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }
    }
}
