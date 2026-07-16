using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.PaymentProcessing;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Service.Service.ReportDashboardView;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Linq.Dynamic.Core;
using System.Net;
using System.Text;

namespace EsaySoft.Rms.API.Controllers.Transaction
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentProcessingController : BaseApiController
    {
        private readonly EsaysoftRmsContext _context;
        private readonly ILogger<PaymentCollectionController> _logger;
        private readonly IPaymentProcessEngine _paymentProcessEngine;
        private readonly IPaymentCollectionService _paymentCollectionService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IPaymentReportService _paymentReportService;

        public PaymentProcessingController(EsaysoftRmsContext context, ILogger<PaymentCollectionController> logger, IPaymentCollectionService paymentCollectionService,
                                            IPaymentProcessEngine paymentProcessEngine, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions, IStringLocalizer<SharedResource> localizer,
                                            IPaymentReportService paymentReportService) : base(httpContextAccessor, tokenOptions)
        {
            _context = context;
            _logger = logger;
            _paymentProcessEngine = paymentProcessEngine;
            _paymentCollectionService = paymentCollectionService;
            _localizer = localizer;
            _paymentReportService = paymentReportService;
        }

        /// <summary>
        /// Get Consumer Payment Collection Data
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="billingGroup"></param>
        /// <param name="billingCycle"></param>
        /// <returns></returns>
        [HttpPost, Route("GetPaymentCollectionList")]
        public async Task<IActionResult> GetPaymentCollectionList(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            try
            {
                var data = await _paymentCollectionService.GetPaymentCollectionList(billGenerationScheduleParam);

                if (data != null && data.PaymentCollectionConsumers != null && data.PaymentCollectionConsumers.Count == 0)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<PaymentCollectionStatusViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }

                return Ok(new
                {

                    Data = data,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetPaymentCollectionList");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<PaymentCollectionStatusViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Consumer Payment Collection Data
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="billingGroup"></param>
        /// <param name="billingCycle"></param>
        /// <returns></returns>
        [HttpGet, Route("GetPaymentCollectionDetail")]
        public async Task<IActionResult> GetPaymentCollectionDetail(int year, int month, int billingGroup, int billingCycle)
        {
            try
            {
                string strMonth = month.ToString().Length == 1 ? "0" + month.ToString() : month.ToString();
                //string yrMonth = year.ToString() + strMonth;
                // Get Fin Year
                var finYr = (from fyd in _context.FinancialYearDetails
                             join fy in _context.FinancialYears on fyd.Finyearid equals fy.Id
                             where fyd.Finyearid == year && fyd.Id == month
                             select new { monthname = fyd.Monthname, startdt = fyd.Startdate, FinancialYr = fy.Finyearname }).FirstOrDefault();
                int billyr = finYr.startdt.Year;
                int billmonth = finYr.startdt.Month;
                string yrMonth = billyr.ToString() + billmonth.ToString();
                List<PaymentCollectionConsumerViewModel> paymentCollectionConsumerViewModels =
                   await (from pc in _context.Paymentcollections 
                          join con in _context.Consumers on pc.Consumerid equals con.Consumerid
                          join bg in _context.Billinggroups on pc.Billinggroupid equals bg.Billinggroupid
                          join div in _context.Adminhierarchies on pc.Divisionid equals div.Adminhierarchyid
                          join sdiv in _context.Adminhierarchies on pc.Subdivisionid equals sdiv.Adminhierarchyid
                          where pc.Finyearid == year && pc.Finyeardetailid == month && pc.Billinggroupid == billingGroup
                          select new PaymentCollectionConsumerViewModel
                          {
                              Consumerid = pc.Consumerid,
                              Consumername = con.Fullname,
                              Billinggroupid = pc.Billinggroupid,
                              Billinggroupdesc = bg.Billinggrouplongdesc,
                              Payableamount = pc.Payableamount,
                              Paymentcollectionstatus = (pc.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString() || pc.Paymentcollectionstatus == PaymentCollectionStatus.PartPayment.ToString()) ? "Y" : "N"
                          }).ToListAsync();

                if (paymentCollectionConsumerViewModels != null && paymentCollectionConsumerViewModels.Count == 0)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<PaymentCollectionDetailViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }

                //int totalConsumerCount = paymentCollectionConsumerViewModels.Count();
                int totalConsumerCount = (_context.BillingHeaders
                                        .Where(joined => joined.Consumer.Billinggroupid == billingGroup &&
                                        joined.FinyearId == year && joined.FinyearDetailId == month)
                                        .Select(joined => joined.ConsumerId)
                                        .Distinct()
                                        .ToList()
                                        ).Count();

                int yesCollectionCount = paymentCollectionConsumerViewModels.Count(x => x.Paymentcollectionstatus == "Y");
                var collectionStatus = (from pc in _context.Paymentcollections
                                        where pc.Paymentcollectionyear == billyr
                                        && pc.Paymentcollectionmonth == billmonth
                                        && pc.Billinggroupid == (long)billingGroup
                                        select new { paymentStatus = pc.Paymentcollectionstatus }
                                        ).FirstOrDefault();

                PaymentCollectionDetailViewModel paymentCollectionDetailView = await (//from ttb in _context.Temptransbills
                                   from pc in _context.Paymentcollections //on ttb.Refid equals pc.Billrefid 
                                                                          //into pcJoin
                                                                          //from pc in pcJoin.DefaultIfEmpty()
                                   join bg in _context.Billinggroups on pc.Billinggroupid equals bg.Billinggroupid
                                   join div in _context.Adminhierarchies on pc.Divisionid equals div.Adminhierarchyid
                                   //into divJoin
                                   //from div in divJoin.DefaultIfEmpty()
                                   join sdiv in _context.Adminhierarchies on pc.Subdivisionid equals sdiv.Adminhierarchyid
                                   //into sdivJoin
                                   //from sdiv in sdivJoin.DefaultIfEmpty()
                                   where pc.Paymentcollectionyear == billyr && pc.Paymentcollectionmonth == billmonth && pc.Billinggroupid == billingGroup
                                   && div.IsActive == true && sdiv.IsActive == true
                                   select new PaymentCollectionDetailViewModel
                                   {
                                       TotalConsumer = totalConsumerCount,
                                       PaymentCollect = yesCollectionCount,
                                       DivisionId = pc.Divisionid ?? 0,
                                       SubDivisionId = pc.Subdivisionid ?? 0,
                                       Division = div.Adminhierarchylongdesc,
                                       SubDivision = sdiv.Adminhierarchylongdesc,
                                       Billinggroupid = pc.Billinggroupid,
                                       Billinggroupdesc = bg.Billinggrouplongdesc,
                                       Paymentcollectionstatus = collectionStatus.paymentStatus,
                                   }).FirstOrDefaultAsync();

                return Ok(new
                {

                    Data = paymentCollectionDetailView,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetPaymentCollectionDetail");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<PaymentCollectionDetailViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Save Payment Processing
        /// </summary>
        [HttpPost, Route("ConsumerPaymentProcessing")]
        public async Task<IActionResult> ConsumerPaymentProcessing(int billYear, int billMonth, int billGroupId, int periodTypeId)
        {
            try
            {
                if (billYear != 0 && billMonth != 0 && billGroupId != 0)
                {
                    //if (periodTypeId == (int)PeriodType.MONTHLY)
                        //await Task.Run(() => _paymentProcessEngine.MonthlyPaymentProcessing(billYear, billMonth, billGroupId));
                    //else if (periodTypeId == (int)PeriodType.DAILY)
                    //{
                        DateTime currentDate = DateTime.SpecifyKind(Convert.ToDateTime(DateTime.Now), DateTimeKind.Utc);
                        await Task.Run(() => _paymentProcessEngine.DailyPaymentProcessing(currentDate));
                    //}
                    return Ok(new
                    {
                        Data = "Successfully payment processed",
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = _localizer["PaymentProcessSuccess"]
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<Monthlypaymentprocess>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PaymentProcessUnsuccess");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<Monthlypaymentprocess>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// Save Daily Payment Processing
        /// </summary>
        [HttpPost, Route("ScheduleConsumerDailyPaymentProcessing")]
        public async Task<IActionResult> ScheduleConsumerDailyPaymentProcessing()
        {
            try
            {
                //DateTime currentDate = DateTime.SpecifyKind(Convert.ToDateTime(DateTime.Now).Date, DateTimeKind.Utc);
                DateTime currentDate = DateTime.UtcNow.Date;
                await Task.Run(() => _paymentProcessEngine.DailyPaymentProcessing(currentDate));

                return Ok(new
                {
                    Data = "Successfully payment processed",
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PaymentProcessUnsuccess");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<Monthlypaymentprocess>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }
       
        [HttpGet, Route("GetConsumerWisePaymentCollection")]
        public async Task<IActionResult> GetConsumerWisePaymentCollection(int year, int month, int billingGroup, int billingCycle)
        {
            try
            {
                //string strMonth = month.ToString().Length == 1 ? "0" + month.ToString() : month.ToString();
                var finYr = (from fyd in _context.FinancialYearDetails
                             join fy in _context.FinancialYears on fyd.Finyearid equals fy.Id
                             where fyd.Finyearid == year && fyd.Id == month
                             select new { monthname = fyd.Monthname, startdt = fyd.Startdate, FinancialYr = fy.Finyearname }).FirstOrDefault();
                int billyr = finYr.startdt.Year;
                int billmonth = finYr.startdt.Month;
                string strMonth = billyr.ToString() + billmonth.ToString();

                List<PaymentCollectionConsumerWiseViewModel> paymentCollectionConsumerWiseViewModels =
                   await (
                          from payc in _context.Monthlypaymentprocesses
                          join pc in _context.Paymentcollections on payc.Paymentcollectionid equals pc.Paymentcollectionid
                          join con in _context.Consumers on pc.Consumerid equals con.Consumerid
                          join bg in _context.Billinggroups on pc.Billinggroupid equals bg.Billinggroupid
                          where pc.Paymentcollectionyear == billyr && pc.Paymentcollectionmonth == billmonth && pc.Billinggroupid == billingGroup
                          select new PaymentCollectionConsumerWiseViewModel
                          {
                              Consumerid = pc.Consumerid,
                              ConsumerNo = con.ConsumerNo,
                              Consumername = con.Fullname,
                              OldConsumerid = con.Prvconsumerid,
                              Billinggroupid = pc.Billinggroupid,
                              Billinggroupdesc = bg.Billinggrouplongdesc,
                              Payableamount = payc.Payableamount,
                              Paidamount = payc.Paidamount,
                              Adjustmentamount = payc.Totaladjustmentamount,
                              Processingdate = payc.Paymentprocessdate,
                              BillId = pc.Billrefid ?? 0
                          }).ToListAsync();

                if (paymentCollectionConsumerWiseViewModels != null && paymentCollectionConsumerWiseViewModels.Count == 0)
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<PaymentCollectionConsumerWiseViewModel>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }


                return Ok(new
                {

                    Data = paymentCollectionConsumerWiseViewModels,
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetConsumerWisePaymentCollection");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<PaymentCollectionConsumerWiseViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        /// <summary>
        /// GetAreaWiseBillPaymentSummaryData
        /// </summary>
        /// <param name="billYear"></param>
        /// <param name="billMonth"></param>
        /// <param name="billGroupId"></param>
        /// <returns></returns>
        [HttpPost, Route("GetBillPaymentSummaryData")]
        public async Task<IActionResult> GetBillPaymentSummaryData(BillPaymentSummaryReportParams pRParams)
        {
            try
            {
                List<BillPaymentSummaryReportViewModel> lstPRViewModels = new List<BillPaymentSummaryReportViewModel>();
                List<PaymentReceivableReportViewModel> lstPRViewSubDivModels = new List<PaymentReceivableReportViewModel>();

                StringBuilder htmlBuilder = new StringBuilder();
                string strDivName = string.Empty;
                int? intDivId = 0;
               
                int billyr = pRParams.Year;
                int billmonth = pRParams.Month;

                if (pRParams != null && billmonth != null && billyr != null)
                {
                    var totConsumers = (from c in _context.Consumers
                                        where c.Adminhierarchyid == pRParams.DivisionId && c.Adminhierarchyid == pRParams.SubDivisionId
                                        select c.Consumerid).ToList();
                    var totConsumersBilled = (from tmp in _context.BillingHeaders
                                              where tmp.BillStatus == "Processed"
                                              select tmp.ConsumerId).Distinct().ToList();
                    var totPaidConsumers = (from pc in _context.Paymentcollections
                                            where pc.Paymentcollectionmonth == billmonth && pc.Paymentcollectionyear == billyr
                                            && pc.Divisionid == pRParams.DivisionId && pc.Subdivisionid == pRParams.SubDivisionId
                                            select pc.Consumerid)
                                        .Distinct().ToList();
                    if (pRParams.DivisionId > 0)
                    {
                        lstPRViewModels = await (
                           from pc in _context.Paymentcollections
                           join mpp in _context.Monthlypaymentprocesses on pc.Paymentcollectionid equals mpp.Paymentcollectionid
                           join mppd in _context.Monthlypaymentprocessdetails on mpp.Monthlypaymentprocessid equals mppd.Monthlypaymentprocessid
                           join div in _context.Adminhierarchies on pc.Divisionid equals div.Adminhierarchyid
                           join tc in _context.Tariffcomponents on mppd.Tariffcomponentid equals tc.TariffComponentId
                           where pc.Paymentcollectionyear == pRParams.Year && pc.Paymentcollectionmonth == pRParams.Month && pc.Divisionid == pRParams.DivisionId
                           group new { div, tc, mppd } by new
                           {
                               div.Adminhierarchyid,
                               div.Adminhierarchyshortdesc,
                               tc.TariffComponentId,
                               tc.TariffComponentShortDesc
                           } into comwindow
                           orderby comwindow.Key.Adminhierarchyshortdesc, comwindow.Key.TariffComponentShortDesc
                           select new BillPaymentSummaryReportViewModel
                           {
                               DivisionId = comwindow.Key.Adminhierarchyid,
                               DivisionDesc = comwindow.Key.Adminhierarchyshortdesc,
                               TariffComponentId = comwindow.Key.TariffComponentId,
                               TariffComponentDesc = comwindow.Key.TariffComponentShortDesc,
                               //Precedenceno = comwindow.Key.Precedenceno ?? 0,
                               ComponentBilledAmount = comwindow.Sum(c => c.mppd.Componentamount) ?? 0,
                               ComponentReceivedAmount = comwindow.Sum(c => c.mppd.Componentpaidamount) ?? 0

                           }).ToListAsync();

                        #region HTML Print
                        var distinctComponent = lstPRViewModels.Select(a => new { a.TariffComponentDesc, a.DivisionId, a.TariffComponentId }).Distinct().OrderBy(b => b.TariffComponentDesc).ToList();
                        if (distinctComponent != null && distinctComponent.Count > 0)
                        {
                            if (pRParams != null && pRParams.StartDate != null && pRParams.EndDate != null)
                            {
                                int i = 0;
                                htmlBuilder.Append("<!DOCTYPE html><html xmlns='http://www.w3.org/1999/xhtml'><head>    <title>PayableReceivable Report</title>    <link href='https://wss.mahadiscom.in/wss/css/wss.css' rel='stylesheet' type='text/css' />    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />    <meta name='Referrer-Policy' content='no-referrer | same-origin' />    <style type='text/css'>        @media print {            .printButtonContainer {                display: none;            }        }        .printButtonContainer {            margin: 0px auto;            width: 700px;            text-align: right;        }        body {            background-image: none;            background-color: transparent;        }        .left_right_container .table_border_2 td.grey_bg_normal {            font-weight: normal;            background-color: #EAEAEC;        }        .left_right_container .table_border_2 td {            font-size: 11px        }        div,        td {            font-family: Arial, Verdana;        }        span.red,        span.red a {            color: red;            text-decoration: none;        }        .W700 {            text-align: center;        }        .W700 a {            color: #000;            text-decoration: none        }        .new_bill_container {            border: 1px solid #686868;            width: 730px;            margin: 0px auto;            padding: 10px 0px;        }        /* style sheet for 'A4' printing */        @page {            size: A4 portrait;            margin: 1.0cm;        }    </style></head><body class='abc'>    <table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>                <tr>            <td align='center'>                <h1>Esyasoft</h1>            </td>        </tr>    </table> ");
                                htmlBuilder.Append($"<div class='new_bill_container' style='width:930px'>        <div align='center' class='printButtonContainer' style='width:900px'>Year: {pRParams.Year} Month: {pRParams.MonthName}<button type='button' onclick='window.print();'><span><em>Print                        / Download</em></span></button></div>        <form name='electricityBillForm' method='post' action='wss' id='electricityBillForm'>            <div class='left_right_container' style='width:900px'>                <div class=''>                    <div class='table_container'> ");
                                htmlBuilder.Append("<table width='100%' border='1' cellspacing='0' cellpadding='3' class='table_border_2'>");
                                htmlBuilder.Append("<td align='left'><b>Division</b></td>");
                                htmlBuilder.Append("<td align='left'><b>Sub Division</b></td>");
                                htmlBuilder.Append("<td align='left'><b>Total No of Consumers</b></td>");
                                htmlBuilder.Append("<td align='left'><b>Total No of Consumers Billed</b></td>");
                                htmlBuilder.Append("<td align='left'><b>Total Amount Billed</b></td>");
                                foreach (var item in distinctComponent)
                                {
                                    htmlBuilder.Append($"<td align='center'><b>{item.TariffComponentDesc} Billed</b></td>");
                                }
                                htmlBuilder.Append("<td align='left'><b>Total No of Consumers Paid</b></td>");
                                htmlBuilder.Append("<td align='left'><b>Total Amount Received</b></td>");
                                foreach (var item in distinctComponent)
                                {
                                    htmlBuilder.Append($"<td align='center' ><b>{item.TariffComponentDesc} Received</b></td>");
                                }
                                htmlBuilder.Append("</tr>");

                                htmlBuilder.Append("<tr>");
                                foreach (var item in lstPRViewModels)
                                {
                                    htmlBuilder.Append($"<td>{item.DivisionDesc}</td>");
                                    htmlBuilder.Append($"<td>{item.SubDivisionDesc}</td>");
                                    htmlBuilder.Append($"<td>{totConsumers}</td>");
                                    htmlBuilder.Append($"<td>{totConsumersBilled}</td>");
                                    htmlBuilder.Append($"<td>{item.ComponentBilledAmount}</td>");                                    
                                }
                                htmlBuilder.Append("</tr>");
                            }
                        }
                        #endregion
                    }
                }
                else
                {
                    return NotFound(new
                    {
                        Data = "Please select Start Date and End Date",
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
                return Ok(new
                {
                    Data = htmlBuilder.ToString(),
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetBillPaymentSummaryData");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<Monthlypaymentprocess>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpPost, Route("GetPaymentReportConsumerByParams")]
        public async Task<IActionResult> GetPaymentReportConsumerByParams(PaymentProcessReport paymentProcessReport)
        {
            var (consumerReport, total) = await _paymentReportService.GetConsumerPaymentReportByParams(paymentProcessReport);
            return Ok(ApiResponse<ConsumerWisePaymentReport>.SuccessResponse(consumerReport, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("GetAreaPaymentReportByParams")]
        public async Task<IActionResult> GetAreaPaymentReportByParams(PaymentProcessReport paymentProcessReport)
        {
            var (areaReport, total) = await _paymentReportService.GetAreaPaymentReportByParams(paymentProcessReport);
            return Ok(ApiResponse<AreaWisePaymentReport>.SuccessResponse(areaReport, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("GetPaymentModeReportByParams")]
        public async Task<IActionResult> GetPaymentModeReportByParams(PaymentProcessReport paymentProcessReport)
        {
            var (paymentModeodeReport, total) = await _paymentReportService.GetPaymentModeReportByParams(paymentProcessReport);
            return Ok(ApiResponse<PaymentModeReportViewModel>.SuccessResponse(paymentModeodeReport, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("AreaWisePaymentExport")]
        public async Task<IActionResult> AreaWisePaymentExport(string exportType, PaymentProcessReport paymentProcessReport)
        {
            if (!exportType.Equals(ExportType.Excel.ToString()) && !exportType.Equals(ExportType.Csv.ToString()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _paymentReportService.AreaWisePaymentExport(exportType, paymentProcessReport);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost("ConsumerWisePaymentExport")]
        public async Task<IActionResult> ConsumerWisePaymentExport(string exportType, PaymentProcessReport paymentProcessReport)
        {
            if (!exportType.Equals(ExportType.Excel.ToString()) && !exportType.Equals(ExportType.Csv.ToString()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _paymentReportService.ConsumerWisePaymentExport(exportType, paymentProcessReport);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("PaymentCancellationDetailReport")]
        public async Task<IActionResult> PaymentCancellationDetailReport(PaymentCancellationReport paymentCancellationReport)
        {
            var (list, total) = await _paymentReportService.PaymentCancellationDetailReport(paymentCancellationReport);
            return Ok(ApiResponse<PaymentCancellationReportViewModel>.SuccessResponse(list, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("PaymentCancellationSummaryReport")]
        public async Task<IActionResult> PaymentCancellationSummaryReport(PaymentCancellationReport paymentCancellationReport)
        {
            var (list, total) = await _paymentReportService.PaymentCancellationSummaryReport(paymentCancellationReport);
            return Ok(ApiResponse<PaymentCancellationSummaryReportViewModel>.SuccessResponse(list, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("CollectionBillingHeadWiseSummaryReport")]
        public async Task<IActionResult> CollectionBillingHeadWiseSummaryReport(PaymentReport paymentReport)
        {
            var (list, total) = await _paymentReportService.CollectionBillingHeadWiseSummaryReport(paymentReport);
            return Ok(ApiResponse<CollectionBillingHeadWiseSummaryReport>.SuccessResponse(list, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost, Route("CollectionBillingHeadWiseDetailReport")]
        public async Task<IActionResult> CollectionBillingHeadWiseDetailReport(PaymentReport paymentReport)
        {
            var (list, total) = await _paymentReportService.CollectionBillingHeadWiseDetailReport(paymentReport);
            return Ok(ApiResponse<CollectionBillingHeadWiseReportViewModel>.SuccessResponse(list, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("PaymentCancellationSummaryExport")]
        public async Task<IActionResult> PaymentCancellationSummaryExport(string exportType, PaymentCancellationReport paymentCancellationReport)
        {
            if (!exportType.Equals(ExportType.Excel.ToString()) && !exportType.Equals(ExportType.Csv.ToString()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _paymentReportService.PaymentCancellationSummaryExport(exportType, paymentCancellationReport);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost("PaymentCancellationDetailExport")]
        public async Task<IActionResult> PaymentCancellationDetailExport(string exportType, PaymentCancellationReport paymentCancellationReport)
        {
            if (!exportType.Equals(ExportType.Excel.ToString()) && !exportType.Equals(ExportType.Csv.ToString()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse? fileResponse = await _paymentReportService.PaymentCancellationDetailExport(exportType, paymentCancellationReport);
            if (fileResponse == null) return NoContent();

            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("ScheduleConsumerPaymentProcessing")]
        public async Task<IActionResult> ScheduleConsumerPaymentProcessing(BillGenerationScheduleParam billGenerationSchedulerParam)
        {
            try
            {
                if (billGenerationSchedulerParam.FinYearId != 0 && billGenerationSchedulerParam.billMonthId != 0
                        && billGenerationSchedulerParam.billingGroupId != 0)
                {
                    //await Task.Run(() => _paymentProcessEngine.MonthlyPaymentProcessing(billGenerationSchedulerParam.FinYearId ?? 0,
                    //                                                                    billGenerationSchedulerParam.billMonthId ?? 0,
                    //                                                                    billGenerationSchedulerParam.billingGroupId));

                    return Ok(new
                    {
                        Data = "Successfully payment processed",
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = _localizer["PaymentProcessSuccess"]
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Data = Enumerable.Empty<Monthlypaymentprocess>(),
                        StatusCode = HttpStatusCode.NotFound,
                        StatusMessage = HttpStatusCode.NotFound.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PaymentProcessUnsuccess");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<Monthlypaymentprocess>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        //[HttpPost, Route("UnbilledSummaryReport")]
        //public async Task<IActionResult> UnbilledSummaryReport(UnBilledReport unBilledReport)
        //{
        //    var (list, total) = await _paymentReportService.UnbilledSummaryReport(unBilledReport);
        //    return Ok(ApiResponse<List<UnbilledSummaryReport>>.SuccessResponse(list, total, _localizer["RetrieveSuccess"]));
        //}

        [HttpPost, Route("UnbilledSummaryReport")]
        public async Task<IActionResult> UnbilledSummaryReport(SummaryReportDateParam unBilledReport)
        {
            var (list, total) = await _paymentReportService.UnbilledSummaryReport(unBilledReport);
            return Ok(ApiResponse<UnbilledSummaryReportViewModel>.SuccessResponse(list, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("UnbilledSummaryReportExport")]
        public async Task<IActionResult> UnbilledSummaryReportExport(string exportType, SummaryReportDateParam unbilledSummaryFilter)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _paymentReportService.UnbilledSummaryReportExport(exportType, unbilledSummaryFilter);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("UnbilledDetailReport")]
        public async Task<IActionResult> UnbilledDetailReport(UnBilledDetailedReportSearchParams unBilledReport)
        {
            var (data, total) = await _paymentReportService.UnbilledDetailReport(unBilledReport);
            return Ok(ApiResponse<List<UnbilledDetailReport>>.SuccessResponse(data, total, _localizer["RetrieveSuccess"]));
        }

        [HttpPost("UnbilledDetailedReportExport")]
        public async Task<IActionResult> UnbilledDetailedReportExport(string exportType, UnBilledDetailedReportSearchParams unbilledDetailedFilter)
        {
            if (!exportType.ToLower().Equals(ExportType.Excel.ToString().ToLower()) && !exportType.ToLower().Equals(ExportType.Csv.ToString().ToLower()))
                return BadRequest(_localizer["InvalidExport"]);

            FileResponse fileResponse = await _paymentReportService.UnbilledDetailedReportExport(exportType, unbilledDetailedFilter);
            return File(fileResponse.ByteArray, fileResponse.ContentType, fileResponse.FileName + fileResponse.Extension);
        }

        [HttpPost, Route("BillingSummaryReport")]
        public async Task<IActionResult> BillingSummaryReport(BillingSummaryReportParams billingSummaryReportParams)
        {
            var (list, total) = await _paymentReportService.BillingSummaryReport(billingSummaryReportParams);
            return Ok(ApiResponse<BillingSummaryReport3>.SuccessResponse(list, total, _localizer["RetrieveSuccess"]));
        }

    }
}