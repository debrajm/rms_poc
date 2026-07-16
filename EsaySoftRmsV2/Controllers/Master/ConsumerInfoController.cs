using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using EsaySoft.RMS.Api.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ConsumerInfoController : BaseApiController
    {
        private readonly IConsumerService _consumerService;
        private readonly ILogger<ConsumerInfoController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ConsumerInfoController(IConsumerService consumerService, ILogger<ConsumerInfoController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions,
                                        IStringLocalizer<SharedResource> localizer) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _consumerService = consumerService;
            _localizer = localizer;
        }

        /// <summary>
        /// Consumer Info fetch By BillGroup Id
        /// </summary>
        /// <param name="billGrpId"></param>
        /// <returns></returns>
        [HttpPost, Route("ConsumerInfoByBillGrpId")]
        public async Task<IActionResult> ConsumerInfoByBillGrpId(int billGrpId, BaseSearchShortParams paramsObj)
        {
            return Ok(await _consumerService.ConsumerInfoByBillGrpId(billGrpId, paramsObj));
        }

        /// <summary>
        /// Save Consumer Tariff SupplyType
        /// </summary>
        /// <param name="consumerTariffMap"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveConsumerTariffSupplyType")]
        public async Task<IActionResult> SaveConsumerTariffSupplyType(ConsumerTariffMappingParams consumerTariffMap)
        {
            return Ok(ApiResponse<int>.SuccessResponse(await _consumerService.SaveConsumerTariffSupplyType(consumerTariffMap)));
        }

        /// <summary>
        /// Consumer Import Dump
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ConsumerDumpDataChecking")]
        public async Task<IActionResult> ConsumerDumpDataChecking()
        {
            ConsumerInfoValidationStatus consumerInfoValidationStatus = await _consumerService.ConsumerDumpDataChecking(); //ConsumerDumpDataChecking_old
            var validationCount = await _consumerService.GetConsumerValidationCount();

            if (validationCount.Invalid > 0)
            {
                return Ok(ApiResponse<ConsumerInfoValidationStatus>.SuccessResponse(consumerInfoValidationStatus,
                    string.Format(_localizer["MsgInvalidRecordFound"])));
            }
            else
            {
                return Ok(ApiResponse<ConsumerInfoValidationStatus>.SuccessResponse(consumerInfoValidationStatus,
                    string.Format(_localizer["ValidateProcessMsgFormat"], CheckMasterPageCode.Consumer)));
            }
        }

        [HttpPost]
        [Route("GetInvalidRecordLists")]
        public async Task<IActionResult> GetInvalidRecordLists(BaseSearchShortParams searchParam)
        {
            return Ok(ApiResponse<List<ConsumerImportDumpViewModel>>.SuccessResponse(await _consumerService.GetInvalidRecordLists(searchParam)));
        }


        [HttpPost]
        [Route("ConsumerDumpDataInsertion")]
        public async Task<IActionResult> ConsumerDumpDataInsertion(CancellationToken cancellationToken)
        {
            return Ok(ApiResponse<int>.SuccessResponse(await _consumerService.ConsumerDumpDataInsertion(cancellationToken)));
        }


        /// <summary>
        /// Approval Consumer Import Dump
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ConsumerDumpDataApproval")]
        public async Task<IActionResult> ConsumerDumpDataApproval()
        {
            return Ok(ApiResponse<int>.SuccessResponse(await _consumerService.ConsumerDumpDataApproval(),
                string.Format(_localizer["ApprovalProcessMsgFormat"], CheckMasterPageCode.Consumer)));
        }

        /// <summary>
        /// Get Consumer Data From Dump After Upload
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetConsumerDataFromDumpAfterUpload")]
        public async Task<IActionResult> GetConsumerDataFromDumpAfterUpload(BaseSearchShortParams searchParam, int itype)
        {
            var (ConsumerImportDataDump, total) = await _consumerService.GetConsumerDataFromDumpAfterUpload(searchParam, itype);
            return Ok(ApiResponse<List<ConsumerImportDumpDisplayViewModel>>.SuccessResponse(ConsumerImportDataDump, total));
        }

        /// <summary>
        /// Get Consumer Data From Dump After Upload
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetConsumerValidationCount")]
        public async Task<IActionResult> GetConsumerValidationCount()
        {
            return Ok(ApiResponse<ValidationCount>.SuccessResponse(
                await _consumerService.GetConsumerValidationCount()));
        }

        [HttpPost, Route("GetConsumersByParam")]
        public async Task<IActionResult> GetConsumersByParam(BaseSearchShortParams paramsObj)
        {
            var (consumerList, total) = await _consumerService.GetConsumersByParam(paramsObj);
            return Ok(ApiResponse<List<ConsumerViewModel2>>.SuccessResponse(consumerList, total, _localizer["RetrieveSuccess"]));
        }

        [HttpGet, Route("GetConsumerInfoByConsumerId")]
        public async Task<IActionResult> GetConsumerInfoByConsumerId(long consumerId)
        {
            return Ok(ApiResponse<ConsumerDetails>.SuccessResponse(await _consumerService.GetConsumerInfoByConsumerId(consumerId), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Get Consumer Data From Dump After Upload
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetConsumerByConsumerId")]
        public async Task<IActionResult> GetConsumerByConsumerId(long consumerId)
        {
            return Ok(ApiResponse<ConsumerInfoNewViewModel>.SuccessResponse(await _consumerService.GetConsumerByConsumerId(consumerId)));
        }

        /// <summary>
        /// ConsumerInfoSave
        /// </summary>
        /// <param name="utilityType"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ConsumerInfoSave")]
        public async Task<IActionResult> ConsumerInfoSave(ConsumerInfoNewViewModel conVM)
        {
            return Ok(await _consumerService.ConsumerInfoSave(conVM));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="conVM"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ConsumerPublishSave")]
        public async Task<IActionResult> ConsumerPublishSave(long consumerId, bool ispublish)
        {
            return Ok(await _consumerService.ConsumerPublishSave(consumerId, ispublish));
        }

        /// <summary>
        /// Get Consumer Dump Data By ConsumerId
        /// </summary>
        /// <param name="conId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetConsumerDataByConsumerId")]
        public async Task<IActionResult> GetConsumerDataByConsumerId(string conId)
        {
            return Ok(await _consumerService.GetConsumerDataByConsumerId(conId));
        }

        [HttpPost]
        [Route("GetConsumers")]
        public async Task<IActionResult> GetConsumers(BaseSearchShortParams searchParam)
        {
            var res = await _consumerService.GetConsumers(searchParam);

            var data = res.Item1.Select(c => new
            {
                c.Consumerid,
                c.Prvconsumerid,
                c.Fullname,
                c.ConsumerNo,
                c.LegacyConsumerCode,
                c.Email,
                c.Meterid,
                c.Person?.MobileNo,
                c.Person?.FullAddress
            });

            return Ok(ApiResponse<object>.SuccessResponse(data, res.Item2));

        }

        [HttpPost("ConsumerListExport")]
        public async Task<IActionResult> ConsumerListExport(string exportType, BaseSearchShortParams paramsObj)
        {
            if (!exportType.Equals(ExportType.Excel.ToString()) && !exportType.Equals(ExportType.Csv.ToString()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _consumerService.ConsumerListExport(exportType, paramsObj);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpGet]
        [Route("GetTariffCategoryBySupplyTypeAndCategory")]
        public async Task<IActionResult> GetTariffCategoryByConnectionTypeAndCategory(int SupplyTypeId, long? CategoryId)
        {
            return Ok(ApiResponse<IList<TariffCateogryViewModelV2>>.SuccessResponse(
                await _consumerService.GetTariffCategoryBySupplyTypeAndCategory(SupplyTypeId, CategoryId)));
        }

        [HttpGet, Route("GetConsumerValidationInfo")]
        public async Task<IActionResult> GetConsumerValidationInfo()
        {
            var result = await _consumerService.GetConsumerValidationInfo();
            var response = ApiResponse<object>.SuccessResponse(result);
            return Ok(response);
        }

        /// <summary>
        /// Method to get consumer info by consumer no
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        [HttpGet, Route("GetConsumerInfoByConsumerNo")]
        public async Task<IActionResult> GetConsumerInfoByConsumerNo(string consumerNo)
        {
            return Ok(ApiResponse<ConsumerMeterViewModel>.SuccessResponse(await _consumerService.GetConsumerInfoByConsumerNo(consumerNo), _localizer["RetrieveSuccess"]));
        }

        /// <summary>
        /// Method to save consumer meter mapping data
        /// </summary>
        /// <param name="consumerWiseMeter"></param>
        /// <returns></returns>
        [HttpPost, Route("SaveConsumerMeterMappingData")]
        public async Task<IActionResult> SaveConsumerMeterMappingData(ConsumerMeterViewModel meterViewModel)
        {
            return Ok(ApiResponse<BaseViewModel>.SuccessResponse(await _consumerService.SaveConsumerMeterMappingData(meterViewModel)));
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateConsumer(ConsumerInfoNewViewModel conVM)
        {
            var result = await _consumerService.SaveConsumerInfoMappingDataAsync(conVM);
            return Ok(result);
        }

        [HttpPost,Route("GetSupplyTypeByProcessGroupId")]
        public async Task<IActionResult> GetSupplyTypeByProcessGroupId(int processId)
        {
            var result = await _consumerService.GetSupplyTypeByProcessGroupIdAsync(processId);
            return Ok(ApiResponse<List<ConsumerSupplyTypeViewModel>>.SuccessResponse(result));
        }
    }
}