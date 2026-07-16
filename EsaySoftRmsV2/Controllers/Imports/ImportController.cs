using CsvHelper;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Net;
using System.Text;

namespace EsaySoft.Rms.API.Controllers.Imports
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ImportController : BaseApiController
    {
        private readonly IManualMeterReadingService _manualMeterReadingService;
        private readonly EsaysoftRmsContext _context, _context1;
        private readonly IConfiguration _configuration;
        private readonly IImportService _importSevice;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ISignedInUserService _signedInUserService;
        private readonly string _maxSizeStr;
        private readonly long _maxSize;
        private readonly ILogger<ImportController> _logger;
        private readonly IImportConsumerService _importConsumerService;
        private readonly IImportMeterReadingService _importMeterReadingService;
        private readonly IImportMeterService _importMeterService;
        private readonly IImportPaymentCollectionService _importPaymentCollectionService;
        private readonly ILocationService _locationService;
        private readonly IMeterReadingService _meterReadingService;
        private readonly INetworkhierarchyService _networkhierarchyService;
        private readonly IAdminHierarchyService _adminHierarchyService;

        public ImportController(EsaysoftRmsContext context, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions, ILogger<ImportController> logger,
            IManualMeterReadingService manualMeterReadingService, IConfiguration configuration, IImportService importService, IStringLocalizer<SharedResource> localizer,
            ISignedInUserService signedInUserService, IImportConsumerService importConsumerService, IImportMeterReadingService importMeterReadingService, IImportMeterService importMeterService,
            IImportPaymentCollectionService importPaymentCollectionService, ILocationService locationService, IMeterReadingService meterReadingService, INetworkhierarchyService networkhierarchyService,
            IAdminHierarchyService adminHierarchyService) : base(httpContextAccessor, tokenOptions)
        {
            _context = _context1 = context;
            _manualMeterReadingService = manualMeterReadingService;
            _configuration = configuration;
            _importSevice = importService;
            _localizer = localizer;
            _signedInUserService = signedInUserService;
            _maxSizeStr = _configuration["Settings:UploadFileSize"] ?? "524288000";
            _maxSize = long.TryParse(_maxSizeStr, out var result) ? result : 524288000;
            _logger = logger;
            _importConsumerService = importConsumerService;
            _importMeterReadingService = importMeterReadingService;
            _importMeterService = importMeterService;
            _importPaymentCollectionService = importPaymentCollectionService;
            _locationService = locationService;
            _meterReadingService = meterReadingService;
            _networkhierarchyService = networkhierarchyService;
            _adminHierarchyService = adminHierarchyService;
        }

        /// <summary>
        /// Upload Single Phase CSV File
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadFileSinglePhaseCSV"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        //[HasPermission(Permissions.StudentMiscStatus.Create)]
        public async Task<IActionResult> UploadFileSinglePhaseCSV([FromForm] FileInputModel file)
        {
            try
            {
                var stream = file.UploadFile.OpenReadStream();
                var csv = new List<string[]>();
                MemoryStream ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                stream.Close();
                var outputFileString = System.Text.Encoding.UTF8.GetString(ms.ToArray());

                int i = 0;
                foreach (var item in outputFileString.Split(Environment.NewLine))
                {
                    Meterreadingsinglephase objData = new Meterreadingsinglephase();

                    if (i > 0)
                    {
                        if (item != null)
                        {
                            if (item.ToString().Contains(','))
                            {
                                #region Single phase meter
                                string[] str = item.ToString().Split(',');
                                //msn,ts,pf,kwhimp,kwhimp1,kwhimp2,kwhimp3,kwhimp4,kwhimp5,kwhimp6,kwhimp7,kwhimp8,kvahimp,kvahimp1,kvahimp2,kvahimp3,kvahimp4,kvahimp5,kvahimp6,kvahimp7,kvahimp8,
                                //mdkwimp,mdkwimpts,mdkvaimp,mdkvaimpts,pwrondur,kwhexp,kvahexp,mdkwexp,mdkwexpts,mdkvaexp,mdkvaexpts,phase
                                objData.Meterserialno = str[0];
                                objData.Ts = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc);

                                objData.Pf = Convert.ToDecimal(str[2]);
                                if (str[3] != "" && str[3].ToLower() != "null")
                                    objData.Kwhimp = Convert.ToDecimal(str[3]);
                                if (str[4] != "" && str[4].ToLower() != "null")
                                    objData.Kwhimp1 = Convert.ToDecimal(str[4]);
                                if (str[5] != "" && str[5].ToLower() != "null")
                                    objData.Kwhimp2 = Convert.ToDecimal(str[5]);
                                if (str[6] != "" && str[6].ToLower() != "null")
                                    objData.Kwhimp3 = Convert.ToDecimal(str[6]);
                                if (str[7] != "" && str[7].ToLower() != "null")
                                    objData.Kwhimp4 = Convert.ToDecimal(str[7]);
                                if (str[8] != "" && str[8].ToLower() != "null")
                                    objData.Kwhimp5 = Convert.ToDecimal(str[8]);
                                if (str[9] != "" && str[9].ToLower() != "null")
                                    objData.Kwhimp6 = Convert.ToDecimal(str[9]);
                                if (str[10] != "" && str[10].ToLower() != "null")
                                    objData.Kwhimp7 = Convert.ToDecimal(str[10]);
                                if (str[11] != "" && str[11].ToLower() != "null")
                                    objData.Kwhimp8 = Convert.ToDecimal(str[11]);
                                if (str[12] != "" && str[12].ToLower() != "null")
                                    objData.Kvahimp = Convert.ToDecimal(str[12]);
                                if (str[13] != "" && str[13].ToLower() != "null")
                                    objData.Kvahimp1 = Convert.ToDecimal(str[13]);
                                if (str[14] != "" && str[14].ToLower() != "null")
                                    objData.Kvahimp2 = Convert.ToDecimal(str[14]);
                                if (str[15] != "" && str[15].ToLower() != "null")
                                    objData.Kvahimp3 = Convert.ToDecimal(str[15]);
                                if (str[16] != "" && str[16].ToLower() != "null")
                                    objData.Kvahimp4 = Convert.ToDecimal(str[16]);
                                if (str[17] != "" && str[17].ToLower() != "null")
                                    objData.Kvahimp5 = Convert.ToDecimal(str[17]);
                                if (str[18] != "" && str[18].ToLower() != "null")
                                    objData.Kvahimp6 = Convert.ToDecimal(str[18]);
                                if (str[19] != "" && str[19].ToLower() != "null")
                                    objData.Kvahimp7 = Convert.ToDecimal(str[19]);
                                if (str[20] != "" && str[20].ToLower() != "null")
                                    objData.Kvahimp8 = Convert.ToDecimal(str[20]);
                                if (str[21] != "" && str[21].ToLower() != "null")
                                    objData.Mdkwimp = Convert.ToDecimal(str[21]);
                                if (str[22] != "" && str[22] != "0" && str[22].ToLower() != "null")
                                    objData.Mdkwimpts = DateTime.SpecifyKind(Convert.ToDateTime(str[22]), DateTimeKind.Utc);
                                if (str[23] != "" && str[23].ToLower() != "null")
                                    objData.Mdkvaimp = Convert.ToDecimal(str[23]);
                                if (str[24] != "" && str[24] != "0" && str[24].ToLower() != "null")
                                    objData.Mdkvaimpts = DateTime.SpecifyKind(Convert.ToDateTime(str[24]), DateTimeKind.Utc);
                                if (str[25] != "" && str[25].ToLower() != "null")
                                    objData.Pwrondur = Convert.ToInt32(str[25]);
                                if (str[26] != "" && str[26].ToLower() != "null")
                                    objData.Kwhexp = Convert.ToDecimal(str[26]);
                                if (str[27] != "" && str[27].ToLower() != "null")
                                    objData.Kvahexp = Convert.ToDecimal(str[27]);
                                if (str[28] != "" && str[28].ToLower() != "null")
                                    objData.Mdkwexp = Convert.ToDecimal(str[28]);
                                if (str[29] != "" && str[29] != "0" && str[29].ToLower() != "null")
                                    objData.Mdkwexpts = DateTime.SpecifyKind(Convert.ToDateTime(str[29]), DateTimeKind.Utc);
                                if (str[30] != "" && str[30].ToLower() != "null")
                                    objData.Mdkvaexp = Convert.ToDecimal(str[30]);
                                if (str[31] != "" && str[31] != "0" && str[31].ToLower() != "null")
                                    objData.Mdkvaexpts = DateTime.SpecifyKind(Convert.ToDateTime(str[31]), DateTimeKind.Utc);
                                if (str[32] != "" && str[32].ToLower() != "null")
                                    objData.Phase = Convert.ToInt32(str[32]);

                                _context.Meterreadingsinglephases.Add(objData);
                                await _context.SaveChangesAsync();

                                #endregion

                                #region Save in Meter Reading Data

                                // Fetch consumer data by meter id
                                var conDtls = await (from c in _context.Consumers
                                                     where c.Meterid == str[0]
                                                     select new { c.Initialmeterunits, c.Consumerid }).FirstOrDefaultAsync();

                                Meterreading meterReading = new();
                                // insert meter reading table
                                meterReading.Meterid = str[0];
                                meterReading.Meterreadingmonth = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc).Month; // get year month
                                meterReading.Meterreadingyear = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc).Year; //// get year year
                                int iFinyrid = _context.FinancialYears.Where(a => a.Startdate >= DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc) && a.Enddate <= DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc)).Select(s => s.Id).FirstOrDefault();
                                int iFinyrdtlid = _context.FinancialYearDetails.Where(a => a.Finyearid == iFinyrid && a.Startdate >= DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc) && a.Enddate <= DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc)).Select(s => s.Id).FirstOrDefault();

                                if (conDtls != null)
                                    meterReading.Meterpastreading = conDtls.Initialmeterunits;
                                if (str[3] != "" && str[3].ToLower() != "null")
                                {
                                    meterReading.Metercurrreading = Convert.ToDecimal(str[3]);
                                    if (conDtls != null)
                                        meterReading.Meterconsumeunits = Convert.ToDecimal(str[3]) - conDtls.Initialmeterunits;
                                }
                                meterReading.Meterpastreadingdate = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc).AddDays(-30);
                                meterReading.Metercurrentreadingddate = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc);
                                meterReading.Meterreadingprocessdate = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc);
                                //meterReading.Kwhvalueactualpwr = null;
                                //meterReading.Kvahvalueapparentpwr = null;
                                meterReading.Powerfactorrefvalue = Convert.ToDecimal(str[2]);
                                if (str[32] != "" && str[32].ToLower() != "null")
                                    meterReading.Meterphasetype = Convert.ToInt32(str[32]);
                                meterReading.Createdby = _signedInUserService.CurrentUserName();
                                meterReading.IsActive = true;
                                if (str[21] != "" && str[21].ToLower() != "null")
                                    meterReading.Mdkw = Convert.ToDecimal(str[21]);
                                if (str[22] != "" && str[22] != "0" && str[22].ToLower() != "null")
                                    meterReading.Mdkwts = DateTime.SpecifyKind(Convert.ToDateTime(str[22]), DateTimeKind.Utc);
                                if (str[23] != "" && str[23].ToLower() != "null")
                                    meterReading.Mdkva = Convert.ToDecimal(str[23]);
                                if (str[24] != "" && str[24] != "0" && str[24].ToLower() != "null")
                                    meterReading.Mdkvats = DateTime.SpecifyKind(Convert.ToDateTime(str[24]), DateTimeKind.Utc);
                                if (str[25] != "" && str[25].ToLower() != "null")
                                    meterReading.Pwrondur = Convert.ToInt32(str[25]);
                                meterReading.Status = "OK";
                                meterReading.Validationstatus = 0;
                                meterReading.IsAccept = false;
                                meterReading.IsModification = false;
                                meterReading.IsAssessment = false;
                                meterReading.ValidationDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                meterReading.Servicetype = "ELECTRICITY";

                                if (str[4] != "" && str[4].ToLower() != "null")
                                    meterReading.Kwhimp1 = Convert.ToDecimal(str[4]);
                                if (str[5] != "" && str[5].ToLower() != "null")
                                    meterReading.Kwhimp2 = Convert.ToDecimal(str[5]);
                                if (str[6] != "" && str[6].ToLower() != "null")
                                    meterReading.Kwhimp3 = Convert.ToDecimal(str[6]);
                                if (str[7] != "" && str[7].ToLower() != "null")
                                    meterReading.Kwhimp4 = Convert.ToDecimal(str[7]);
                                if (str[8] != "" && str[8].ToLower() != "null")
                                    meterReading.Kwhimp5 = Convert.ToDecimal(str[8]);
                                if (str[9] != "" && str[9].ToLower() != "null")
                                    meterReading.Kwhimp6 = Convert.ToDecimal(str[9]);
                                if (str[10] != "" && str[10].ToLower() != "null")
                                    meterReading.Kwhimp7 = Convert.ToDecimal(str[10]);
                                if (str[11] != "" && str[11].ToLower() != "null")
                                    meterReading.Kwhimp8 = Convert.ToDecimal(str[11]);

                                if (str[12] != "" && str[12].ToLower() != "null")
                                    meterReading.Kvahimp = Convert.ToDecimal(str[12]);
                                if (str[13] != "" && str[13].ToLower() != "null")
                                    meterReading.Kvahimp1 = Convert.ToDecimal(str[13]);
                                if (str[14] != "" && str[14].ToLower() != "null")
                                    meterReading.Kvahimp2 = Convert.ToDecimal(str[14]);
                                if (str[15] != "" && str[15].ToLower() != "null")
                                    meterReading.Kvahimp3 = Convert.ToDecimal(str[15]);
                                if (str[16] != "" && str[16].ToLower() != "null")
                                    meterReading.Kvahimp4 = Convert.ToDecimal(str[16]);
                                if (str[17] != "" && str[17].ToLower() != "null")
                                    meterReading.Kvahimp5 = Convert.ToDecimal(str[17]);
                                if (str[18] != "" && str[18].ToLower() != "null")
                                    meterReading.Kvahimp6 = Convert.ToDecimal(str[18]);
                                if (str[19] != "" && str[19].ToLower() != "null")
                                    meterReading.Kvahimp7 = Convert.ToDecimal(str[19]);
                                if (str[20] != "" && str[20].ToLower() != "null")
                                    meterReading.Kvahimp8 = Convert.ToDecimal(str[20]);
                                if (str[2] != "" && str[2].ToLower() != "null")
                                    meterReading.pf = Convert.ToDecimal(str[2]);

                                meterReading.Finyearid = iFinyrid;
                                meterReading.Finyeardetailid = iFinyrdtlid;

                                _context.Meterreadings.Add(meterReading);
                                await _context.SaveChangesAsync();
                                #endregion

                                #region Consumer Table update


                                var parsrDtls = _context1.Consumers.Where(mdp => mdp.Consumerid == conDtls.Consumerid).FirstOrDefault();

                                //update ispicked flag, parserstatus;
                                _context1.Entry(parsrDtls).State = EntityState.Modified;
                                _context1.Entry(parsrDtls).Property(x => x.Consumerid).IsModified = false;
                                parsrDtls.Initialmeterunits = Convert.ToDecimal(str[3]);
                                parsrDtls.IsActive = true;
                                //update consumer table
                                _context1.SaveChanges();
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

                return Ok(new
                {
                    Data = 1,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = "Error",
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Upload GAS CSV File
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadFileGasCSV"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        //[HasPermission(Permissions.StudentMiscStatus.Create)]
        public async Task<IActionResult> UploadFileGasCSV([FromForm] FileInputModel file)
        {
            // to be handle by fluid model validation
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
            var result = await _importMeterReadingService.UploadMeterReadingFileAsync(file.UploadFile);
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);
        }

        /// <summary>
        /// Upload Meter Master From CSV file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadMeterMasterFromCSV"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        //[HasPermission(Permissions.StudentMiscStatus.Create)]
        public async Task<IActionResult> UploadMeterMasterFromCSV([FromForm] FileInputModel file)
        {
            try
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
                                    objData.IsActive = true;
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
                return Ok(new
                {
                    Data = 1,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = Enumerable.Empty<Meter>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpPost]
        [RequestSizeLimit(524_288_000)] // 500MB
        [RequestFormLimits(MultipartBodyLengthLimit = 500_000_000)]
        [Route("UploadConsumerBulkPaymentFromCSV"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadConsumerBulkPaymentFromCSV([FromForm] FileInputModel file)
        {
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
            var result = await _importSevice.UploadFileAsync(file.UploadFile, FileCategory.PaymentCollection.ToString());
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);
        }

        /// <summary>
        /// Upload MeterBUInput From CSV file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadMeterBUInputFromCSVOld"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMeterBUInputFromCSVOld([FromForm] FileInputModel file)
        {
            try
            {
                var stream = file.UploadFile.OpenReadStream();
                var csv = new List<string[]>();
                MemoryStream ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                stream.Close();
                var outputFileString = System.Text.Encoding.UTF8.GetString(ms.ToArray());
                string utilityType = _signedInUserService.CurrentUtilityName();
                if (outputFileString != null)
                {
                    int i = 0;
                    var meterList = _context.Meterimportdumps.Select(o => new { o.Msn, o.Isvalidate, o.Isapprove, o.Isprocess, o.Id }).ToList();

                    foreach (var item in outputFileString.Split(Environment.NewLine))
                    {
                        Meterimportdump objData = new Meterimportdump();

                        if (i > 0)
                        {
                            if (item != null || item != "")
                            {
                                if (item.ToString().Contains(','))
                                {
                                    #region meterbuinputs
                                    int iExistData = 0;

                                    if (utilityType == "Gas")
                                    {
                                        string[] str = item.ToString().Split(',');
                                        if (meterList != null)
                                        {
                                            iExistData = meterList.Where(o => o.Isvalidate == true && o.Isapprove == true && o.Isprocess != 2 && o.Msn == str[0]).Count();
                                        }
                                        if (iExistData == 0)
                                        {
                                            if (str[0] != "" && str[0].ToLower() != "null")
                                                objData.Msn = str[0];
                                            if (str[1] != "" && str[1].ToLower() != "null")
                                                objData.Makeofmeter = str[1];
                                            objData.Utilitytype = utilityType;
                                            objData.Isvalidate = false;
                                            objData.Isapprove = false;
                                            objData.Isprocess = (int)ProcessFlowType.Upload;
                                            objData.IsActive = true;
                                            objData.CreatedOn = DateTime.UtcNow;
                                            objData.Phase = null;
                                            objData.Type = null;

                                            if (str[2] != "" && str[2].ToLower() != "null")
                                                objData.Accuracyclass = Convert.ToDecimal(str[2]);
                                            if (str[3] != "" && str[3].ToLower() != "null")
                                                objData.Displaydigit = Convert.ToInt64(str[3]);
                                            objData.Currentrating = null;
                                            if (str[4] != "" && str[4].ToLower() != "null")
                                                objData.Protocol = str[4];
                                            objData.Ib = null;
                                            objData.Imax = null;
                                            if (str[5] != "" && str[5].ToLower() != "null")
                                                objData.Volume = str[5];
                                            if (str[6] != "" && str[6].ToLower() != "null")
                                                objData.Qmin = str[6];
                                            if (str[7] != "" && str[7].ToLower() != "null")
                                                objData.Qt = str[7];
                                            if (str[8] != "" && str[8].ToLower() != "null")
                                                objData.Qmax = str[8];
                                            if (str[9] != "" && str[9].ToLower() != "null")
                                                objData.Pmax = str[9];
                                            if (str[10] != "" && str[10].ToLower() != "null")
                                                objData.Communicationtype = str[10];
                                            if (str[11] != "" && str[11].ToLower() != "null")
                                                objData.Status = str[11];

                                            if (meterList != null && meterList.Where(o => o.Msn == str[0] && o.Isvalidate == false).Count() > 0)
                                            {
                                                long cid = meterList.Where(o => o.Msn == str[0] && o.Isvalidate == false).Select(p => p.Id).FirstOrDefault();
                                                objData.Id = cid;
                                                _context.Meterimportdumps.Update(objData);
                                            }
                                            else
                                                _context.Meterimportdumps.Add(objData);
                                            await _context.SaveChangesAsync();
                                        }
                                    }
                                    else if (utilityType == "Energy")
                                    {
                                        string[] str = item.ToString().Split(',');
                                        if (meterList != null)
                                        {
                                            iExistData = meterList.Where(o => o.Msn == str[0]).Count();
                                        }
                                        if (iExistData == 0)
                                        {
                                            if (str[0] != "" && str[0].ToLower() != "null")
                                                objData.Msn = str[0];
                                            if (str[1] != "" && str[1].ToLower() != "null")
                                                objData.Makeofmeter = str[1];
                                            objData.Utilitytype = utilityType;
                                            objData.Isvalidate = false;
                                            objData.Isapprove = false;
                                            objData.Isprocess = (int)ProcessFlowType.Upload;
                                            objData.IsActive = true;
                                            objData.CreatedOn = DateTime.UtcNow;

                                            if (str[2] != "" && str[2].ToLower() != "null")
                                                objData.Phase = str[2];
                                            if (str[3] != "" && str[3].ToLower() != "null")
                                                objData.Type = str[3];
                                            if (str[4] != "" && str[4].ToLower() != "null")
                                                objData.Accuracyclass = Convert.ToDecimal(str[4]);
                                            if (str[5] != "" && str[5].ToLower() != "null")
                                                objData.Displaydigit = Convert.ToInt64(str[5]);
                                            if (str[6] != "" && str[6].ToLower() != "null")
                                                objData.Currentrating = str[6];
                                            if (str[7] != "" && str[7].ToLower() != "null")
                                                objData.Protocol = str[7];
                                            if (str[8] != "" && str[8].ToLower() != "null")
                                                objData.Ib = str[8];
                                            if (str[9] != "" && str[9].ToLower() != "null")
                                                objData.Imax = str[9];
                                            objData.Volume = null;
                                            objData.Qmin = null;
                                            objData.Qt = null;
                                            objData.Qmax = null;
                                            objData.Pmax = null;
                                            if (str[10] != "" && str[10].ToLower() != "null")
                                                objData.Communicationtype = str[10];
                                            if (str[11] != "" && str[11].ToLower() != "null")
                                                objData.Status = str[11];

                                            if (meterList != null && meterList.Where(o => o.Msn == str[0] && o.Isvalidate == false).Count() > 0)
                                            {
                                                long cid = meterList.Where(o => o.Msn == str[0] && o.Isvalidate == false).Select(p => p.Id).FirstOrDefault();
                                                objData.Id = cid;
                                                _context.Meterimportdumps.Update(objData);
                                            }
                                            else
                                                _context.Meterimportdumps.Add(objData);
                                            await _context.SaveChangesAsync();
                                        }
                                    }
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
                return Ok(new
                {
                    Data = 1,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = _localizer["FileUpload"]
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = Enumerable.Empty<Meter>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Upload MeterBUInput From CSV file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [RequestSizeLimit(524_288_000)] // 500MB
        [RequestFormLimits(MultipartBodyLengthLimit = 500_000_000)]
        [Route("UploadMeterBUInputFromCSV"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMeterBUInputFromCSV([FromForm] FileInputModel file)
        {
            // to be handle by fluid model validation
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
            var result = await _importSevice.UploadFileAsync(file.UploadFile, FileCategory.MeterData.ToString());
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);
        }

        [HttpPost, Route("PostMeterDataFromCSV")]
        public async Task<IActionResult> PostMeterDataFromCSV()
        {
            var result = await _importMeterService.ImportMeterMasterDataAsync();
            if (result.Success)
                return Ok(ApiResponse<string>.SuccessResponse(null, result.Message));
            else
            {
                var errors = new List<string> { _localizer["CsvFileRequired"] ?? "CSV file is required." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
        }

        [HttpPost]
        [RequestSizeLimit(524_288_000)] // 500MB
        [RequestFormLimits(MultipartBodyLengthLimit = 500_000_000)]
        [Route("UploadConsumerImportDumpFromCSV"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadConsumerImportDumpFromCSV([FromForm] FileInputModel file)
        {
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
            var result = await _importSevice.UploadFileAsync(file.UploadFile, FileCategory.ConsumerData.ToString());
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);
        }

        [HttpPost, Route("PostConsumerDataFromCSV")]
        public async Task<IActionResult> PostConsumerDataFromCSV()
        {
            var result = await _importConsumerService.ImportConsumerMasterDataAsync();
            if (result.Success)
                return Ok(ApiResponse<string>.SuccessResponse(null, result.Message));
            else
            {
                var errors = new List<string> { _localizer["CsvFileRequired"] ?? "CSV file is required." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
        }

        [HttpPost]
        [Route("InsertMeterReadingData2")]
        public async Task<IActionResult> InsertMeterReadingData2(PostMeterReading consumptionMeterreading)
        {
            if (consumptionMeterreading == null || consumptionMeterreading.Postmtrreadings == null || !consumptionMeterreading.Postmtrreadings.Any())
                return Ok(_localizer["NotFound"] ?? "Record(s) not found.");

            if (consumptionMeterreading.Postmtrreadings == null || consumptionMeterreading.Postmtrreadings.Count == 0)
                return Ok(_localizer["CorruptedData"] ?? "No valid data after deserialization");

            // Write records into CSV
            await using var ms = new MemoryStream();
            await using (var writer = new StreamWriter(ms, Encoding.UTF8, leaveOpen: true))
            await using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                await csv.WriteRecordsAsync(consumptionMeterreading.Postmtrreadings);
            }

            // Reset memory stream for reading
            ms.Position = 0;

            // Build file
            string csvFileName = $"MeterReading_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";
            IFormFile formFile = new FormFile(ms, 0, ms.Length, "file", csvFileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "text/csv"
            };

            //string utilitytype = _signedInUserService.CurrentUtilityName().ToUpper();
            var result = await _importMeterReadingService.UploadMeterReadingFileAsync(formFile);
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);

        }

        [HttpGet, Route("GetMeterDataCounter")]
        public async Task<IActionResult> GetMeterDataCounter(string profile)
        {
            var result = await _manualMeterReadingService.GetMeterDataCounter(profile);
            var model = new
            {
                MaxId = result?.MaxId ?? default(long),
                Limit = result?.Limit ?? 10000
            };

            var response = ApiResponse<object>.SuccessResponse(model);
            return Ok(response);
        }

        [HttpPost, Route("PostPaymentCollectionDataFromCSV")]
        public async Task<IActionResult> PostPaymentCollectionDataFromCSV()
        {
            var result = await _importPaymentCollectionService.ImportPaymentCollectionDataAsync();
            if (result.Success)
                return Ok(ApiResponse<string>.SuccessResponse(null, result.Message));
            else
            {
                var errors = new List<string> { _localizer["CsvFileRequired"] ?? "CSV file is required." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
        }

        [HttpPost]
        [Route("UploadLocationFromCsv")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadLocationFromCsv(IFormFile file)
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

            var result = await _locationService.UploadLocationFromCsv(file);
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);
        }

        [HttpPost, Route("GetLocations")]
        public async Task<IActionResult> GetLocations(BaseSearchShortParams searchParam)
        {
            var (list, total) = await _locationService.GetLocations(searchParam);
            return Ok(ApiResponse<List<LocationViewModel>>.SuccessResponse(list, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("UpdateLocation")]
        public async Task<IActionResult> UpdateLocation(LocationViewModel requestBody)
        {
            return Ok(await _locationService.UpdateLocation(requestBody));
        }

        [HttpPost]
        [Route("InsertMeterReadingData")]
        public async Task<IActionResult> InsertMeterReadingData([FromBody] List<TransTConsumptionMonthlyModel> consumptionMeterreading)
        {
            if (consumptionMeterreading == null || consumptionMeterreading.Count <= 0)
                return BadRequest(_localizer["NotFound"] ?? "Record(s) not found.");

            var result = await _meterReadingService.SaveMeterReadingsAsync(consumptionMeterreading);
            var response = ApiResponse<TransTConsumptionMonthlyModelResult>.SuccessResponse(result, result.Message);
            return Ok(response);
        }

        [HttpPost]
        [Route("UploadNetworkConfigurationFromCSV"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadNetworkConfigurationFromCSV([FromForm] FileInputModel file)
        {

            // to be handle by fluid model validation
            if (file == null || file.UploadFile.Length == 0)
            {
                var errors = new List<string> { _localizer["CsvFileRequired"] ?? "CSV file is required." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
            if (file.UploadFile.Length > _maxSize) // 500MB limit
            {
                var errors = new List<string> { _localizer["FileSizeExceedsLimit"] ?? "File size exceeds 500MB limit." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }

            var result = await _networkhierarchyService.UploadNetworkConfigurationFromCSV(file.UploadFile);
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);
        }

        [HttpPost]
        [Route("UploadOfficeConfigurationFromCSV"), DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadOfficeConfigurationFromCSV([FromForm] FileInputModel file)
        {

            // to be handle by fluid model validation
            if (file == null || file.UploadFile.Length == 0)
            {
                var errors = new List<string> { _localizer["CsvFileRequired"] ?? "CSV file is required." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
            if (file.UploadFile.Length > _maxSize) // 500MB limit
            {
                var errors = new List<string> { _localizer["FileSizeExceedsLimit"] ?? "File size exceeds 500MB limit." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }

            var result = await _adminHierarchyService.UploadOfficeConfigurationFromCSV(file.UploadFile);
            var response = ApiResponse<string>.SuccessResponse(null, result.Message);
            return Ok(response);
        }
    }

    public class FileInputModel
    {
        public IFormFile UploadFile { get; set; }
    }
}
