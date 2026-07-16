using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;


namespace EsaySoft.Rms.API.Controllers.ReportDashboardView
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportController : BaseApiController
    {
        private readonly IConsumerStatusReportService _reportService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IMeterStatusReportService _meterStatusReportService;
        private readonly IPaymentCollectionService _paymentCollectionService;
        private readonly IBillingReportService _billingReportService;
        public ReportController(EsaysoftRmsContext context, IConsumerStatusReportService reportService, IMeterStatusReportService meterStatusReportService, 
            IStringLocalizer<SharedResource> localizer, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions, IPaymentCollectionService paymentCollectionService,
            IBillingReportService billingReportService) : base(httpContextAccessor, tokenOptions)
        {
            _reportService = reportService;
            _localizer = localizer;
            _meterStatusReportService = meterStatusReportService;
            _paymentCollectionService = paymentCollectionService;
            _billingReportService = billingReportService;
        }


        [HttpPost, Route("ConsumerStatusSummaryReport")]
        public async Task<IActionResult> ConsumerStatusSummaryReport(SummaryReportParam request)
        {
            var (consumerstatus, total) = await _reportService.ConsumerStatusSummaryReport(request);
            return Ok(ApiResponse<ConsumerStatusSummaryViewModel>.SuccessResponse(consumerstatus, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("ConsumerStatusSummaryReportExport")]
        public async Task<IActionResult> ConsumerStatusSummaryReportExport(string exportType, SummaryReportParam request)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _reportService.ConsumerStatusSummaryReportExport(exportType, request);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("ConsumerStatusDetailedReport")]
        public async Task<IActionResult> ConsumerStatusDetailedReport(ConsumerStatusDetailFilter request)
        {
            var (consumerstatus, total) = await _reportService.ConsumerStatusDetailedReport(request);
            return Ok(ApiResponse<List<ConsumerStatusDetailViewModel>>.SuccessResponse(consumerstatus, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("ConsumerStatusDetailedReportExport")]
        public async Task<IActionResult> ConsumerStatusDetailedReportExport(string exportType, ConsumerStatusDetailFilter consumerStatusDetailFilter)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _reportService.ConsumerStatusDetailedReportExport(exportType, consumerStatusDetailFilter);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("MeterStatusSummaryReport")]
        public async Task<IActionResult> MeterStatusSummaryReport(CommonReportFilters MeterStatusFilters)
        {
            var (meterstatus, total) = await _meterStatusReportService.MeterStatusSummaryReport(MeterStatusFilters);
            return Ok(ApiResponse<MeterStatusSummaryViewModel>.SuccessResponse(meterstatus, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("MeterStatusSummaryReportExport")]
        public async Task<IActionResult> MeterStatusSummaryReportExport(string exportType, CommonReportFilters MeterStatusFilters)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _meterStatusReportService.MeterStatusSummaryReportExport(exportType, MeterStatusFilters);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("MeterStatusDetailedReport")]
        public async Task<IActionResult> MeterStatusDetailedReport(MeterStatusDetailFilter meterStatusDetailFilter)
        {
            // Fetch the detailed information of cancelled bills
            var (meterstatus, total) = await _meterStatusReportService.MeterStatusDetailedReport(meterStatusDetailFilter);
            return Ok(ApiResponse<List<MeterStatusDetailViewModel>>.SuccessResponse(meterstatus, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("MeterStatusDetailedReportExport")]
        public async Task<IActionResult> MeterStatusDetailedReportExport(string exportType, MeterStatusDetailFilter meterStatusDetailFilter)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _meterStatusReportService.MeterStatusDetailedReportExport(exportType, meterStatusDetailFilter);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost("BillingStatusReport")]
        public async Task<IActionResult> BillingStatusReport(SummaryReportDateParam request)
        {
            var (billingstatus, total) = await _meterStatusReportService.BillingStatusReport(request);
            return Ok(ApiResponse<BillingStatusReportSummaryViewModel>.SuccessResponse(billingstatus, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("BillingStatusReportExport")]
        public async Task<IActionResult> BillingStatusReportExport(string exportType, SummaryReportDateParam request)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _meterStatusReportService.BillingStatusReportExport(exportType, request);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("MonthlyMeterReadingSummaryReport")]
        public async Task<IActionResult> MonthlyMeterReadingSummaryReport(MeterReadingSummaryReportFilter request)
        {
            var (meterreading, total) = await _meterStatusReportService.MonthlyMeterReadingSummaryReport(request);
            return Ok(ApiResponse<MeterReadingReportViewModel>.SuccessResponse(meterreading, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("MonthlyMeterReadingSummaryReportExport")]
        public async Task<IActionResult> MonthlyMeterReadingSummaryReportExport(string exportType, MeterReadingSummaryReportFilter MeterStatusFilters)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _meterStatusReportService.MonthlyMeterReadingSummaryReportExport(exportType, MeterStatusFilters);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("MonthlyMeterReadingDetailedReport")]
        public async Task<IActionResult> MonthlyMeterReadingDetailedReport(MeterReadingDetailFilter request)
        {
            var (meterreading, total) = await _meterStatusReportService.MonthlyMeterReadingDetailedReport(request);
            return Ok(ApiResponse<List<MeterReadingDetailViewModel>>.SuccessResponse(meterreading, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("BillCancellationSummaryReport")]
        public async Task<IActionResult> BillCancellationSummaryReport(SummaryReportDateParam request)
        {
            var (billCancelsummaryReport, total) = await _billingReportService.BillCancellationSummaryReport(request);
            return Ok(ApiResponse<BillCancellationReport>.SuccessResponse(billCancelsummaryReport, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("BillCancellationDetailedReport")]
        public async Task<IActionResult> BillCancellationDetailedReport(DetailReportDateParam request)
        {
            var (billCancelDetail, total) = await _billingReportService.BillCancellationDetailedReport(request);
            return Ok(ApiResponse<List<BillCancellationDetailReportViewModel>>.SuccessResponse(billCancelDetail, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("BillCancellationSummaryReportExport")]
        public async Task<IActionResult> BillCancellationSummaryReportExport(string exportType, SummaryReportDateParam request)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _billingReportService.BillCancellationSummaryReportExport(exportType, request);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost("BillCancellationDetailedReportExport")]
        public async Task<IActionResult> BillCancellationDetailedReportExport(string exportType, DetailReportDateParam request)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _billingReportService.BillCancellationDetailedReportExport(exportType, request);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpGet, Route("GetMeterMake")]
        public async Task<IActionResult> GetMeterMake()
        {
            var MeterMakeList = await _meterStatusReportService.GetMeterMake();
            return Ok(ApiResponse<List<MeterDetailsV1>>.SuccessResponse(MeterMakeList, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("MonthlyMeterReadingDetailedReportExport")]
        public async Task<IActionResult> MonthlyMeterReadingDetailedReportExport(string exportType, MeterReadingDetailFilter MeterReadingDetailedFilters)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _meterStatusReportService.MonthlyMeterReadingDetailedReportExport(exportType, MeterReadingDetailedFilters);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("PaymentHistoryDetailsByBillNo")]
        public async Task<IActionResult> PaymentHistoryDetailsByBillNo(BaseSearchShortParams paramsObj, int? BillNo)
        {
            var (paymentdetail, total) = await _paymentCollectionService.PaymentHistoryDetailsByBillNo(paramsObj, BillNo);
            return Ok(ApiResponse<List<PaymentCollectionDetailsViewModel>>.SuccessResponse(paymentdetail, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("PaymentHistoryDetailsByBillNoExport")]
        public async Task<IActionResult> PaymentHistoryDetailsByBillNoExport(BaseSearchShortParams paramsObj, int? BillNo, string exportType)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _paymentCollectionService.PaymentHistoryDetailsByBillNoExport(paramsObj, BillNo, exportType);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("BillingProcessingCycleMappingReport")]
        public async Task<IActionResult> BillingProcessingCycleMappingReport(BillingGroupFilter billingGroupFilter)
        {
            var (billproccessingcycle, total) = await _reportService.BillingProcessingCycleMappingReport(billingGroupFilter);
            return Ok(ApiResponse<BillingCycleMapping>.SuccessResponse(billproccessingcycle, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("BillingProcessingCycleMappingExport")]
        public async Task<IActionResult> BillingProcessingCycleMappingExport(BillingGroupFilter paramsObj, string exportType)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _reportService.BillingProcessingCycleMappingExport(paramsObj, exportType);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }



        [HttpPost, Route("SlabWiseConsumptionSummaryReport")]
        public async Task<IActionResult> SlabWiseConsumptionSummaryReport(CommonReportFilters commonReportFilters)
        {
            var (slabwiseConsumption, total) = await _reportService.SlabWiseConsumptionSummaryReport(commonReportFilters);
            return Ok(ApiResponse<SlabWiseConsumptionSummaryViewModel>.SuccessResponse(slabwiseConsumption, total, _localizer["RetrieveSuccess"]));
        }

        
        [HttpPost("SlabWiseConsumptionSummaryReportExport")]
        public async Task<IActionResult> SlabWiseConsumptionSummaryReportExport(string exportType, CommonReportFilters commonReportFilters)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _reportService.SlabWiseConsumptionSummaryReportExport(exportType, commonReportFilters);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }
       
        [HttpPost, Route("SlabWiseConsumptionDetailedReport")]
        public async Task<IActionResult> SlabWiseConsumptionDetailedReport(SlabWiseConsumptionDetailSearchFilter slabWiseConsumptionDetailSearchFilter)
        {
            // Fetch the detailed information of cancelled bills
            var (slabConsumptionDetail, total) = await _reportService.SlabWiseConsumptionDetailedReport(slabWiseConsumptionDetailSearchFilter);
            return Ok(ApiResponse<List<DataAccessLayer.ViewModels.ReportDashboardView.SlabWiseConsumptionDetailReportViewModel>>.SuccessResponse(slabConsumptionDetail, total, _localizer["RetrieveSuccess"]));
        }
        
       [HttpPost("SlabWiseConsumptionDetailedReportExport")]
       public async Task<IActionResult> SlabWiseConsumptionDetailedReportExport(string exportType, SlabWiseConsumptionDetailSearchFilter slabWiseConsumptionDetailSearchFilter)
       {
           if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
               return BadRequest(_localizer["InvalidExport"]);

           FileResponse fileResponse = await _reportService.SlabWiseConsumptionDetailedReportExport(exportType, slabWiseConsumptionDetailSearchFilter);
           return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
       }

       
    }
}
