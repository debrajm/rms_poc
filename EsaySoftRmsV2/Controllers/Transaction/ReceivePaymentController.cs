using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net;
using System.Text;

namespace EsaySoft.Rms.API.Controllers.Transaction
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReceivePaymentController : BaseApiController
    {
        private readonly EsaysoftRmsContext _context;
        private readonly ILogger<PaymentCollectionController> _logger;

        public ReceivePaymentController(EsaysoftRmsContext context, ILogger<PaymentCollectionController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// GetPaymentReceivableData
        /// </summary>
        /// <param name="billYear"></param>
        /// <param name="billMonth"></param>
        /// <param name="billGroupId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetPaymentReceivableDataForCustomer")]

        public async Task<IActionResult> GetPaymentReceivableDataForCustomer(PaymentReceivableReportParams pRParams)
        {
            StringBuilder htmlBuilder = new StringBuilder();
            try
            {
                List<PaymentReceivableConsumerWiseReportViewModel> lstPRViewModels = new List<PaymentReceivableConsumerWiseReportViewModel>();
                List<PaymentReceivableConsumerWiseReportViewModel> lstPRViewSubDivModels = new List<PaymentReceivableConsumerWiseReportViewModel>();

                string strDivName = string.Empty;

                if (pRParams != null && pRParams.Year != 0 && pRParams.Month != 0)
                {
                    if (pRParams.DivisionId > 0)
                    {
                        lstPRViewModels = await (
                       from pc in _context.Paymentcollections
                       join con in _context.Consumers on pc.Consumerid equals con.Consumerid
                       join mpp in _context.Monthlypaymentprocesses on pc.Paymentcollectionid equals mpp.Paymentcollectionid
                       join mppd in _context.Monthlypaymentprocessdetails on mpp.Monthlypaymentprocessid equals mppd.Monthlypaymentprocessid
                       join bg in _context.Billinggroups on pc.Billinggroupid equals bg.Billinggroupid
                       join div in _context.Adminhierarchies on pc.Divisionid equals div.Adminhierarchyid
                       join tc in _context.Tariffcomponents on mppd.Tariffcomponentid equals tc.TariffComponentId
                       join pp in _context.Paymentprecedences on tc.TariffComponentId equals pp.Tariffcomponentid
                       where pc.Paymentcollectionyear == pRParams.Year && pc.Paymentcollectionmonth == pRParams.Month && pc.Divisionid == pRParams.DivisionId
                       orderby con.Fullname, tc.TariffComponentShortDesc
                       select new PaymentReceivableConsumerWiseReportViewModel
                       {
                           TariffComponentSysCode = tc.TariffComponentSysCode,
                           TariffComponentShortDesc = tc.TariffComponentShortDesc,
                           TotalPayble = mppd.Componentamount ?? 0,
                           TotalReceivable = mppd.Componentpaidamount ?? 0,
                           ConsumerName = con.Fullname

                       }).ToListAsync();

                    }
                    else
                    {
                        lstPRViewModels = await (
                       from pc in _context.Paymentcollections
                       join con in _context.Consumers on pc.Consumerid equals con.Consumerid
                       join mpp in _context.Monthlypaymentprocesses on pc.Paymentcollectionid equals mpp.Paymentcollectionid
                       join mppd in _context.Monthlypaymentprocessdetails on mpp.Monthlypaymentprocessid equals mppd.Monthlypaymentprocessid
                       join bg in _context.Billinggroups on pc.Billinggroupid equals bg.Billinggroupid
                       join tc in _context.Tariffcomponents on mppd.Tariffcomponentid equals tc.TariffComponentId
                       join pp in _context.Paymentprecedences on tc.TariffComponentId equals pp.Tariffcomponentid
                       where pc.Paymentcollectionyear == pRParams.Year && pc.Paymentcollectionmonth == pRParams.Month
                       orderby con.Fullname, tc.TariffComponentShortDesc
                       select new PaymentReceivableConsumerWiseReportViewModel
                       {
                           TariffComponentSysCode = tc.TariffComponentSysCode,
                           TariffComponentShortDesc = tc.TariffComponentShortDesc,
                           TotalPayble = mppd.Componentamount ?? 0,
                           TotalReceivable = mppd.Componentpaidamount ?? 0,
                           ConsumerName = con.Fullname

                       }).ToListAsync();
                    }

                    if (lstPRViewModels != null && lstPRViewModels.Count > 0)
                    {
                        var distictComponent = lstPRViewModels.Select(a => new { a.TariffComponentShortDesc }).Distinct().OrderBy(b => b.TariffComponentShortDesc).ToList();
                        if (distictComponent != null && distictComponent.Count > 0)
                        {
                            int i = 0;
                            htmlBuilder.Append("<!DOCTYPE html><html xmlns='http://www.w3.org/1999/xhtml'><head>    <title>PayableReceivable Report</title>    <link href='https://wss.mahadiscom.in/wss/css/wss.css' rel='stylesheet' type='text/css' />    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />    <meta name='Referrer-Policy' content='no-referrer | same-origin' />    <style type='text/css'>        @media print {            .printButtonContainer {                display: none;            }        }        .printButtonContainer {            margin: 0px auto;            width: 700px;            text-align: right;        }        body {            background-image: none;            background-color: transparent;        }        .left_right_container .table_border_2 td.grey_bg_normal {            font-weight: normal;            background-color: #EAEAEC;        }        .left_right_container .table_border_2 td {            font-size: 11px        }        div,        td {            font-family: Arial, Verdana;        }        span.red,        span.red a {            color: red;            text-decoration: none;        }        .W700 {            text-align: center;        }        .W700 a {            color: #000;            text-decoration: none        }        .new_bill_container {            border: 1px solid #686868;            width: 730px;            margin: 0px auto;            padding: 10px 0px;        }        /* style sheet for 'A4' printing */        @page {            size: A4 portrait;            margin: 1.0cm;        }    </style></head><body class='abc'>    <table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>                <tr>            <td align='center'>                <h1>Esyasoft</h1>            </td>        </tr>    </table> ");
                            htmlBuilder.Append($"<div class='new_bill_container' style='width:930px'>        <div align='center' class='printButtonContainer' style='width:900px'>Year: {pRParams.Year} Month: {pRParams.MonthName}<button type='button' onclick='window.print();'><span><em>Print                        / Download</em></span></button></div>        <form name='electricityBillForm' method='post' action='wss' id='electricityBillForm'>            <div class='left_right_container' style='width:900px'>                <div class=''>                    <div class='table_container'> ");
                            htmlBuilder.Append("<table width='100%' border='1' cellspacing='0' cellpadding='3' class='table_border_2'>");
                            htmlBuilder.Append("<tr> <td align='left'><b></b></td>");
                            foreach (var item in distictComponent)
                            {
                                htmlBuilder.Append($"<td align='center' colspan='2'><b>{item.TariffComponentShortDesc}</b></td>");
                            }
                            htmlBuilder.Append("</tr>");
                            htmlBuilder.Append("<tr> <td align='left'><b></b></td>");
                            foreach (var item in distictComponent)
                            {
                                htmlBuilder.Append("<td align='center'><b>Payable</b></td><td align='center'><b>Receivable</b></td>");
                            }
                            htmlBuilder.Append("</tr>");

                            string conName = string.Empty;
                            foreach (var item in lstPRViewModels)
                            {
                                if (conName != item.ConsumerName)
                                {
                                    conName = item.ConsumerName;
                                    htmlBuilder.Append("</tr>");
                                    htmlBuilder.Append($" <td align='center'>{item.ConsumerName}</td>");
                                    var itemdetail = lstPRViewModels.Where(o => o.ConsumerName.Equals(item.ConsumerName)).ToList();

                                    if (itemdetail != null && itemdetail.Count > 0)
                                    {
                                        foreach (var item_sub_comp in itemdetail)
                                        {
                                            if (item_sub_comp != null)
                                                htmlBuilder.Append($"<td align='right'>{item_sub_comp.TotalPayble.ToString("N2", new CultureInfo("hi-IN"))}</td><td align='right'>{item_sub_comp.TotalReceivable.ToString("N2", new CultureInfo("hi-IN"))}</td>");
                                            else
                                                htmlBuilder.Append("<td align='right'>0.00</td><td align='right'>0.00</td>");
                                        }
                                        htmlBuilder.Append("</tr>");
                                    }

                                }
                            }
                            htmlBuilder.Append("<tr> <td align='center'><b>Total</b></td>");
                            foreach (var item in distictComponent)
                            {
                                decimal totalpayvle = lstPRViewModels.Where(x => x.TariffComponentShortDesc == item.TariffComponentShortDesc).Sum(a => a.TotalPayble);
                                decimal totalrecbl = lstPRViewModels.Where(x => x.TariffComponentShortDesc == item.TariffComponentShortDesc).Sum(a => a.TotalReceivable);
                                htmlBuilder.Append($"<td align='right'>{totalpayvle.ToString("N2", new CultureInfo("hi-IN"))}</td><td align='right'>{totalrecbl.ToString("N2", new CultureInfo("hi-IN"))}</td>");

                            }
                        }
                        htmlBuilder.Append("</tr></table></div></div></div><div class='clear'></div></div><div class='W700'><table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>                    <tr class='center'>                        <td align='center'>* For queries related to your online payment transactions, please contact                            <strong>helpdesk_pg@esyasoft.com</strong><br />Any unauthorised changes made in this bill                            will lead to non-acceptance of the bill.</td>                    </tr>                </table>            </div>        </form>        <div align='center' class='printButtonContainer' style='text-align: center;'>            <div class='separator_H10'></div><button type='button' onclick='window.print();'><span><em>Print /                        Download</em></span></button><button id='close' onclick='window.close();'> <span><em>                        Close</em></span></button>        </div>    </div>    </body></html>");
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return Ok(new
            {
                Data = htmlBuilder.ToString(),
                StatusCode = HttpStatusCode.OK,
                StatusMessage = HttpStatusCode.OK.ToString()
            });
        }
    }
}
