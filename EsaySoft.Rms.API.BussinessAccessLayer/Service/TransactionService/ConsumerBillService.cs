using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.BackgroundService;
using EsaySoft.Rms.API.Service.IService.Job;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl;
using EsaySoft.Rms.API.Utilities.Helper;
using EsaySoft.Rms.API.Utilities.Resources;
using EsaySoft.Rms.API.Utilities.Templates;
using EsaySoft.Rms.API.Utilities.VoucherGeneration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using QRCoder;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Path = System.IO.Path;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class ConsumerBillService : IConsumerBillService
    {
        private readonly IConsumerBillRepository _consumerBillRepository;
        private readonly IVoucherGeneration _voucherGeneration;
        private readonly ISignedInUserService _signedInUserService;
        private readonly ITemptransbillarchivalRepository _archivalRepository;
        private readonly IMeterreadingArchivalService _meterreadingArchivalService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IPdfGeneratorService _pdfGeneratorService;
        private readonly IFileProcessService _fileProcessService;
        private readonly ILogger<ConsumerBillService> _logger;
        private readonly string _fileStoragePath;
        private readonly string _meterBillsPath;
        private readonly IBillingHeaderRepository _billingHeaderRepository;
        private readonly int _batchDataLimit;
        private readonly IScheduleJobService _scheduleJobService;
        private readonly IProcessReadingService _queue;
        private readonly IFileZipper _fileZipper;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;
        private readonly string _meterBulkBillsPath;
        private readonly IFinancialYearService _financialYearService;
        private readonly IServiceProvider _serviceProvider;

        public ConsumerBillService(IConsumerBillRepository consumerBillRepository, ISignedInUserService signedInUserService,
            IVoucherGeneration voucherGeneration, IMeterreadingArchivalService meterreadingArchivalService, ITemptransbillarchivalRepository archivalRepository,
            IStringLocalizer<SharedResource> localizer, IPdfGeneratorService pdfGeneratorService, IFileProcessService fileProcessService,
            ILogger<ConsumerBillService> logger, IConfiguration configuration, IBillingHeaderRepository billingHeaderRepository, IScheduleJobService scheduleJobService,
            IProcessReadingService queue, IFileZipper fileZipper, IAdminHierarchyRepository adminHierarchyRepository, IFinancialYearService financialYearService, IServiceProvider serviceProvider)
        {
            _consumerBillRepository = consumerBillRepository;
            _voucherGeneration = voucherGeneration;
            _signedInUserService = signedInUserService;
            _archivalRepository = archivalRepository;
            _meterreadingArchivalService = meterreadingArchivalService;
            _localizer = localizer;
            _pdfGeneratorService = pdfGeneratorService;
            _fileProcessService = fileProcessService;
            _logger = logger;
            _fileStoragePath = configuration["FileStorage:Path"]!;
            _meterBillsPath = configuration["FileStorage:MeterBillsPath"]!;
            _billingHeaderRepository = billingHeaderRepository;
            _batchDataLimit = Convert.ToInt32(configuration["Settings:BatchDataLimit"]!);
            _scheduleJobService = scheduleJobService;
            _queue = queue;
            _fileZipper = fileZipper;
            _adminHierarchyRepository = adminHierarchyRepository;
            _meterBulkBillsPath = configuration["FileStorage:MeterBulkBillsPath"]!;
            this._financialYearService = financialYearService;
            _serviceProvider = serviceProvider;
        }
        public async Task<List<AllConsumerBillViewModel>> GetAllConsumerBill()
        {
            var allConsumerBillDetail = await _consumerBillRepository.GetAllConsumerBill();

            if (allConsumerBillDetail == null || allConsumerBillDetail.Count == 0)
            {
                return null;
            }

            return allConsumerBillDetail;
        }

        public async Task<string> GetAllConsumerBillByBillId(int billId, string filePath)
        {
            string billinfo = string.Empty;

            long billNumber = (long)billId;
            billinfo = await GenerateBillForGasPdf(billNumber, filePath);

            return billinfo;
        }

        public async Task<FileFetchResult> GetBillByBillId(int billId)
        {
            var billingHeader = await _billingHeaderRepository.GetBillingHeaderByBillId(billId);

            if (billingHeader is null)
                return new FileFetchResult
                {
                    Success = false,
                    ErrorMessage = $"BillId {billId} not found."
                };

            if (string.IsNullOrWhiteSpace(billingHeader.ReceiptFilePath))
                return new FileFetchResult
                {
                    Success = false,
                    ErrorMessage = "Receipt file path is not available."
                };

            var absolutePath = _fileProcessService.GetAbsolutePath(billingHeader.ReceiptFilePath);

            if (!File.Exists(absolutePath))
                return new FileFetchResult
                {
                    Success = false,
                    ErrorMessage = "File not found on disk."
                };

            var pdfBytes = await _fileProcessService.GetFileBytesAsync(absolutePath);

            return new FileFetchResult
            {
                Success = true,
                FileBytes = pdfBytes,
                FileName = billingHeader.ReceiptFileName ?? Path.GetFileName(absolutePath)
            };
        }

        public async Task<ConsumerBillDetail> GetConsumerBillByRefId(int refId, string utilityName)
        {
            return await _consumerBillRepository.GetConsumerBillByRefId(refId, utilityName);
        }

        public async Task<BillModel> BulkBillCancellationSearch(long BillGroupId, int FinYearId, int FinYearDetailId, int[]? adminHierarchyIds, int[]? SupplyType, int[]? TarrifCode)
        {
            return await _consumerBillRepository.BulkBillCancellationSearch(BillGroupId, FinYearId, FinYearDetailId, adminHierarchyIds, SupplyType, TarrifCode);
        }

        public async Task<List<BillingConsumer>> GetConsumerForBillGenerateByParams(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            return await _consumerBillRepository.GetConsumerForBillGenerateByParams(billGenerationScheduleParam);
        }

        public async Task<List<BillingConsumer>> GetConsumerForGeneratedBillByParams(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            return await _consumerBillRepository.GetConsumerForGeneratedBillByParams(billGenerationScheduleParam);
        }

        private string GenerateBill(List<AllConsumerBillViewModel> allConsumerBillDetail, string filePath, int billId, ConsumerMeterInfolViewModel conmeterInfo)
        {
            StringBuilder htmlBuilder = new StringBuilder();
            string billNo = allConsumerBillDetail.Where(t => t.Billno == billId).Select(t => t.Billno).FirstOrDefault().ToString();
            //StreamWriter sw = new StreamWriter(filePath + @"\ViewBill" + billNo + ".html");


            long cRefId = 0;
            int iCnt = 0;
            string yearMonth = string.Empty;
            string year = string.Empty;
            string month = string.Empty;
            long consumerId = 0;
            foreach (var item in allConsumerBillDetail)
            {
                //htmlBuilder = new StringBuilder();
                //using (StreamWriter sw = new StreamWriter(filePath + @"\ViewBill" + item.Billno + ".html"))
                //{
                if (item.Billno != cRefId)
                {
                    yearMonth = allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.Yearmonth).FirstOrDefault();
                    year = yearMonth.Substring(2, 2);
                    month = new DateTime(Convert.ToInt32(yearMonth.Substring(0, 3)), Convert.ToInt32(yearMonth.Substring(4)), 1).ToString("MMM").ToUpper();
                    consumerId = allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.ConsumerId).FirstOrDefault();

                    int monthdaysCnt = DateTime.DaysInMonth(Convert.ToInt32(year), Convert.ToInt32(yearMonth.Substring(4)));

                    string bill_yr = yearMonth.Substring(0, 4);
                    string bill_month = yearMonth.Substring(4).Trim();
                    string bill_No = _voucherGeneration.BillGeneration(bill_yr, bill_month, billId, consumerId);

                    htmlBuilder.Append("<!DOCTYPE html>");
                    htmlBuilder.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                    htmlBuilder.Append("<head>");
                    htmlBuilder.Append("<title>LT E-Bill</title>");
                    htmlBuilder.Append("<link href='https://wss.mahadiscom.in/wss/css/wss.css' rel='stylesheet' type='text/css'/>");
                    htmlBuilder.Append("<meta http-equiv='Content-Type' content='text/html; charset=utf-8'/>");
                    htmlBuilder.Append("<meta name='Referrer-Policy' content='no-referrer | same-origin'/>");
                    htmlBuilder.Append("<style type='text/css'>");
                    htmlBuilder.Append("@media print {");
                    htmlBuilder.Append(".printButtonContainer {display:none;}");
                    htmlBuilder.Append("}");
                    htmlBuilder.Append(".printButtonContainer {");
                    htmlBuilder.Append("margin: 0px auto;");
                    htmlBuilder.Append("width: 700px;");
                    htmlBuilder.Append("text-align:right;");
                    htmlBuilder.Append("}");
                    htmlBuilder.Append("body {");
                    htmlBuilder.Append("background-image:none;");
                    htmlBuilder.Append("background-color:transparent;");
                    htmlBuilder.Append("}");
                    htmlBuilder.Append(".left_right_container .table_border_2 td.grey_bg_normal {font-weight:normal; background-color:#EAEAEC;}");
                    htmlBuilder.Append(".left_right_container .table_border_2 td {font-size:11px}");
                    htmlBuilder.Append("div, td {font-family:Arial,Verdana;}");
                    htmlBuilder.Append("span.red, span.red a {color:red; text-decoration:none;}");
                    htmlBuilder.Append(".W700 {text-align:center;}");
                    htmlBuilder.Append(".W700 a {color:#000; text-decoration:none}");
                    htmlBuilder.Append(".new_bill_container {border:1px solid #686868; width:730px; margin:0px auto; padding:10px 0px;}");
                    htmlBuilder.Append("/* style sheet for 'A4' printing */");
                    htmlBuilder.Append("@page {");
                    htmlBuilder.Append("size: A4 portrait;");
                    htmlBuilder.Append("margin: 1.0cm;");
                    htmlBuilder.Append("}");
                    htmlBuilder.Append("</style>");
                    htmlBuilder.Append("</head>");
                    htmlBuilder.Append("");
                    htmlBuilder.Append("<body>");
                    htmlBuilder.Append("<table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr><td align='center'><h1>Maharashtra State Electricity Distribution Co. Ltd.</h1></td></tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("");
                    htmlBuilder.Append("");
                    htmlBuilder.Append("<div class='new_bill_container'>");
                    htmlBuilder.Append("<!-- page content starts -->");
                    htmlBuilder.Append("<!-- Content Container starts here -->");
                    htmlBuilder.Append("<div align='center' class='printButtonContainer'><button type='button' onclick='window.print();'><span><em>Print / Download</em></span></button></div>");
                    htmlBuilder.Append("<form name='electricityBillForm' method='post' action='wss' id='electricityBillForm'>");
                    htmlBuilder.Append("<div>");
                    htmlBuilder.Append("<input type='hidden' name='__VIEWSTATE' id='__VIEWSTATE' value='/wEPDwULLTEzMDQwOTA4MTBkZGRSuplau+SMAb/HGaYnJyMfu3FdfBz8upDg/0Bek6jE' />");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='left_right_container'>");
                    htmlBuilder.Append("<div class='left_side'>");
                    htmlBuilder.Append("<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Bill No.</td>");
                    htmlBuilder.Append($"<td><label id='billingUnit'>{bill_No}</label><label id='Bu1'></label></td>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Bill of Supply For</td>");
                    htmlBuilder.Append($"<td><label id='billMonth'>{month}-{year}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Consumer No:</td>");
                    htmlBuilder.Append($"<td><label id='consumerNumber1'>{allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.Consumernumber).FirstOrDefault()}</label></td>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Old Consumer No:</td>");
                    htmlBuilder.Append("<td><label id='oldConsumerNumber'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' ><b>Name:</b></td>");
                    htmlBuilder.Append($"<td colspan='3' align='left' ><label id='consumerName'>{allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.Consumername).FirstOrDefault()}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' ><b>Address:</b></td>");
                    htmlBuilder.Append($"<td align='left'  colspan='3'>{allConsumerBillDetail.Where(t => t.Billno == item.Billno).Select(t => t.ConsumerAddress).FirstOrDefault()}");
                    htmlBuilder.Append("</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='red_note'>");
                    htmlBuilder.Append("<span class='red'>* For any queries on this bill please contact <strong><label id='mailBu'></label></strong></span>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='table_container'>");
                    htmlBuilder.Append("<table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>PC/MR/Route Sequence</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg_light'><label id='processingCycle'></label>4/ 24-4085-0094 <label id='pcmrrouteSequence'></label></td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'><b>Tariff</b></td>");
                    htmlBuilder.Append($"<td align='center' class='grey_bg_light'><label id='tariff'>{conmeterInfo.Tariff}</label></td>");
                    htmlBuilder.Append("<td  align='center' class='grey_bg'>Category</td>");
                    htmlBuilder.Append($"<td align='center' class='grey_bg_light'><label id='category'>{conmeterInfo.Category}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>DTC:</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg_light'><label id='DTC'>4745088</label></td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Conn. Load</td>");
                    htmlBuilder.Append($"<td align='center' class='grey_bg_light'><label id='connectedLoad'>{Math.Round(conmeterInfo.ConLoad, 2)}</label></td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Duty</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg_light'><label id='duty'>01</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Pole No:</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg_light'><label id='poleNumber'>000000</label></td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Sanct. Load</td>");
                    htmlBuilder.Append($"<td align='center' class='grey_bg_light'><label id='sanctionLoad'>{Math.Round(conmeterInfo.SancLoad, 2)}</label></td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Supply Date</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg_light'><label id='supplyDate'>04-NOV-2023</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='table_container'>");
                    htmlBuilder.Append("<table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Meter No.</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Current Reading</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Previous Reading</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>MF</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Unit</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Adj. Unit</td>");
                    htmlBuilder.Append("<td align='center' class='grey_bg'>Total</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append($"<td align='center'><label id='meterNumber1'>{conmeterInfo.MeterNo}</label></td>");
                    htmlBuilder.Append($"<td align='center'><label id='currentReading1'>{Math.Round(conmeterInfo.CurrentReading, 2)}</label></td>");
                    htmlBuilder.Append($"<td align='center'><label id='previouReading1'>{Math.Round(conmeterInfo.PreviousReading, 2)}</label></td>");
                    htmlBuilder.Append("<td align='center'><label id='MF1'></label></td>");
                    htmlBuilder.Append($"<td align='center'><label id='unit1'>{Math.Round(conmeterInfo.CurrentConsumption, 2)}</label></td>");
                    htmlBuilder.Append("<td align='center'><label id='adjustmentUnit1'></label></td>");
                    htmlBuilder.Append($"<td align='center'><label id='total1'>{Math.Round(conmeterInfo.CurrentConsumption, 2)}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='center'><label id='meterNumber2'></label></td>");
                    htmlBuilder.Append("<td align='center'><label id='currentReading2'></label></td>");
                    htmlBuilder.Append("<td align='center'><label id='previouReading2'></label></td>");
                    htmlBuilder.Append("<td align='center'><label id='MF2'></label></td>");
                    htmlBuilder.Append("<td align='center'><label id='unit2'></label></td>");
                    htmlBuilder.Append("<td align='center'><label id='adjustmentUnit2'></label></td>");
                    htmlBuilder.Append("<td align='center'><label id='total2'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='table_container'>");
                    htmlBuilder.Append("<table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td colspan='3' class='center grey_bg'>Security Deposit</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' >Arrears: <label id='securityDepositArrears'></label></td>");
                    htmlBuilder.Append("<td align='left' >Held: <label id='securityDepositHeld'></label></td>");
                    htmlBuilder.Append("<td align='left' >Demanded: <label id='securityDepositDemanded'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='table_container'>");
                    htmlBuilder.Append("<label id='numberOfMonths'>");
                    htmlBuilder.Append("</label>");
                    htmlBuilder.Append("<br />");
                    htmlBuilder.Append("<label id='lblGSTIN'>");
                    htmlBuilder.Append("</label>");
                    htmlBuilder.Append("");
                    htmlBuilder.Append("<label id='lblHSN'>");
                    htmlBuilder.Append("</label>");
                    htmlBuilder.Append("");
                    htmlBuilder.Append("Receipts considered up-to <label id='cutOfDate'></label> <br />");
                    htmlBuilder.Append("Meter status:<label id='meterStatus'></label> <br />");
                    htmlBuilder.Append("<label id='message'></label>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='table_container'>");
                    htmlBuilder.Append("<table id='tblQRCode' width='100%' border='0' cellspacing='0' cellpadding='0'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'>Scan this QR Code with BHIM App for UPI Payment</td>");
                    htmlBuilder.Append("<td align='right'><?xml version='1.0' encoding='utf-8'?><svg width='200' height='200' viewBox='0 0 200 200' xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' xmlns:ev='http://www.w3.org/2001/xml-events'><rect x='0' y='0' width='264' height='264' fill='#ffffff'/><defs><rect id='p' width='8' height='8'/></defs><g fill='#000000'><use xlink:href='#p' x='32' y='32'/><use xlink:href='#p' x='32' y='40'/><use xlink:href='#p' x='32' y='48'/><use xlink:href='#p' x='32' y='56'/><use xlink:href='#p' x='32' y='64'/><use xlink:href='#p' x='32' y='72'/><use xlink:href='#p' x='32' y='80'/><use xlink:href='#p' x='32' y='96'/><use xlink:href='#p' x='32' y='104'/><use xlink:href='#p' x='32' y='136'/><use xlink:href='#p' x='32' y='152'/><use xlink:href='#p' x='32' y='176'/><use xlink:href='#p' x='32' y='184'/><use xlink:href='#p' x='32' y='192'/><use xlink:href='#p' x='32' y='200'/><use xlink:href='#p' x='32' y='208'/><use xlink:href='#p' x='32' y='216'/><use xlink:href='#p' x='32' y='224'/><use xlink:href='#p' x='40' y='32'/><use xlink:href='#p' x='40' y='80'/><use xlink:href='#p' x='40' y='96'/><use xlink:href='#p' x='40' y='120'/><use xlink:href='#p' x='40' y='128'/><use xlink:href='#p' x='40' y='144'/><use xlink:href='#p' x='40' y='160'/><use xlink:href='#p' x='40' y='176'/><use xlink:href='#p' x='40' y='224'/><use xlink:href='#p' x='48' y='32'/><use xlink:href='#p' x='48' y='48'/><use xlink:href='#p' x='48' y='56'/><use xlink:href='#p' x='48' y='64'/><use xlink:href='#p' x='48' y='80'/><use xlink:href='#p' x='48' y='96'/><use xlink:href='#p' x='48' y='128'/><use xlink:href='#p' x='48' y='136'/><use xlink:href='#p' x='48' y='152'/><use xlink:href='#p' x='48' y='176'/><use xlink:href='#p' x='48' y='192'/><use xlink:href='#p' x='48' y='200'/><use xlink:href='#p' x='48' y='208'/><use xlink:href='#p' x='48' y='224'/><use xlink:href='#p' x='56' y='32'/><use xlink:href='#p' x='56' y='48'/><use xlink:href='#p' x='56' y='56'/><use xlink:href='#p' x='56' y='64'/><use xlink:href='#p' x='56' y='80'/><use xlink:href='#p' x='56' y='104'/><use xlink:href='#p' x='56' y='112'/><use xlink:href='#p' x='56' y='128'/><use xlink:href='#p' x='56' y='144'/><use xlink:href='#p' x='56' y='160'/><use xlink:href='#p' x='56' y='176'/><use xlink:href='#p' x='56' y='192'/><use xlink:href='#p' x='56' y='200'/><use xlink:href='#p' x='56' y='208'/><use xlink:href='#p' x='56' y='224'/><use xlink:href='#p' x='64' y='32'/><use xlink:href='#p' x='64' y='48'/><use xlink:href='#p' x='64' y='56'/><use xlink:href='#p' x='64' y='64'/><use xlink:href='#p' x='64' y='80'/><use xlink:href='#p' x='64' y='96'/><use xlink:href='#p' x='64' y='112'/><use xlink:href='#p' x='64' y='136'/><use xlink:href='#p' x='64' y='144'/><use xlink:href='#p' x='64' y='152'/><use xlink:href='#p' x='64' y='160'/><use xlink:href='#p' x='64' y='176'/><use xlink:href='#p' x='64' y='192'/><use xlink:href='#p' x='64' y='200'/><use xlink:href='#p' x='64' y='208'/><use xlink:href='#p' x='64' y='224'/><use xlink:href='#p' x='72' y='32'/><use xlink:href='#p' x='72' y='80'/><use xlink:href='#p' x='72' y='96'/><use xlink:href='#p' x='72' y='104'/><use xlink:href='#p' x='72' y='120'/><use xlink:href='#p' x='72' y='176'/><use xlink:href='#p' x='72' y='224'/><use xlink:href='#p' x='80' y='32'/><use xlink:href='#p' x='80' y='40'/><use xlink:href='#p' x='80' y='48'/><use xlink:href='#p' x='80' y='56'/><use xlink:href='#p' x='80' y='64'/><use xlink:href='#p' x='80' y='72'/><use xlink:href='#p' x='80' y='80'/><use xlink:href='#p' x='80' y='96'/><use xlink:href='#p' x='80' y='112'/><use xlink:href='#p' x='80' y='128'/><use xlink:href='#p' x='80' y='144'/><use xlink:href='#p' x='80' y='160'/><use xlink:href='#p' x='80' y='176'/><use xlink:href='#p' x='80' y='184'/><use xlink:href='#p' x='80' y='192'/><use xlink:href='#p' x='80' y='200'/><use xlink:href='#p' x='80' y='208'/><use xlink:href='#p' x='80' y='216'/><use xlink:href='#p' x='80' y='224'/><use xlink:href='#p' x='88' y='96'/><use xlink:href='#p' x='88' y='120'/><use xlink:href='#p' x='88' y='128'/><use xlink:href='#p' x='88' y='160'/><use xlink:href='#p' x='96' y='48'/><use xlink:href='#p' x='96' y='80'/><use xlink:href='#p' x='96' y='88'/><use xlink:href='#p' x='96' y='96'/><use xlink:href='#p' x='96' y='112'/><use xlink:href='#p' x='96' y='120'/><use xlink:href='#p' x='96' y='144'/><use xlink:href='#p' x='96' y='160'/><use xlink:href='#p' x='96' y='168'/><use xlink:href='#p' x='96' y='176'/><use xlink:href='#p' x='96' y='184'/><use xlink:href='#p' x='96' y='192'/><use xlink:href='#p' x='96' y='208'/><use xlink:href='#p' x='96' y='216'/><use xlink:href='#p' x='96' y='224'/><use xlink:href='#p' x='104' y='32'/><use xlink:href='#p' x='104' y='48'/><use xlink:href='#p' x='104' y='56'/><use xlink:href='#p' x='104' y='72'/><use xlink:href='#p' x='104' y='88'/><use xlink:href='#p' x='104' y='112'/><use xlink:href='#p' x='104' y='144'/><use xlink:href='#p' x='104' y='160'/><use xlink:href='#p' x='104' y='168'/><use xlink:href='#p' x='104' y='176'/><use xlink:href='#p' x='104' y='184'/><use xlink:href='#p' x='104' y='208'/><use xlink:href='#p' x='104' y='224'/><use xlink:href='#p' x='112' y='40'/><use xlink:href='#p' x='112' y='48'/><use xlink:href='#p' x='112' y='56'/><use xlink:href='#p' x='112' y='64'/><use xlink:href='#p' x='112' y='80'/><use xlink:href='#p' x='112' y='88'/><use xlink:href='#p' x='112' y='96'/><use xlink:href='#p' x='112' y='104'/><use xlink:href='#p' x='112' y='152'/><use xlink:href='#p' x='112' y='168'/><use xlink:href='#p' x='112' y='176'/><use xlink:href='#p' x='112' y='192'/><use xlink:href='#p' x='112' y='208'/><use xlink:href='#p' x='120' y='40'/><use xlink:href='#p' x='120' y='56'/><use xlink:href='#p' x='120' y='96'/><use xlink:href='#p' x='120' y='104'/><use xlink:href='#p' x='120' y='120'/><use xlink:href='#p' x='120' y='136'/><use xlink:href='#p' x='120' y='144'/><use xlink:href='#p' x='120' y='160'/><use xlink:href='#p' x='120' y='168'/><use xlink:href='#p' x='120' y='184'/><use xlink:href='#p' x='120' y='200'/><use xlink:href='#p' x='120' y='208'/><use xlink:href='#p' x='120' y='224'/><use xlink:href='#p' x='128' y='32'/><use xlink:href='#p' x='128' y='40'/><use xlink:href='#p' x='128' y='48'/><use xlink:href='#p' x='128' y='80'/><use xlink:href='#p' x='128' y='88'/><use xlink:href='#p' x='128' y='128'/><use xlink:href='#p' x='128' y='136'/><use xlink:href='#p' x='128' y='144'/><use xlink:href='#p' x='128' y='152'/><use xlink:href='#p' x='128' y='192'/><use xlink:href='#p' x='128' y='200'/><use xlink:href='#p' x='128' y='208'/><use xlink:href='#p' x='128' y='216'/><use xlink:href='#p' x='136' y='72'/><use xlink:href='#p' x='136' y='88'/><use xlink:href='#p' x='136' y='112'/><use xlink:href='#p' x='136' y='136'/><use xlink:href='#p' x='136' y='152'/><use xlink:href='#p' x='136' y='176'/><use xlink:href='#p' x='136' y='200'/><use xlink:href='#p' x='136' y='216'/><use xlink:href='#p' x='144' y='32'/><use xlink:href='#p' x='144' y='40'/><use xlink:href='#p' x='144' y='48'/><use xlink:href='#p' x='144' y='56'/><use xlink:href='#p' x='144' y='72'/><use xlink:href='#p' x='144' y='80'/><use xlink:href='#p' x='144' y='96'/><use xlink:href='#p' x='144' y='144'/><use xlink:href='#p' x='144' y='152'/><use xlink:href='#p' x='144' y='160'/><use xlink:href='#p' x='144' y='168'/><use xlink:href='#p' x='144' y='208'/><use xlink:href='#p' x='144' y='216'/><use xlink:href='#p' x='144' y='224'/><use xlink:href='#p' x='152' y='32'/><use xlink:href='#p' x='152' y='40'/><use xlink:href='#p' x='152' y='48'/><use xlink:href='#p' x='152' y='64'/><use xlink:href='#p' x='152' y='72'/><use xlink:href='#p' x='152' y='120'/><use xlink:href='#p' x='152' y='152'/><use xlink:href='#p' x='152' y='160'/><use xlink:href='#p' x='152' y='176'/><use xlink:href='#p' x='152' y='224'/><use xlink:href='#p' x='160' y='40'/><use xlink:href='#p' x='160' y='72'/><use xlink:href='#p' x='160' y='80'/><use xlink:href='#p' x='160' y='104'/><use xlink:href='#p' x='160' y='128'/><use xlink:href='#p' x='160' y='136'/><use xlink:href='#p' x='160' y='160'/><use xlink:href='#p' x='160' y='168'/><use xlink:href='#p' x='160' y='176'/><use xlink:href='#p' x='160' y='184'/><use xlink:href='#p' x='160' y='192'/><use xlink:href='#p' x='160' y='200'/><use xlink:href='#p' x='160' y='208'/><use xlink:href='#p' x='160' y='216'/><use xlink:href='#p' x='160' y='224'/><use xlink:href='#p' x='168' y='96'/><use xlink:href='#p' x='168' y='104'/><use xlink:href='#p' x='168' y='112'/><use xlink:href='#p' x='168' y='136'/><use xlink:href='#p' x='168' y='152'/><use xlink:href='#p' x='168' y='160'/><use xlink:href='#p' x='168' y='192'/><use xlink:href='#p' x='168' y='224'/><use xlink:href='#p' x='176' y='32'/><use xlink:href='#p' x='176' y='40'/><use xlink:href='#p' x='176' y='48'/><use xlink:href='#p' x='176' y='56'/><use xlink:href='#p' x='176' y='64'/><use xlink:href='#p' x='176' y='72'/><use xlink:href='#p' x='176' y='80'/><use xlink:href='#p' x='176' y='96'/><use xlink:href='#p' x='176' y='104'/><use xlink:href='#p' x='176' y='120'/><use xlink:href='#p' x='176' y='128'/><use xlink:href='#p' x='176' y='136'/><use xlink:href='#p' x='176' y='144'/><use xlink:href='#p' x='176' y='160'/><use xlink:href='#p' x='176' y='176'/><use xlink:href='#p' x='176' y='192'/><use xlink:href='#p' x='176' y='208'/><use xlink:href='#p' x='176' y='224'/><use xlink:href='#p' x='184' y='32'/><use xlink:href='#p' x='184' y='80'/><use xlink:href='#p' x='184' y='128'/><use xlink:href='#p' x='184' y='152'/><use xlink:href='#p' x='184' y='160'/><use xlink:href='#p' x='184' y='192'/><use xlink:href='#p' x='184' y='200'/><use xlink:href='#p' x='184' y='224'/><use xlink:href='#p' x='192' y='32'/><use xlink:href='#p' x='192' y='48'/><use xlink:href='#p' x='192' y='56'/><use xlink:href='#p' x='192' y='64'/><use xlink:href='#p' x='192' y='80'/><use xlink:href='#p' x='192' y='112'/><use xlink:href='#p' x='192' y='144'/><use xlink:href='#p' x='192' y='160'/><use xlink:href='#p' x='192' y='168'/><use xlink:href='#p' x='192' y='176'/><use xlink:href='#p' x='192' y='184'/><use xlink:href='#p' x='192' y='192'/><use xlink:href='#p' x='192' y='200'/><use xlink:href='#p' x='192' y='208'/><use xlink:href='#p' x='192' y='224'/><use xlink:href='#p' x='200' y='32'/><use xlink:href='#p' x='200' y='48'/><use xlink:href='#p' x='200' y='56'/><use xlink:href='#p' x='200' y='64'/><use xlink:href='#p' x='200' y='80'/><use xlink:href='#p' x='200' y='136'/><use xlink:href='#p' x='200' y='144'/><use xlink:href='#p' x='200' y='176'/><use xlink:href='#p' x='200' y='208'/><use xlink:href='#p' x='208' y='32'/><use xlink:href='#p' x='208' y='48'/><use xlink:href='#p' x='208' y='56'/><use xlink:href='#p' x='208' y='64'/><use xlink:href='#p' x='208' y='80'/><use xlink:href='#p' x='208' y='96'/><use xlink:href='#p' x='208' y='104'/><use xlink:href='#p' x='208' y='112'/><use xlink:href='#p' x='208' y='168'/><use xlink:href='#p' x='208' y='200'/><use xlink:href='#p' x='208' y='208'/><use xlink:href='#p' x='216' y='32'/><use xlink:href='#p' x='216' y='80'/><use xlink:href='#p' x='216' y='104'/><use xlink:href='#p' x='216' y='112'/><use xlink:href='#p' x='216' y='128'/><use xlink:href='#p' x='216' y='136'/><use xlink:href='#p' x='216' y='144'/><use xlink:href='#p' x='216' y='160'/><use xlink:href='#p' x='216' y='176'/><use xlink:href='#p' x='216' y='216'/><use xlink:href='#p' x='216' y='224'/><use xlink:href='#p' x='224' y='32'/><use xlink:href='#p' x='224' y='40'/><use xlink:href='#p' x='224' y='48'/><use xlink:href='#p' x='224' y='56'/><use xlink:href='#p' x='224' y='64'/><use xlink:href='#p' x='224' y='72'/><use xlink:href='#p' x='224' y='80'/><use xlink:href='#p' x='224' y='104'/><use xlink:href='#p' x='224' y='112'/><use xlink:href='#p' x='224' y='128'/><use xlink:href='#p' x='224' y='136'/><use xlink:href='#p' x='224' y='144'/><use xlink:href='#p' x='224' y='152'/><use xlink:href='#p' x='224' y='160'/><use xlink:href='#p' x='224' y='176'/><use xlink:href='#p' x='224' y='184'/><use xlink:href='#p' x='224' y='192'/><use xlink:href='#p' x='224' y='208'/><use xlink:href='#p' x='224' y='224'/></g><g></g></svg></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td colspan='2'>या QR कोडमध्ये अंतिम दिनांकापर्यंत देय असलेली रक्कम औनलाईन व्यवहार शुल्कासहित समाविष्ट आहे. QR कोडद्वारे भरणा केल्यास, भरणा दिनांकानुसार लागू असलेली तत्पर देयक भरणा सूट किवा विलंब आकार पुढील देयकात समाविष्ट करण्यात येईल.</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='right_side'>");
                    htmlBuilder.Append("<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  width='120' class='grey_bg'>Bill Date:</td>");
                    htmlBuilder.Append($"<td align='center'> <label id='billDate'>10-{month}-{year}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Bill Period:</td>");
                    htmlBuilder.Append($"<td align='center'> <label id='billDateFrom'></label>01-{month}-{year} to {monthdaysCnt}-{month}-{year}<label id='billDateTo'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td width='120'>&nbsp;</td>");
                    htmlBuilder.Append("<td class='center'>&nbsp;</td>");
                    htmlBuilder.Append("<td class='grey_bg_normal right'>Rs. Ps.</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Due Date:</td>");
                    htmlBuilder.Append($"<td class='center'> <label id='billDueDate1'>{"20"}-{month}-{year}</label></td>");
                    htmlBuilder.Append("<td class='right'><strong> <label id='roundBill1'></label></strong></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>If Paid by this Date:</td>");
                    htmlBuilder.Append("<td class='center'> <label id='promptPaymentDate1'></label></td>");
                    htmlBuilder.Append($"<td class='right'><strong> <label id='netBillPPD1'>{Math.Round(item.Totalbillamount + item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))}</label></strong></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>If Paid After this Date:</td>");
                    htmlBuilder.Append("<td class='center'><label id='billDueDate2'></label></td>");
                    htmlBuilder.Append($"<td class='right'><strong><label id='netBillDPC1'>{Math.Round(item.Totalbillamount + item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))}</label></strong></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td colspan='3' class='grey_bg_normal'>*The above amount is being rounded up</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td>&nbsp;</td>");
                    htmlBuilder.Append("<td class='right'>Rs. Ps.</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                }
                else
                {
                    htmlBuilder.Append($"<td align='left' >{item.Tariffcomponentlongdesc}</td>");
                    htmlBuilder.Append($"<td class='right'><label id='fixedCharges'>{item.Totalprice.ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                }
                if (iCnt == 0)
                {
                    htmlBuilder.Append($"<td align='left' >{item.Tariffcomponentlongdesc}</td>");
                    htmlBuilder.Append($"<td class='right'><label id='fixedCharges'>{item.Totalprice.ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                }

                iCnt++;
                if (iCnt == allConsumerBillDetail.Where(t => t.Billno == item.Billno).Count())
                {
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Total</td>");
                    htmlBuilder.Append($"<td class='grey_bg right'><label id='totalAmount'>{item.Totalbillamount.ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  width='50%'>Net Arrears</td>");
                    if (item.NetArrears < 0)
                        htmlBuilder.Append($"<td class='right'><label id='netArrears'>({Math.Abs(item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))})</label></td>");
                    else
                        htmlBuilder.Append($"<td class='right'><label id='netArrears'>{item.NetArrears.ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' >Adjustments</td>");
                    htmlBuilder.Append($"<td class='right'><label id='adjustments'>{item.Adjustments.ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' >Interest Arrears</td>");
                    htmlBuilder.Append($"<td class='right'><label id='interestArrears'>{item.InterestArrears.ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' >Total Arrears</td>");
                    if (item.NetArrears < 0)
                        htmlBuilder.Append($"<td class='right'><label id='totalArrears'>({Math.Abs(item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))})</label></td>");
                    else
                        htmlBuilder.Append($"<td class='right'><label id='totalArrears'>{item.NetArrears.ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' >Net Bill Amount</td>");
                    htmlBuilder.Append($"<td class='right'><label id='netBillAmount'>{(item.Totalbillamount + item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Rounded Bill</td>");
                    htmlBuilder.Append($"<td class='grey_bg right'><label id='roundedBill'>{Math.Round(item.Totalbillamount + item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' ><b>Last Receipt Date</b></td>");
                    htmlBuilder.Append("<td class='right'><b><label id='lastRecieptDate'></label></b></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' ><b>Last Receipt Amount</b></td>");
                    htmlBuilder.Append("<td class='right'><b><label id='lastRecieptAmount'></label></b></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='gey_box' style='border:solid 2px'>");
                    htmlBuilder.Append("DPC:<label id='DPC'></label><br />");
                    htmlBuilder.Append("After this date: <label id='billDueDate3'></label><br />");
                    htmlBuilder.Append("Pay <span class='red'>Rs. <label id='cnetBillDPC'></label></span><br />");
                    htmlBuilder.Append("");
                    htmlBuilder.Append("Prompt Payment Discount: Rs.<label id='promtPaymentDiscount'></label>,if bill is");
                    htmlBuilder.Append("paid on or before <label id='promptPaymentDate2'></label>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='clear'></div>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='W700'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr class='center' >");
                    htmlBuilder.Append("<td  align='center' >* For queries related to your online payment transactions, please contact <strong>helpdesk_pg@mahadiscom.in</strong>");
                    htmlBuilder.Append("<br />Any unauthorised changes made in this bill will lead to non-acceptance of the bill.");
                    htmlBuilder.Append("</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='left_right_container'>");
                    htmlBuilder.Append("<div class='left_side'>");
                    htmlBuilder.Append("<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='center'  class='grey_bg'>Billing Unit:</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='Bu2'></label></td>");
                    htmlBuilder.Append("<td align='center'  class='grey_bg'>Consumer No:</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='consumerNumber2'></label></td>");
                    htmlBuilder.Append("<td class='grey_bg'>PC:</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='processingCycle1'></label></td>");
                    htmlBuilder.Append("<td class='grey_bg'>Tariff:</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='tariff1'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append($"<td align='center' >{conmeterInfo.BillingGrp}</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='Bu2'></label></td>");
                    htmlBuilder.Append($"<td align='center'>{consumerId}</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='consumerNumber2'></label></td>");
                    htmlBuilder.Append("<td class='grey_bg'></td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='processingCycle1'></label></td>");
                    htmlBuilder.Append($"<td >{conmeterInfo.Tariff}</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='tariff1'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table></div>");
                    htmlBuilder.Append("<div class='table_container'>");
                    htmlBuilder.Append("<table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' class='grey_bg'>Instructions for Cheque payment:</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left' ><ul>");
                    htmlBuilder.Append("<li >Cheque should be a/c payee only.</li>");
                    htmlBuilder.Append("<li>Cheque should be payable in name of 'MSEDCL', and issued by local bank.</li>");
                    htmlBuilder.Append("<li>Please attach bill with the Cheque and do not staple them.</li>");
                    htmlBuilder.Append("<li>Post dated cheque will be not accepted</li>");
                    htmlBuilder.Append("</ul></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='right_side'>");
                    htmlBuilder.Append("<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td>&nbsp;</td>");
                    htmlBuilder.Append("<td class='center'>&nbsp;</td>");
                    htmlBuilder.Append("<td class='grey_bg_normal right'>Rs. Ps.</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Due Date:</td>");
                    htmlBuilder.Append($"<td class='center'><label id='billDueDate4'>{"20"}-{month}-{year}</label></td>");
                    htmlBuilder.Append("<td class='right'><label id='roundBill2'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>If Paid by this Date:</td>");
                    htmlBuilder.Append("<td class='center'><label id='promptPaymentDate'></label></td>");
                    htmlBuilder.Append($"<td class='right'><label id='netBillPPD2'>{Math.Round(item.Totalbillamount + item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>If Paid After this Date:</td>");
                    htmlBuilder.Append("<td class='center'><label id='billDueDate6'></label></td>");
                    htmlBuilder.Append($"<td class='right'><label id='netBillDPC2'>{Math.Round(item.Totalbillamount + item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='clear'></div>");
                    htmlBuilder.Append("<div class='separetor_line'></div>");
                    htmlBuilder.Append("<div class='left_side'>");
                    htmlBuilder.Append("<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Billing Unit:</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='BU3'></label></td>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>Consumer No:</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='consumerNumber3'></label></td>");
                    htmlBuilder.Append("<td class='grey_bg'>PC:</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='processingCycle2'></label></td>");
                    htmlBuilder.Append("<td class='grey_bg'>Tariff:</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='tariff3'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append($"<td align='center'>{conmeterInfo.BillingGrp}</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='BU3'></label></td>");
                    htmlBuilder.Append($"<td align='center' >{consumerId}</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='consumerNumber3'></label></td>");
                    htmlBuilder.Append("<td class='grey_bg'></td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='processingCycle2'></label></td>");
                    htmlBuilder.Append($"<td >{conmeterInfo.Tariff}</td>");
                    htmlBuilder.Append("<td class='grey_bg_light'><label id='tariff3'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table></div>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='right_side'>");
                    htmlBuilder.Append("<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td>&nbsp;</td>");
                    htmlBuilder.Append("<td class='center'>&nbsp;</td>");
                    htmlBuilder.Append("<td class='grey_bg_normal right'>Rs. Ps.</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'   class='grey_bg'>Due Date:</td>");
                    htmlBuilder.Append($"<td class='center'><label id='billDueDate7'>{"20"}-{month}-{year}</label></td>");
                    htmlBuilder.Append("<td class='right'><label id='roundBill3'></label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>If Paid by this Date:</td>");
                    htmlBuilder.Append("<td class='center'><label id='promptPaymentDate5'></label></td>");
                    htmlBuilder.Append($"<td class='right'><label id='netBillPPD3'>{Math.Round(item.Totalbillamount + item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append("<td align='left'  class='grey_bg'>If Paid After this Date:</td>");
                    htmlBuilder.Append("<td class='center'><label id='billDueDate8'></label></td>");
                    htmlBuilder.Append($"<td class='right'><label id='netBillDPC'>{Math.Round(item.Totalbillamount + item.NetArrears).ToString("N2", new CultureInfo("hi-IN"))}</label></td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<div class='clear'></div>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<!-- Content Container end here -->");
                    htmlBuilder.Append("</form>");
                    htmlBuilder.Append("<div align='center' class='printButtonContainer'><div class='separator_H10'></div><button type='button' onclick='window.print();'><span><em>Print / Download</em></span></button><button id='close' onclick='window.close();'> <span><em> Close</em></span></button></div>");
                    htmlBuilder.Append("</div>");
                    htmlBuilder.Append("<table width='100 % ' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
                    htmlBuilder.Append("<tr class='center' >");
                    htmlBuilder.Append("<td  align='center' >");
                    htmlBuilder.Append("© <label id='year'></label>, Maharashtra State Electricity Distribution Company Limited.");
                    htmlBuilder.Append("</td>");
                    htmlBuilder.Append("</tr>");
                    htmlBuilder.Append("</table>");
                    htmlBuilder.Append("</body>");
                    htmlBuilder.Append("</html>");


                    //return htmlBuilder.ToString();
                }
                //}
                cRefId = item.Billno;
            }
            //sw.Write(htmlBuilder.ToString());
            //sw.Close();
            return htmlBuilder.ToString();
        }

        private byte[] GenerateBillQRCode(string upiId, string payeeName, decimal amount, string BillInfo)
        {
            upiId = "esyasoft@oksbi";
            payeeName = "Esyasoft";
            string upiUrl = $"upi://pay?pa={upiId}&pn={Uri.EscapeDataString(payeeName)}&am={amount}&cu=INR&tn={Uri.EscapeDataString(BillInfo)}";

            using (var qrGenerator = new QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(upiUrl, QRCodeGenerator.ECCLevel.Q);
                var qrCode = new PngByteQRCode(qrCodeData);
                var qrCodeBytes = qrCode.GetGraphic(10);
                return qrCodeBytes;
            }
        }

        public async Task<BaseViewModel> CancellationGeneratedBillByBillId(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason)
        {

            BaseViewModel baseViewModel = new BaseViewModel();
            try
            {
                List<BillingHeader> billDetail = new List<BillingHeader>();
                BillingHeader billingHeader = new BillingHeader();
                billDetail = await _consumerBillRepository.GetById(billId, cancelReasonId, cancelReason, cancelOtherReason);
                bool flag = false;

                // update billing hdr
                if (billDetail != null && billDetail.ToList().Count > 0)
                {
                    var status = billDetail.FirstOrDefault().BillStatus;
                    if (status == BillStatus.Cancelled.ToString())
                    {
                        baseViewModel.Data = 0;
                        baseViewModel.StatusMessage = _localizer["BillAlreadyCancel"];
                    }
                    else if (status == BillStatus.Processed.ToString())
                    {
                        flag = true;
                    }
                    else if (status == BillStatus.Validated.ToString())
                    {
                        int count = _consumerBillRepository.CheckPaymentHistory(billId);
                        if (count > 0)
                        {
                            baseViewModel.Data = 0;
                            baseViewModel.StatusMessage = _localizer["CancelPaymentCollections"];
                        }
                        else
                        {
                            flag = true;
                        }
                    }

                    if (flag)
                    {
                        foreach (var item in billDetail)
                        {
                            item.BillStatus = BillStatus.Cancelled.ToString();
                            item.IsCancel = true;
                            item.CreatedOn = DateTime.SpecifyKind((DateTime)item.CreatedOn, DateTimeKind.Utc);
                            item.Updatedby = _signedInUserService.CurrentUserName();
                            item.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            item.CancelReasonId = cancelReasonId;
                            item.CancelReason = cancelReason;
                            item.CancelOtherReason = cancelOtherReason != null ? cancelOtherReason.ToString() : "";
                            item.Createdby = item.Createdby;
                            item.BillDate = item.BillDate;
                            item.BillDueDate = item.BillDueDate;
                            item.ServiceId = item.ServiceId;
                            item.BillCancellationDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                            _consumerBillRepository.Update(item);
                            await _consumerBillRepository.Save();
                        }

                        // insert into meter reading archival
                        await _meterreadingArchivalService.SaveMeterreadingArchival(billDetail.FirstOrDefault()?.ConsumerId ?? 0, billDetail.FirstOrDefault()?.FinyearId ?? 0, billDetail.FirstOrDefault()?.FinyearDetailId ?? 0, cancelReason, cancelReasonId);
                        baseViewModel.Data = billId;
                        baseViewModel.StatusMessage = _localizer["CancelSucess"];       // "Cancellation Successfull";

                        var monthId = billDetail.FirstOrDefault()?.FinyearDetailId ?? 0;
                        _ = Task.Run(async () =>
                        {
                            using var scope = _serviceProvider.CreateScope();
                            var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                            await financialYearService.UpdateFinyearMonthStatus(false, new List<int> { monthId }, null);
                        });
                    }

                }
                else
                {
                    baseViewModel.Data = 0;
                    baseViewModel.StatusMessage = string.Format(_localizer["NotFoundFormat"], "Bill details");        //"Bill Details Not Found";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return baseViewModel;
        }

        public async Task<BillingConsumer> GetConsumerForBillGenerateByConsumerId(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            return await _consumerBillRepository.GetConsumerForBillGenerateByConsumerId(billGenerationScheduleParam);
        }

        public async Task<List<BillingDetailsViewModel>> GetBillDetailsByRefIdConsumerId(int? refId, string searchType, string? consumerNo, int? yearId, int? monthId)
        {
            return await _consumerBillRepository.GetBillDetailsByRefIdConsumerId(refId, searchType, consumerNo, yearId, monthId);
        }

        public async Task<(byte[]? fileBytes, string fileName)> DownloadGasBillsPdf(int jobId)
        {
            try
            {
                var job = await _scheduleJobService.GetJobStatus(jobId);
                if (job == null)
                    throw new InvalidOperationException($"Job with ID {jobId} not found.");

                if (string.IsNullOrWhiteSpace(job.OutputPath))
                    throw new InvalidOperationException("Output path is not set for the job.");

                string fileName = Path.GetFileName(job.OutputPath);

                if (!File.Exists(job.OutputPath))
                    throw new FileNotFoundException("The PDF file does not exist.", job.OutputPath);

                var pdfBytes = await _fileProcessService.GetFileBytesAsync(job.OutputPath);
                if (pdfBytes == null || pdfBytes.Length == 0)
                    throw new InvalidOperationException("Failed to read PDF bytes or file is empty.");

                return (pdfBytes, fileName);
            }
            catch (Exception ex)
            {
                // Optionally log the exception here
                // _logger.LogError(ex, "Error downloading gas bills PDF for Job ID {jobId}", jobId);

                // Return nulls or rethrow, depending on your application's needs
                return (null, string.Empty);
            }
        }

        public async Task<int> GenerateBillsForGasPdf(BillGenerationRequestModel req, string contentRootPath)
        {
            //var fileStorage = Path.Combine(_fileStoragePath, _meterBulkBillsPath);
            // ✅ RELATIVE PATH ONLY (from appsettings)
            var relativeStoragePath = _meterBulkBillsPath;
            // validate request
            var jobModel = new ScheduleJobViewModel
            {
                //JobId = Guid.NewGuid(),
                JobType = req.JobType,// JobName.GasBillGenerationJob.ToString(),
                ParametersJson = JsonSerializer.Serialize(new BillJobParameters
                {
                    BillGroupId = req.BillGroupId,
                    FinYearId = req.FinYearId,
                    FinYearDetailId = req.FinYearDetailId,
                    AdminHierarchyId = req.AdminHierarchyId,
                    FileStoragePath = relativeStoragePath,
                    ContentRootPath = contentRootPath,
                    JobType = req.JobType
                }),
                Status = JobStatus.Pending.ToString(),
                CreatedOn = DateTime.UtcNow,
                Createdby = req.Createdby
            };
            var job = await _scheduleJobService.CreateSchedulerJob(jobModel);
            await _queue.EnqueueAsync(job.GetValueOrDefault(), req.JobType!);
            return job.GetValueOrDefault();
        }

        public async Task<string> GenerateBillForGasPdf(long billId, string contentRootPath)
        {
            // Validate meter bill path format
            if (!StringExtensions.IsValidFormatString(_meterBillsPath, 3))
                return "File path not found";

            // Fetch required data
            var billingHeader = await _billingHeaderRepository.GetBillingHeadersDetailAsync(billId);
            if (billingHeader is null)
                return "Data issue";

            var consumerId = billingHeader.ConsumerId;
            var meterInfo = await _consumerBillRepository.GetConsumerMeterReadingAsync(consumerId);
            //var dueAmtInfo = await _consumerBillRepository.GetDueAmounts(
            //    billingHeader.FinyearId ?? 0,
            //    billingHeader.FinyearDetailId ?? 0,
            //    consumerId
            //);

            // Construct folder path
            string divisionKey = $"{billingHeader.DivisionId}-{billingHeader.SubDivisionId}-{billingHeader.BillingGroupId}";
            string relativePath = string.Format(_meterBillsPath, DateTime.Now.ToString("yyyy-MM"), divisionKey, consumerId);
            string folderPath = Path.Combine(_fileStoragePath, relativePath);

            // Ensure directory exists
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // Construct file name and full path
            string fileName = $"Bill_{billingHeader.BillNo}_{consumerId}_{meterInfo?.MeterNo}_{DateTime.UtcNow:yyyyMMdd}.pdf";
            string fullPath = Path.Combine(folderPath, fileName);

            // Prepare model for PDF
            var model = new BillingModel
            {
                BillingHeader = billingHeader,
                ConsumerMeterInfo = meterInfo,
                PaymentCollection = null //dueAmount
            };


            // Generate and save PDF
            var document = _pdfGeneratorService.DrawPdf(model, PdfTemplate.RenderGasBillTemplate, contentRootPath);
            bool isSaved = _pdfGeneratorService.SavePdfDocument(document, fullPath);

            if (isSaved)
                await UpdateBillingHeaderWithFileDetails(billingHeader.BillingHeaderId, fullPath, fileName);

            _logger.LogInformation("PDF saved: {path}", fullPath);
            return fullPath;
        }

        private async Task<bool> UpdateBillingHeaderWithFileDetails(long billingHeaderId, string filePath, string fileName)
        {
            var billingHeader = await _billingHeaderRepository.GetBillingHeaderById(billingHeaderId);
            if (billingHeader == null)
                return false;

            billingHeader.ReceiptFileName = fileName;
            billingHeader.ReceiptFilePath = filePath;

            _billingHeaderRepository.Update(billingHeader);
            await _billingHeaderRepository.Save();
            return true;
        }

        public async Task<(MemoryStream? stream, string fileName, string message)> DownloadGasBillsPdfZip(int jobId)
        {
            var job = await _scheduleJobService.GetJobStatus(jobId);
            if (job == null)
                return (null, string.Empty, $"Job with ID {jobId} not found.");

            if (string.IsNullOrWhiteSpace(job.OutputPath))
                return (null, string.Empty, "Output path is not set for the job.");

            string fileName = Path.GetFileNameWithoutExtension(job.OutputPath);
            fileName = $"{fileName}.zip";

            if (!File.Exists(job.OutputPath))
                return (null, fileName, "The PDF file does not exist.");

            // DO NOT wrap MemoryStream in using — let ASP.NET Core dispose it
            var memoryStream = new MemoryStream();

            // leaveOpen = true so we can read from memoryStream after disposing ZipArchive
            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                var entryName = Path.GetFileName(job.OutputPath);
                var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);

                await using var entryStream = entry.Open();
                await using var fileStream = new FileStream(job.OutputPath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true);
                await fileStream.CopyToAsync(entryStream);
            }

            memoryStream.Position = 0; // reset position for reading
            return (memoryStream, fileName, "Success");
        }

        /// <summary>
        /// Method to get consumer bill generation summary
        /// </summary>
        /// <param name="billSummaryInfoSearchparam"></param>
        /// <param name="adminHierarchyId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<(List<ConsumerBillGenerationSummaryViewModel>, int)> GetConsumerBillGenerationSummary(BillSummaryInfoSearchparam billSummaryInfoSearchparam)
        {
            return await _billingHeaderRepository.GetConsumerBillGenerationSummary(billSummaryInfoSearchparam);
        }
    }
}
