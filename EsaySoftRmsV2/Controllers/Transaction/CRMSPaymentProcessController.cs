using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EsaySoft.Rms.API.Controllers.Transaction
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CRMSPaymentProcessController : BaseApiController
    {

        private readonly ICRMSPaymentProcessService _paymentCollectionService;
        private readonly ILogger<CRMSPaymentProcessController> _logger;

        public CRMSPaymentProcessController(ICRMSPaymentProcessService paymentCollectionService, ILogger<CRMSPaymentProcessController> logger, IHttpContextAccessor httpContextAccessor,
                                            TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _paymentCollectionService = paymentCollectionService;
            _logger = logger;
        }

        /// <summary>
        /// Get New Consumer Demand Bill Details By Application No
        /// </summary>
        /// <param name="receiptnumber"></param>
        /// <returns></returns>
        [HttpGet, Route("GetDemandNoteDetailByApplicationNo")]
        public async Task<IActionResult> GetDemandNoteDetailByApplicationNo(string applicationNo)
        {
            var _data = await _paymentCollectionService.GetDemandNoteDetailByApplicationNo(applicationNo);
            if (_data == null || _data.Id == 0)
                return BadRequest(ApiResponse<object>.ErrorResponse("No Data Found related to this Application No.", null, (int)HttpStatusCode.BadRequest));
            else
                return Ok(ApiResponse<CRMSPaymentInfoViewModel>.SuccessResponse(_data));
        }

        /// <summary>
        /// Save CRMS Payment Collection data
        /// </summary>
        /// <param name="paymentCollectionViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveCRMSPaymentCollection")]
        public async Task<IActionResult> SaveCRMSPaymentCollection(CRMSPaymentDetailViewModel paymentCollectionViewModel)
        {
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(await _paymentCollectionService.SaveCRMSPaymentCollection(paymentCollectionViewModel)));
        }

        /// <summary>
        /// Save CRMS Pending Demand Note data
        /// </summary>
        /// <param name="paymentCollectionViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveCRMSDemandNoteData")]
        public async Task<IActionResult> SaveCRMSDemandNoteData(List<CRMSPaymentInfoViewModel> demandnoteInfoViewModels)
        {
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(await _paymentCollectionService.SaveCRMSDemandNoteData(demandnoteInfoViewModels)));
        }

        /// <summary>
        /// Save CRMS Pending Demand Note data
        /// </summary>
        /// <param name="paymentCollectionViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveDemandNoteInfo")]
        public async Task<IActionResult> SaveDemandNoteInfo(CRMSPaymentInfoViewModel demandnoteInfoViewModels)
        {
            var _list = new List<CRMSPaymentInfoViewModel> { demandnoteInfoViewModels };
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(await _paymentCollectionService.SaveCRMSDemandNoteData(_list)));
        }

        /// <summary>
        /// Get Pending Demand Note Payment Info
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetPendingDemandNotePaymentInfo")]
        public async Task<IActionResult> GetPendingDemandNotePaymentInfo()
        {
            return Ok(ApiResponse<List<CRMSPaymentInfoViewModel>>.SuccessResponse(await _paymentCollectionService.GetPendingDemandNotePaymentInfo()));
        }

        /// <summary>
        /// Method to Update CRMS Payment Info Sync Status
        /// </summary>
        /// <param name="paymentInfoViewModels"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateCRMSPaymentInfoSyncStatus")]
        public async Task<IActionResult> UpdateCRMSPaymentInfoSyncStatus(List<CRMSPaymentInfoViewModel> paymentInfoViewModels)
        {
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(await _paymentCollectionService.UpdateCRMSPaymentInfoSyncStatus(paymentInfoViewModels)));
        }

        /// <summary>
        /// Method to get demand note receipt html
        /// </summary>
        /// <param name="receiptId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDemandNoteReceiptHtml")]
        public async Task<IActionResult> GetDemandNoteReceiptHtml(long receiptId)
        {
            return Ok(ApiResponse<string>.SuccessResponse(await _paymentCollectionService.GetDemandNoteReceiptHtml(receiptId)));
        }
    }
}