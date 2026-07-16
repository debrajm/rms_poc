using System.Net;
using System.Reflection;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.RequestModel;
using EsaySoft.Rms.API.Service.IService.BackgroundService;
using EsaySoft.Rms.API.Service.IService.Billing;
using EsaySoft.Rms.API.Service.IService.Job;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using EsaySoft.Rms.API.Utilities.VoucherGeneration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Controllers.Transaction
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GenerateBillController : BaseApiController
    {
        private readonly ILogger<GenerateBillController> _logger;
        private readonly IVoucherGeneration _voucherGeneration;
        private readonly IBillingEngine _billingEngine;
        private List<BillComponentDetails> billComponentDetails;
        private readonly IConsumerBillService _consumerBillService;
        private readonly IBillingGroupService _billingGroupService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IWebHostEnvironment _env;
        protected readonly ISignedInUserService _signedInUserService;
        private readonly IGasBillGeneration _gasBillGeneration;
        private readonly IProcessReadingService _queue;
        private readonly IScheduleJobService _scheduleJobService;
        private readonly IConfiguration _configuration;
        private readonly IFileProcessService _fileProcessService;

        public GenerateBillController(ILogger<GenerateBillController> logger, IVoucherGeneration voucherGeneration, IBillingEngine billingEngine,
                                        IConsumerBillService consumerBillService, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions, ISignedInUserService signedInUserService,
                                        IBillingGroupService billingGroupService, IStringLocalizer<SharedResource> localizer, IWebHostEnvironment env, IGasBillGeneration gasBillGeneration,
                                        IProcessReadingService queue, IScheduleJobService scheduleJobService, IConfiguration configuration, IFileProcessService fileProcessService) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _voucherGeneration = voucherGeneration;
            _billingEngine = billingEngine;
            _consumerBillService = consumerBillService;
            _billingGroupService = billingGroupService;
            _localizer = localizer;
            _env = env;
            _signedInUserService = signedInUserService;
            _gasBillGeneration = gasBillGeneration;
            _queue = queue;
            _scheduleJobService = scheduleJobService;
            _configuration = configuration;
            _fileProcessService = fileProcessService;
        }

        /// <summary>
        /// Save Supply Type record
        /// </summary>
        /// <param name="billGenerationViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GenerateConsumerBill")]
        public async Task<IActionResult> GenerateConsumerBill(int billYear, int billMonth, int adminHierarchyId, int billingGroupId, CancellationToken cancellationToken = default)
        {
            if (billYear != 0 && billMonth != 0 && adminHierarchyId != 0 && billingGroupId != 0)
            {
                string utilityType = _signedInUserService.CurrentUtilityName();
                // Bill generation process
                if (utilityType.ToUpper() == ServiceType.GAS.ToString())
                {
                    var result = await _billingEngine.BillGenerationAsync(billYear, billMonth, adminHierarchyId, billingGroupId, cancellationToken);

                    if (result.Success)
                        return Ok(ApiResponse<string>.SuccessResponse(null, result.Message));
                    else
                    {
                        var errors = new List<string> { !string.IsNullOrEmpty(result.Message) ? result.Message : (_localizer["GenerateBillFailure"] ?? "Bill generation Failed.") };
                        return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
                    }
                }
                else
                {   // For ENERGY Bill Generation
                    //await Task.Run(() => _billingEngine.BillGeneration(billYear, billMonth, divisionId, subDivisionId, billingGroupId, cancellationToken));

                    //if (result.Success)
                    //    return Ok(ApiResponse<string>.SuccessResponse(null, result.Message));
                    //else
                    //{
                    //    var errors = new List<string> { _localizer["GenerateBillFailure"] ?? "Bill generation Failed." };
                    //    return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
                    //}
                    return StatusCode((int)HttpStatusCode.NotImplemented, ApiResponse<string>.ErrorResponse(null, new List<string> { "ENERGY bill generation not implemented." }));
                }
            }
            else
            {
                var errors = new List<string> { _localizer["NotFound"] ?? "Record(s) not found." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
        }

        /// <summary>
        /// Save Supply Type record
        /// </summary>
        /// <param name="billGenerationViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GenerateScheduleConsumerBill")]
        public async Task<IActionResult> GenerateScheduleConsumerBill(BillGenerationScheduleParam billGenerationSchedulerParam, CancellationToken cancellationToken = default)
        {
            try
            {
                if (billGenerationSchedulerParam.FinYearId != 0 && billGenerationSchedulerParam.billMonthId != 0
                    && billGenerationSchedulerParam.adminHierarchyId != 0 && billGenerationSchedulerParam.billingGroupId != 0)
                {
                    //Bill Generation process;
                    await Task.Run(() => _billingEngine.BillGenerationAsync(billGenerationSchedulerParam.FinYearId ?? 0,
                                                                            billGenerationSchedulerParam.billMonthId ?? 0,
                                                                            billGenerationSchedulerParam.adminHierarchyId,
                                                                            billGenerationSchedulerParam.billingGroupId,
                                                                            cancellationToken));
                    // Bill Validation process
                    await Task.Run(() => _billingEngine.ConsumerBillValidation(billGenerationSchedulerParam.FinYearId ?? 0,
                                                                               billGenerationSchedulerParam.billMonthId ?? 0,
                                                                               billGenerationSchedulerParam.adminHierarchyId,
                                                                               billGenerationSchedulerParam.billingGroupId,
                                                                               _env.ContentRootPath));
                    return Ok(new
                    {
                        Data = "Successfully bill generate",
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = HttpStatusCode.OK.ToString()
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GenerateScheduleConsumerBill");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Consumer list for bill generation by params
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        [HttpPost, Route("GetConsumerForBillGenerateByParams")]
        public async Task<IActionResult> GetConsumerForBillGenerateByParams(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            try
            {
                var billingConsumer = await _consumerBillService.GetConsumerForBillGenerateByParams(billGenerationScheduleParam);

                if (billingConsumer == null || billingConsumer.Count == 0)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }

                return Ok(new
                {
                    Data = billingConsumer,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetConsumerForBillGenerateByParams");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Consumer list for generated bill by params
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        [HttpPost, Route("GetConsumerForGeneratedBillByParams")]
        public async Task<IActionResult> GetConsumerForGeneratedBillByParams(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            try
            {
                var billedConsumer = await _consumerBillService.GetConsumerForGeneratedBillByParams(billGenerationScheduleParam);

                if (billedConsumer == null || billedConsumer.Count == 0)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }

                return Ok(new
                {
                    Data = billedConsumer,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetConsumerForGeneratedBillByParams");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Consumer Bill Validation by Params
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        [HttpPost, Route("ConsumerBillValidationByParams")]
        public async Task<IActionResult> ConsumerBillValidationByParams(int meterReadingYear, int meterReadingMonth, int adminHierarchyId, int billingGroupId)
        {
            try
            {
                if (meterReadingYear != 0 && meterReadingMonth != 0 && adminHierarchyId != 0 && billingGroupId != 0)
                {
                    //BillingEngine billingEngine = new BillingEngine();
                    await Task.Run(() => _billingEngine.ConsumerBillValidation(meterReadingYear, meterReadingMonth, adminHierarchyId, billingGroupId, _env.ContentRootPath));

                    return Ok(new
                    {
                        Data = "Successfully bill validated",
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = string.Format(_localizer["ValidateMsgFormat"], CheckMasterPageCode.Bill)                   //HttpStatusCode.OK.ToString()
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ConsumerBillValidationByParams");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        //***************Bill Cancellation & Reversal ***************
        [HttpPost, Route("CancellationGeneratedBillByBillId")]
        public async Task<IActionResult> CancellationGeneratedBillByBillId(int refId, int cancelReasonId, string? cancelReason, string? cancelOtherReason)
        {
            try
            {
                return Ok(await _consumerBillService.CancellationGeneratedBillByBillId(refId, cancelReasonId, cancelReason, cancelOtherReason));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CancellationGeneratedBillByBillId");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        //***************Bill Cancellation & Reversal By Bill Group ***************
        [HttpPost, Route("CancellationGeneratedBillByBillGroupID")]
        public async Task<IActionResult> CancellationGeneratedBillByBillGroupID(int[] refId, int cancelReasonId, string? cancelReason, string? cancelOtherReason)
        {
            try
            {
                string message = "";
                if (refId != null && refId.Count() > 0)
                {
                    foreach (var item in refId)
                    {
                        //message += "Bill No: " + item + "  Status : ";
                        await _consumerBillService.CancellationGeneratedBillByBillId(item, cancelReasonId, cancelReason, cancelOtherReason);
                        //if(response!= null)
                        //{
                        //    message += response.StatusMessage;
                        //}
                        //message += "\n";
                    }
                    return Ok(new
                    {
                        Data = "",
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = _localizer["AllBillCancel"],
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Data = "",
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = _localizer["ActiveBillNotFound"],   // "Active Bill not found",
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CancellationGeneratedBillByBillGroupID");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }


        [HttpPost, Route("BulkBillCancellationSearch")]
        public async Task<IActionResult> BulkBillCancellationSearch([FromBody] BulkBillCancellationSearchRequest request)
        {
            try
            {
                var consumerBillDetail = await _consumerBillService.BulkBillCancellationSearch(request.BillGroupId, request.FinYearId, request.FinYearDetailId,
                    request.AdminHierarchyIds, request.SupplyType, request.TarrifCode);

                if (consumerBillDetail == null)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }


                return Ok(new
                {
                    Data = consumerBillDetail,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BulkBillCancellationSearch");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Consumer Bill By RefId
        /// </summary>
        /// <param name="refId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetConsumerBillByRefId")]
        public async Task<IActionResult> GetConsumerBillByRefId(int refId)
        {
            try
            {
                string utilityName = _signedInUserService.CurrentUtilityName();
                var consumerBillDetail = await _consumerBillService.GetConsumerBillByRefId(refId, utilityName);

                if (consumerBillDetail == null)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }


                return Ok(new
                {
                    Data = consumerBillDetail,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetConsumerBillByRefId");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Get All Consumer Bill
        /// </summary>
        /// <param name="refId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetAllConsumerBill")]
        public async Task<IActionResult> GetAllConsumerBill()
        {
            try
            {
                var allConsumerBillDetail = await _consumerBillService.GetAllConsumerBill();

                if (allConsumerBillDetail == null || allConsumerBillDetail.Count == 0)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
                string filePath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);

                #region [Print Bill in TEXT file]
                StreamWriter sw = new StreamWriter(filePath + @"\ViewAllBill.txt");
                long cRefId = 0;
                int iCnt = 0;
                foreach (var item in allConsumerBillDetail)
                {
                    if (item.Billno != cRefId)
                    {
                        sw.WriteLine($"Bill No: {allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.Billno).FirstOrDefault()}");
                        string yearMonth = allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.Yearmonth).FirstOrDefault();
                        string year = yearMonth.Substring(0, 4);
                        string month = new DateTime(Convert.ToInt32(yearMonth.Substring(0, 3)), Convert.ToInt32(yearMonth.Substring(4)), 1).ToString("MMM").ToUpper();
                        //sw.WriteLine($"Bill Date: {allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.Createddate).FirstOrDefault():dd/MM/yy}");
                        sw.WriteLine($"Bill Date: {10}-{month}-{year}");
                        sw.WriteLine($"Billing Month: {month}-{year}");
                        sw.WriteLine($"Consumer Number: {allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.Consumernumber).FirstOrDefault()}");
                        sw.WriteLine($"Consumer Name: {allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.Consumername).FirstOrDefault()}");
                        sw.WriteLine($"Tariff Category: {allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.Tariffcategorydesc).FirstOrDefault()}");

                        sw.WriteLine("----------------------------------------------------------------------");
                        sw.WriteLine($"{item.Tariffcomponentlongdesc} : {item.Totalprice}");
                        iCnt = 0;
                    }
                    else
                    {
                        sw.WriteLine($"{item.Tariffcomponentlongdesc} : {item.Totalprice}");
                    }

                    //sw.WriteLine($"{Environment.NewLine}Hello, {name}, on {currentDate:d} at {currentDate:t}!");
                    //Write a second line of text
                    //Console.WriteLine("Text file created and saved successfully!");
                    iCnt++;
                    if (iCnt == allConsumerBillDetail.Where(t => t.Billno == item.Billno).Count())
                    {
                        sw.WriteLine($"Total Amount: {item.Totalbillamount}");
                        sw.WriteLine("=======================================================================");
                    }
                    cRefId = item.Billno;
                }

                //Close the file
                sw.Close();

                var net = new WebClient();
                var data = net.DownloadData(filePath + @"\ViewAllBill.txt");
                var content = new MemoryStream(data);
                var contentType = "text/plain";
                var fileName = "ViewAllBill.txt";

                return File(content, contentType, fileName);
                #endregion [Print Bill in TEXT file]

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetConsumerBillByRefId");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Get All Consumer Bill
        /// </summary>
        /// <param name="refId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetAllConsumerBillByBillId")]
        public async Task<IActionResult> GetAllConsumerBillByBillId(int billId)
        {
            var result = await _consumerBillService.GetAllConsumerBillByBillId(billId, _env.ContentRootPath);
            return Ok(ApiResponse<string>.SuccessResponse(result,
              _localizer["GenerateBillSuccess"] ?? "Bill generated Successfully"));
        }

        [HttpGet("GetBillByBillId")]
        public async Task<IActionResult> GetBillByBillId(int billId)
        {
            var result = await _consumerBillService.GetBillByBillId(billId);

            if (!result.Success)
                return BadRequest(new { message = result.ErrorMessage });

            if (result.FileBytes is null || result.FileBytes.Length == 0)
                return NotFound(new { message = "File is empty or not found." });

            var fileName = string.IsNullOrWhiteSpace(result.FileName)
                ? $"bill_{billId}.pdf"
                : result.FileName;

            return File(result.FileBytes, "application/pdf");
        }

        [HttpGet, Route("DownloadBillByBillId")]
        public async Task<IActionResult> DownloadBillByBillId(int billId)
        {
            var result = await _consumerBillService.GetBillByBillId(billId);

            if (!result.Success)
                return BadRequest(new { message = result.ErrorMessage });

            if (result.FileBytes is null || result.FileBytes.Length == 0)
                return NotFound(new { message = "File is empty or not found." });

            var fileName = string.IsNullOrWhiteSpace(result.FileName)
                ? $"bill_{billId}.pdf"
                : result.FileName;

            return File(result.FileBytes, "application/pdf", fileName);
        }


        [HttpGet("DownloadGasBillsPdf")]
        public async Task<IActionResult> DownloadGasBillsPdf(int jobId)
        {
            var (stream, fileName, message) = await _consumerBillService.DownloadGasBillsPdfZip(jobId);
            if (stream == null)
                return Ok(ApiResponse<long?>.SuccessResponse(null, message));

            return File(stream, "application/zip", fileName);
        }

        [HttpPost("GenerateGasBillsPdf")]
        public async Task<IActionResult> StartGenerate([FromBody] BillGenerationRequestModel req)
        {
            req.Createdby = req.Createdby ?? _signedInUserService.CurrentUserName();
            req.JobType = JobName.GasBillGenerationBulkJob.ToString();
            var result = await _consumerBillService.GenerateBillsForGasPdf(req, _env.ContentRootPath);
            return Accepted(new { jobId = result });
        }

        [HttpPost("GetGasBillsPdfJobStatus")]
        public async Task<IActionResult> GetGasBillsPdfJobStatus([FromBody] BillGenerationRequestModel req)
        {
            if (req == null)
                return BadRequest(ApiResponse<string>.ErrorResponse("Invalid request payload"));

            var createdBy = string.IsNullOrWhiteSpace(req.Createdby)
                ? _signedInUserService.CurrentUserName()
                : req.Createdby;

            var request = new BillGenerationRequestModel
            {
                // copy required properties explicitly
                AdminHierarchyId = req.AdminHierarchyId,
                BillGroupId = req.BillGroupId,
                FinYearId = req.FinYearId,
                FinYearDetailId = req.FinYearDetailId,
                Createdby = createdBy,
                JobType = JobName.GasBillGenerationBulkJob.ToString()
            };

            var job = await _scheduleJobService.GetJobStatus(request);

            if (job == null)
                return NotFound(ApiResponse<string>.ErrorResponse("Job not found"));

            return Ok(ApiResponse<ScheduleJobViewModelV2>.SuccessResponse(job));
        }

        [HttpGet("jobs/{id:int}")]
        public async Task<IActionResult> GetJobStatus(int id)
        {
            var job = await _scheduleJobService.GetJobStatus(id);
            if (job == null)
                return NotFound(ApiResponse<string>.ErrorResponse("Job not found"));

            return Ok(ApiResponse<ScheduleJobViewModelV2?>.SuccessResponse(job));
        }


        /// <summary>
        /// Bill Generation For Single Consumer
        /// </summary>
        /// <param name="billYear"></param>
        /// <param name="billMonth"></param>
        /// <param name="consumerId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("BillGenerationForSingleConsumer")]
        public async Task<IActionResult> BillGenerationForSingleConsumer(int billYear, int billMonth, int consumerId, int adminHierarchyId, int billingGroupId, CancellationToken cancellationToken = default)
        {
            try
            {
                if (billYear != 0 && billMonth != 0 && consumerId != 0)
                {
                    //await Task.Run(async () => await _billingEngine.GasBillGenerationForSingleConsumer(billYear, billMonth, consumerId, adminHierarchyId, billingGroupId, cancellationToken));
                    //return Ok(ApiResponse<string>.SuccessResponse(null, _localizer["GenerateBillSuccess"]));
                    var result = await _billingEngine.GasBillGenerationForSingleConsumer(billYear, billMonth, consumerId, adminHierarchyId, billingGroupId, cancellationToken);

                    if (result.Success)
                        return Ok(ApiResponse<string>.SuccessResponse(null, result.Message));
                    else
                    {
                        var errors = new List<string> { !string.IsNullOrEmpty(result.Message) ? result.Message : (_localizer["GenerateBillFailure"] ?? "Bill generation Failed.") };
                        return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
                    }
                }
                else
                {
                    var errors = new List<string> { _localizer["NotFound"] ?? "Record(s) not found." };
                    return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));

                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GenerateConsumerBill");
                var errors = new List<string> { ex.Message ?? "Bill generation Failed." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
        }

        /// <summary>
        /// Get Consumer For Bill Generate By ConsumerId
        /// </summary>
        /// <param name="billGenerationScheduleParam"></param>
        /// <returns></returns>
        [HttpPost, Route("GetConsumerForBillGenerateByConsumerId")]
        public async Task<IActionResult> GetConsumerForBillGenerateByConsumerId(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            try
            {
                var billingConsumer = await _consumerBillService.GetConsumerForBillGenerateByConsumerId(billGenerationScheduleParam);

                if (billingConsumer == null)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }

                return Ok(new
                {
                    Data = billingConsumer,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetConsumerForBillGenerateByConsumerId");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Bill Details By RefId
        /// </summary>
        /// <param name="refId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetBillDetailsByRefIdConsumerId")]
        public async Task<IActionResult> GetBillDetailsByRefIdConsumerId(int? refId, string searchType, string? consumerNo, int? yearId, int? monthId)
        {
            try
            {
                var consumerBillDetail = await _consumerBillService.GetBillDetailsByRefIdConsumerId(refId, searchType, consumerNo, yearId, monthId);

                if (consumerBillDetail == null)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
                else if (consumerBillDetail.Count() == 0)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
                return Ok(new
                {
                    Data = consumerBillDetail,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetBillDetailsByRefIdConsumerId");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }



        [HttpPost]
        [Route("BillGenerationSimulator")]
        public async Task<IActionResult> BillGenerationSimulator(int tariffCategoryId, int noDays, decimal unitConsume, decimal totalReading)
        {
            try
            {
                if (tariffCategoryId > 0 && unitConsume != 0)
                {
                    if (unitConsume <= totalReading)
                    {
                        //await Task.Run(() => _billingEngine.BillGenerationSimulator(tariffCategoryId, noDays, unitConsume, totalReading));
                        var result = await _billingEngine.BillGenerationSimulator(tariffCategoryId, noDays, unitConsume, totalReading);

                        if (result == null)
                        {
                            return NotFound(new
                            {
                                Data = Enumerable.Empty<BillGenerationViewModel>(),
                                StatusCode = HttpStatusCode.NotFound,
                                StatusMessage = HttpStatusCode.NotFound.ToString()
                            });
                        }
                        return Ok(new
                        {
                            Data = result,
                            StatusCode = HttpStatusCode.OK,
                            StatusMessage = HttpStatusCode.OK.ToString()
                        });
                    }
                    else
                    {
                        return NotFound(new
                        {
                            Data = Enumerable.Empty<BillGenerationViewModel>(),
                            StatusCode = HttpStatusCode.NotFound,
                            StatusMessage = HttpStatusCode.NotFound.ToString()
                        });
                    }
                }
                else
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GenerateConsumerBill");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Consumer Bill Validation using Background Job
        /// </summary>
        /// <param name="billGenerationSchedulerParam"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ScheduleConsumerBillValidationByParams")]
        public async Task<IActionResult> ScheduleConsumerBillValidationByParams(BillGenerationScheduleParam billGenerationSchedulerParam, CancellationToken cancellationToken = default)
        {
            try
            {
                if (billGenerationSchedulerParam.FinYearId != 0 && billGenerationSchedulerParam.billMonthId != 0
                    && billGenerationSchedulerParam.adminHierarchyId != 0 && billGenerationSchedulerParam.billingGroupId != 0)
                {
                    await Task.Run(() => _billingEngine.ConsumerBillValidation(billGenerationSchedulerParam.FinYearId ?? 0,
                                                                               billGenerationSchedulerParam.billMonthId ?? 0,
                                                                               billGenerationSchedulerParam.adminHierarchyId,
                                                                               billGenerationSchedulerParam.billingGroupId,
                                                                               _env.ContentRootPath));

                    return Ok(new
                    {
                        Data = "Successfully bill validated",
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = HttpStatusCode.OK.ToString()
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<BillGenerationViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ScheduleConsumerBillValidationByParams");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<BillGenerationViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Method for Get Consumer Bill Generation Summary
        /// </summary>
        /// <param name="billSummaryInfoSearchparam"></param>
        /// <returns></returns>
        [HttpPost, Route("GetConsumerBillGenerationSummary")]
        public async Task<IActionResult> GetConsumerBillGenerationSummary(BillSummaryInfoSearchparam billSummaryInfoSearchparam)
        {
            var (data, total) = await _consumerBillService.GetConsumerBillGenerationSummary(billSummaryInfoSearchparam);
            if (data == null || data.Count == 0)
            {
                return NotFound(new
                {
                    Data = Enumerable.Empty<ConsumerBillGenerationSummaryViewModel>(),
                    StatusCode = HttpStatusCode.NotFound,
                    StatusMessage = HttpStatusCode.NotFound.ToString()
                });
            }
            return Ok(ApiResponse<List<ConsumerBillGenerationSummaryViewModel>>.SuccessResponse(data, total));
        }

        [HttpGet("DownloadGasBill")]
        public async Task<IActionResult> DownloadGasBill(int jobId)
        {
            var job = await _scheduleJobService.GetJobStatus(jobId);
            if (job == null || job.Status != JobStatus.Completed.ToString())
                return BadRequest("Job not found or not completed.");

            if (string.IsNullOrWhiteSpace(job.OutputPath))
                return BadRequest("No output file available for this job.");

            if (!System.IO.File.Exists(job.OutputPath))
                return BadRequest("The output file is missing.");

            string fileName = System.IO.Path.GetFileName(job.OutputPath);
            var filePath = _fileProcessService.GetAbsolutePath(job.OutputPath);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(ApiResponse<long?>.ErrorResponse("File not found on disk."));
            }

            return PhysicalFile(
                filePath,
                "application/pdf",
                fileName,
                enableRangeProcessing: true // 🔥 KEY FOR LARGE FILES
            );
        }
    }
}