using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Dynamic;
using System.Net;

namespace EsaySoft.Rms.API.Controllers.Transaction
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentCollectionController : BaseApiController
    {
        private readonly IPaymentCollectionService _paymentCollectionService;
        private readonly ILogger<PaymentCollectionController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ICashDeskPaymentService _cashDeskPaymentService;
        public PaymentCollectionController(IPaymentCollectionService paymentCollectionService, ILogger<PaymentCollectionController> logger, IHttpContextAccessor httpContextAccessor,
                                            TokenOptions tokenOptions, IStringLocalizer<SharedResource> localizer, ICashDeskPaymentService cashDeskPaymentService) : base(httpContextAccessor, tokenOptions)
        {
            _paymentCollectionService = paymentCollectionService;
            _logger = logger;
            _localizer = localizer;
            _cashDeskPaymentService = cashDeskPaymentService;
        }


        /// <summary>
        /// Get Consumer Bill Details By BillId
        /// </summary>
        /// <param name="refId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetConsumerBillDetailsByBillId")]
        public async Task<IActionResult> GetConsumerBillDetailsByBillId(int refId, string pageName)
        {
            return Ok(await _paymentCollectionService.GetConsumerBillDetailsByBillId(refId, pageName));
        }

        /// <summary>
        /// Get Consumer Bill Details By BillId
        /// </summary>
        /// <param name="receiptnumber"></param>
        /// <returns></returns>
        [HttpGet, Route("GetConsumerBillDetailsByReceiptNumber")]
        public async Task<IActionResult> GetConsumerBillDetailsByReceiptNumber(string receiptnumber)
        {
            return Ok(await _paymentCollectionService.GetConsumerBillDetailsByReceiptNumber(receiptnumber));
        }

        /// <summary>
        /// Get Consumer Bill Details By ConsumerId
        /// </summary>
        /// <param name="ConsumerId"></param>
        /// <param name="yr"></param>
        /// <param name="mon"></param>
        /// <returns></returns>
        [HttpGet, Route("GetConsumerBillDetailsByConsumerId")]
        public async Task<IActionResult> GetConsumerBillDetailsByConsumerId(string ConsumerNo, string pageName, int? yearId, int? monthId)
        {
            return Ok(await _paymentCollectionService.GetConsumerBillDetailsByConsumerId(ConsumerNo, pageName, yearId, monthId));
        }

        /// <summary>
        /// Save Payment Collection data
        /// </summary>
        /// <param name="paymentCollectionViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SavePaymentCollection")]
        public async Task<IActionResult> SavePaymentCollection(PaymentCollectionViewModel paymentCollectionViewModel)
        {
            return Ok(await _paymentCollectionService.SavePaymentCollection(paymentCollectionViewModel));
        }

        /// <summary>
        /// Get Consumer Wise Bill
        /// </summary>
        /// <param name="refId"></param>
        /// <returns></returns>
        [HttpGet, Route("GetConsumerWiseReceiptHtml")]
        public async Task<IActionResult> GetConsumerWiseReceiptHtml(long refId, int consumerId, long? receiptId, bool isAdvanceReceipt = false)
        {
            return Ok(await _paymentCollectionService.GetConsumerWiseReceiptHtml(refId, consumerId, receiptId ?? 0, isAdvanceReceipt));
        }

        /// <summary>
        /// Get All Payment Collection Dump data
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetPaymentCollectionDumpData"), DisableRequestSizeLimit]
        public async Task<IActionResult> GetPaymentCollectionDumpData(BaseSearchShortParams paramsObj)
        {
            try
            {
                return Ok(await _paymentCollectionService.GetPaymentCollectionDumpData(paramsObj));
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Data = Enumerable.Empty<PaymentCollectionDumpViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        //***************Bill Cancellation & Reversal ***************
        [HttpPost, Route("CancellationPaymentByBillId")]
        public async Task<IActionResult> CancellationPaymentByBillId(int refId, int cancelReasonId, string? cancelReason, string? cancelOtherReason)
        {
            try
            {
                return Ok(await _paymentCollectionService.CancellationPaymentByBillId(refId, cancelReasonId, cancelReason, cancelOtherReason, new FileDetail()));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CancellationPaymentByBillId");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<PaymentCollectionDumpViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }


        [HttpPost, Route("CancellationPaymentByPaymentReceiptNumber")]
        public async Task<IActionResult> CancellationPaymentByPaymentReceiptNumber(string receiptNumber, int cancelReasonId, string? cancelReason, string? cancelOtherReason, int refId)
        {
            try
            {
                return Ok(await _paymentCollectionService.CancellationPaymentByPaymentReceiptNumber(receiptNumber, cancelReasonId, cancelReason, cancelOtherReason, refId, new FileDetail()));
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "CancellationPaymentByBillId");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<PaymentCollectionDumpViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }


        #region Method for Payment Cancallation with Upload File Options

        [HttpPost, Route("CancelnPaymentWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CancelnPaymentWithFile([FromForm] PaymentCancelByBillIdParams paymentCancelByBillId)
        {
            try
            {
                return Ok(await _paymentCollectionService.CancelnPaymentWithFile(paymentCancelByBillId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CancellationPaymentByBillId");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<PaymentCollectionDumpViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        #endregion

        //****** Payment Collection Bulk Posting ******
        #region Payment Bulk Posting
        /// <summary>
        /// Checking PaymentCollection Import Dump
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("PaymentCollectionDumpDataChecking")]
        public async Task<IActionResult> PaymentCollectionDumpDataChecking()
        {

            PaymentCollectionValidationStatusVM paymentCollectionValidationStatus = await _paymentCollectionService.PaymentCollectionDumpDataChecking();
            var validationCount = await _paymentCollectionService.GetPaymentCollectionValidationCount();

            if (validationCount.Invalid > 0)
            {
                return Ok(ApiResponse<PaymentCollectionValidationStatusVM>.SuccessResponse(paymentCollectionValidationStatus,
                string.Format(_localizer["MsgInvalidRecordFound"], CheckMasterPageCode.PaymentDetails)));
            }
            else
            {
                return Ok(ApiResponse<PaymentCollectionValidationStatusVM>.SuccessResponse(paymentCollectionValidationStatus,
                    string.Format(_localizer["ValidateProcessMsgFormat"], CheckMasterPageCode.PaymentDetails)));
            }

        }

        /// <summary>
        /// Approval PaymentCollection Import Dump
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("PaymentCollectionDumpDataApproval")]
        public async Task<IActionResult> PaymentCollectionDumpDataApproval()
        {
            return Ok(ApiResponse<bool>.SuccessResponse(
                await _paymentCollectionService.PaymentCollectionDumpDataApproval(),
                string.Format(_localizer["ApprovalProcessMsgFormat"], CheckMasterPageCode.PaymentDetails)));
        }

        /// <summary>
        /// Dump Payment Collection Data Posting to Payment Collection Hdr Detail
        /// </summary>
        /// <returns></returns>

        [HttpPost, Route("DumpPaymentCollectionDataPosting")]
        public async Task<IActionResult> DumpPaymentCollectionDataPosting(CancellationToken cancellationToken)
        {
            return Ok(await _paymentCollectionService.DumpPaymentCollectionDataPosting(cancellationToken));
        }

        [HttpGet, Route("GetPaymentCollectionValidationInfo")]
        public async Task<IActionResult> GetPaymentCollectionValidationInfo()
        {
            var result = await _paymentCollectionService.GetPaymentCollectionValidationInfo();
            var response = ApiResponse<object>.SuccessResponse(result);
            return Ok(response);
        }
        #endregion

        [HttpGet]
        [Route("GetPaymentCollectionValidationCount")]
        public async Task<IActionResult> GetPaymentCollectionValidationCount()
        {
            return Ok(ApiResponse<ValidationCount>.SuccessResponse(
                await _paymentCollectionService.GetPaymentCollectionValidationCount()));
        }

        [HttpPost]
        [Route("GetImportDataByValidationStatus")]
        public async Task<IActionResult> GetImportDataByValidationStatus(BaseSearchShortParams searchParam, int itype)
        {
            var (PaymentCollectionDump, total) = await _paymentCollectionService.GetImportDataByValidationStatus(searchParam, itype);
            return Ok(ApiResponse<List<PaymentCollectionImportDumpViewModel>>.SuccessResponse(PaymentCollectionDump, total));


        }

        #region New Cashdesk UI Methods
        /// <summary>
        /// Get Consumer Billing Details by Consumer No 
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        [HttpGet, Route("GetCashDeskDetailsByConsumerNo")]
        public async Task<IActionResult> GetCashDeskDetailsByConsumerNo(string consumerNo)
        {
            return Ok(ApiResponse<CashDeskDetailsViewModel>.SuccessResponse(await _cashDeskPaymentService.GetCashDeskDetailsByConsumerNo(consumerNo, null)));
        }

        /// <summary>
        /// Get Consumer Billing Details by Bill No 
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        [HttpGet, Route("GetCashDeskDetailsByBillNo")]
        public async Task<IActionResult> GetCashDeskDetailsByBillNo(string billNo)
        {
            return Ok(ApiResponse<CashDeskDetailsViewModel>.SuccessResponse(await _cashDeskPaymentService.GetCashDeskDetailsByConsumerNo(null, billNo)));
        }

        /// <summary>
        /// Method to Save Cash Desk Payment Collection
        /// </summary>
        /// <param name="cashDeskPaymentCollectionViewModel"></param>
        /// <returns></returns>
        [HttpPost, Route("SaveCashDeskPaymentCollection")]
        public async Task<IActionResult> SaveCashDeskPaymentCollection(CashDeskPaymentViewModel cashDeskPaymentCollectionViewModel)
        {
            var data = await _cashDeskPaymentService.SaveCashDeskPaymentAsync(cashDeskPaymentCollectionViewModel);
            dynamic result = new ExpandoObject();
            result.Id = data.Data;
            result.IsAdvance = data.IsAdvance;

            return Ok(ApiResponse<dynamic>.SuccessResponse(result, _localizer["PaymentSavedSuccessfully"]));
        }
        #endregion

        #region Advance Payment Posting Methods
        [HttpPost, Route("AdvancePaymentPosting")]
        public async Task<IActionResult> AdvancePaymentPosting(CancellationToken cancellationToken)
        {
            DateTime currentDate = DateTime.UtcNow.Date;
            var result = await Task.Run(() => _paymentCollectionService.AdvancePaymentPostingAsync(currentDate, cancellationToken));

            if (result.Success)
                return Ok(ApiResponse<string>.SuccessResponse(null, result.Message));
            else
            {
                var errors = new List<string> { !string.IsNullOrEmpty(result.Message) ? result.Message : (_localizer["AdvancePaymentPostingFailure"] ?? "Advance Payment Posting Failure.") };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
        }
        #endregion

        #region Cheque Clearing Methods

        [HttpPost]
        [Route("GetChequeClearData")]
        public async Task<IActionResult> GetChequeClearData(CheueClearSearchParam searchParams)
        {
            var (data, totalRecords) = await _cashDeskPaymentService.GetChequeClearDataViewsAsync(searchParams);
            return Ok(ApiResponse<List<ChequeClearDataViewModel>>.SuccessResponse(data, totalRecords));
        }

        [HttpPost]
        [Route("SaveAllChequeClearEntryByParams")]
        public async Task<IActionResult> SaveAllChequeClearEntryByParams(CheueClearSearchParam searchParams)
        {
            var result = await _cashDeskPaymentService.SaveAllChequeClearEntryByParams(searchParams);
            return Ok(ApiResponse<dynamic>.SuccessResponse(result, _localizer["ChequeClearSuccess"]));
        }

        [HttpPost]
        [Route("SaveAllChequeClearEntry")]
        public async Task<IActionResult> SaveAllChequeClearEntry(List<ChequeClearDataViewModel> chequeClearDataViewModels)
        {
            var result = await _cashDeskPaymentService.SaveAllChequeClearEntry(chequeClearDataViewModels);
            return Ok(ApiResponse<dynamic>.SuccessResponse(result, _localizer["ChequeClearSuccess"]));
        }
        #endregion
    }
}