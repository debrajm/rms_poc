using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.Resources;
using EsaySoft.Rms.API.Utilities.VoucherGeneration;
using EsaySoft.Rms.API.Utilities.WordConversion;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class PaymentCollectionRepository : Repository<Paymentcollection>, IPaymentCollectionRepository
    {
        private readonly EsaysoftRmsContext _context;
        private readonly IVoucherGeneration _voucherGeneration;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IWordConversion _wordConversion;
        protected readonly IGeneticDataProcessService _genericUtility;
        public PaymentCollectionRepository(EsaysoftRmsContext dbContext, IVoucherGeneration voucherGeneration, IGeneticDataProcessService geneticDataProcessService,
                                        IGeneticDataProcessService genericMethodUtility, IStringLocalizer<SharedResource> localizer, IWordConversion wordConversion,
                                        IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _context = dbContext;
            _voucherGeneration = voucherGeneration;
            _genericMethodUtility = genericMethodUtility;
            _localizer = localizer;
            _wordConversion = wordConversion;
            _genericUtility = genericUtility;
        }

        public ConsumerBillInfoViewModel GetConsumerBillDetailsByReceiptNumber(string receiptnumber)
        {
            ConsumerBillInfoViewModel consumerBillInfoViewModel = new ConsumerBillInfoViewModel();
            consumerBillInfoViewModel.paymentCollectionDetails = new List<PaymentCollectionDetailsViewModel>();

            var paymentinfo = _context.PaymentcollectionDetails.Where(t => t.PaymentReceiptNo == receiptnumber).ToList();
            if (paymentinfo == null)
            {
                consumerBillInfoViewModel.Message = _localizer["PaymentDtlNotFound"];
                consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.PaymentDtlNotFound.ToString();
                return consumerBillInfoViewModel;
            }
            else
            {
                if (paymentinfo.Count() == 0)
                {
                    consumerBillInfoViewModel.Message = _localizer["PaymentDtlNotFound"];
                    consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.PaymentDtlNotFound.ToString();
                    return consumerBillInfoViewModel;
                }
                else
                {
                    var refId = paymentinfo.FirstOrDefault().Billrefid;
                    var billdetails = (from t in _context.BillingHeaders
                                       where t.BillNo == refId
                                       select new
                                       {
                                           billStatus = t.BillStatus,
                                           yrmon = t.YearMonth,
                                           finyrId = t.FinyearId,
                                           finyrDtlsId = t.FinyearDetailId,
                                           tariffCategoryid = t.TariffCategoryId,
                                           conid = t.ConsumerId
                                       }).ToList();
                    if (billdetails != null)
                    {
                        if (billdetails.Count() == 0)
                        {
                            consumerBillInfoViewModel.Message = _localizer["BillDtlNotFound"];
                            consumerBillInfoViewModel.ErrorStatus = BillStatus.NotFound.ToString();
                            return consumerBillInfoViewModel;
                        }
                        var billstatus = billdetails.FirstOrDefault().billStatus;

                        if (billstatus.ToLower(CultureInfo.InvariantCulture) == BillStatus.Cancelled.ToString().ToLower(CultureInfo.InvariantCulture))  //"Cancelled"
                        {
                            consumerBillInfoViewModel.Message = _localizer["BillAlreadyCancel"];
                            consumerBillInfoViewModel.ErrorStatus = BillStatus.Cancelled.ToString();
                            return consumerBillInfoViewModel;
                        }
                        else if (billstatus.ToLower(CultureInfo.InvariantCulture) == BillStatus.Processed.ToString().ToLower(CultureInfo.InvariantCulture))         //Processed
                        {
                            consumerBillInfoViewModel.Message = _localizer["BillNotValidated"];
                            consumerBillInfoViewModel.ErrorStatus = BillStatus.NotValidated.ToString();
                            return consumerBillInfoViewModel;
                        }
                        else if (billstatus.ToLower(CultureInfo.InvariantCulture) == BillStatus.Validated.ToString().ToLower(CultureInfo.InvariantCulture))                          //"Validated")
                        {

                            if (billdetails.FirstOrDefault()?.yrmon == null)
                            {
                                consumerBillInfoViewModel = new ConsumerBillInfoViewModel();
                                consumerBillInfoViewModel.Message = _localizer["BillDtlNotFound"];
                                consumerBillInfoViewModel.ErrorStatus = BillStatus.NotFound.ToString();
                                return consumerBillInfoViewModel;
                            }
                            var finYr = (from fyd in _context.FinancialYearDetails
                                         join fy in _context.FinancialYears on fyd.Finyearid equals fy.Id
                                         where fyd.Finyearid == billdetails.FirstOrDefault().finyrId && fyd.Id == billdetails.FirstOrDefault().finyrDtlsId
                                         select new { startdate = fy.Startdate, compid = fy.Companyid, billMonth = fyd.Monthno, billYear = fy.Finyearname }).FirstOrDefault();

                            var tariffminPaymentAmt = (from tp in _context.TariffPlanWiseMinPayAmounts where tp.TariffCategoryId == billdetails.FirstOrDefault().tariffCategoryid select new { minPaymentAmt = tp.Amount, calculationtype = tp.CalculationType }).FirstOrDefault();
                            var minPaymentAmt = tariffminPaymentAmt?.minPaymentAmt;

                            var billMonth = billdetails.FirstOrDefault()?.finyrDtlsId; // finYr.billMonth;
                            var billYr = billdetails.FirstOrDefault()?.finyrId;  // finYr.billYear;

                            var dueAmt = (from pc in _context.Paymentcollections where pc.Consumerid == billdetails.FirstOrDefault().conid orderby pc.Consumerid descending select new { dueamount = pc.Dueamount }).LastOrDefault();

                            var paymentDetls = (from tmp in _context.BillingHeaders
                                                join pc in _context.Paymentcollections on tmp.BillNo equals pc.Billrefid
                                                join tc in _context.Tariffcategories on tmp.TariffCategoryId equals tc.TariffCategoryId
                                                where tmp.ConsumerId == billdetails.FirstOrDefault().conid && tmp.FinyearId == billdetails.FirstOrDefault().finyrId
                                                && tmp.FinyearDetailId == billdetails.FirstOrDefault().finyrDtlsId && pc.Billrefid == refId
                                                && tmp.BillStatus.ToLower() == BillStatus.Validated.ToString().ToLower()    // "Validated"
                                                select new
                                                {
                                                    pc.Billrefid,
                                                    pc.Dueamount,
                                                    pc.Paidamount,
                                                    pc.Payableamount,
                                                    pc.Paymentcollectionid,
                                                    tc.TariffCategoryLongDesc,
                                                    tmp.TotalBillAmount,
                                                    pc.Paymentcollectionmonth,
                                                    pc.Paymentcollectionyear
                                                }).FirstOrDefault();

                            var payMonth = (paymentDetls == null ? 0 : paymentDetls.Paymentcollectionmonth);
                            var payYr = (paymentDetls == null ? 0 : paymentDetls.Paymentcollectionyear);
                            var billdate = DateTime.SpecifyKind(new DateTime(payYr.Value, payMonth.Value, 10), DateTimeKind.Utc);
                            //decimal minPaymentAmount = tariffminPaymentAmt?.minPaymentAmt ?? 0;
                            if (paymentDetls == null)
                            {
                                consumerBillInfoViewModel.Message = _localizer["PaymentDtlNotFound"];       //"Payment Details not Found";
                                consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.PaymentDtlNotFound.ToString();
                                return consumerBillInfoViewModel;
                            }
                            else
                            {
                                consumerBillInfoViewModel = (from pc in _context.Paymentcollections
                                                             join cons in _context.Consumers on pc.Consumerid equals cons.Consumerid
                                                             join p in _context.Persons on cons.PersonId equals p.PersonId
                                                             where pc.Billrefid == refId
                                                             //&& tmp.Billstatus == "Validated"
                                                             select new ConsumerBillInfoViewModel
                                                             {
                                                                 Consumer_Name = cons.Fullname,
                                                                 Consumer_Id = cons.Consumerid,
                                                                 ConsumerNo = cons.ConsumerNo,
                                                                 Prvconsumerid = cons.Prvconsumerid,
                                                                 Email = p.EmailId,
                                                                 Tariff_Category = paymentDetls.TariffCategoryLongDesc,
                                                                 Bill_Date = billdate, 
                                                                 BillinggroupId = cons.Billinggroupid,
                                                                 Total_Bill_Amount = Convert.ToDecimal(Math.Round(paymentDetls.TotalBillAmount + (dueAmt != null ? dueAmt.dueamount : 0) ?? 0)),
                                                                 Bill_No = pc.Billrefid,
                                                                 BillingHeaderId = pc.BillingHeaderId,
                                                                 BillMonth = billMonth,
                                                                 BillYear = billYr,
                                                                 LastMonth_Due_Amount = dueAmt != null ? dueAmt.dueamount : 0,
                                                                 MinPaymentAmount = minPaymentAmt,
                                                                 FinyearMonthId = billdetails.FirstOrDefault().finyrDtlsId,
                                                                 FinyearId = billdetails.FirstOrDefault().finyrId,
                                                                 PaidAmount = paymentDetls.Paidamount == null ? 0 : pc.Paidamount,
                                                                 PayableAmount = paymentDetls.Payableamount == null ? 0 : pc.Payableamount,
                                                             }).FirstOrDefault();
                                var paymentcollectiondetails = GetPaymentCollectionDetails(consumerBillInfoViewModel.BillingHeaderId);
                                if (paymentcollectiondetails != null && paymentcollectiondetails.Count() > 0)
                                {
                                    consumerBillInfoViewModel.paymentCollectionDetails = paymentcollectiondetails.Where(t => t.PaymentReceiptNo == receiptnumber).ToList();
                                }
                                else
                                {
                                    consumerBillInfoViewModel.paymentCollectionDetails = new List<PaymentCollectionDetailsViewModel>();
                                }
                                consumerBillInfoViewModel.Message = _localizer["SearchSuccess"];
                                return consumerBillInfoViewModel;
                            }
                        }

                        else
                        {
                            consumerBillInfoViewModel.Message = _localizer["BillNotValidated"];
                            consumerBillInfoViewModel.ErrorStatus = BillStatus.NotValidated.ToString();
                            return consumerBillInfoViewModel;
                        }
                    }
                    else
                    {
                        consumerBillInfoViewModel.Message = _localizer["BillDtlNotFound"];
                        consumerBillInfoViewModel.ErrorStatus = BillStatus.NotFound.ToString();
                        return consumerBillInfoViewModel;
                    }
                }
            }
        }

        public ConsumerBillInfoViewModel GetConsumerBillDetailsByBillId(int billNo, string pageName)
        {
            ConsumerBillInfoViewModel consumerBillInfoViewModel = new ConsumerBillInfoViewModel();

            consumerBillInfoViewModel.paymentCollectionDetails = new List<PaymentCollectionDetailsViewModel>();

            var billdetails = (from t in _context.BillingHeaders
                               join cons in _context.Consumers on t.ConsumerId equals cons.Consumerid
                               join p in _context.Persons on cons.PersonId equals p.PersonId
                               join tc in _context.Tariffcategories on t.TariffCategoryId equals tc.TariffCategoryId
                               join d in _context.Adminhierarchies on cons.Adminhierarchyid equals d.Adminhierarchyid
                               join fy in _context.FinancialYears on t.FinyearId equals fy.Id
                               join fd in _context.FinancialYearDetails on t.FinyearDetailId equals fd.Id
                               where t.BillNo == billNo
                               select new
                               {
                                   billStatus = t.BillStatus,
                                   yrmon = t.YearMonth,
                                   finyrId = t.FinyearId,
                                   finyrDtlsId = t.FinyearDetailId,
                                   tariffCategoryid = t.TariffCategoryId,
                                   conid = cons.Consumerid,
                                   billdate = t.BillDate,
                                   billduedate = t.BillDueDate,
                                   consumername = cons.Fullname,
                                   consumerno = cons.ConsumerNo,
                                   prvconsumerid = cons.Prvconsumerid,
                                   Email = p.EmailId,
                                   tariffCategory = tc.TariffCategoryLongDesc,
                                   adminHierarchyDesc = d.Adminhierarchylongdesc,
                                   adminhHierarchyid = cons.Adminhierarchyid,
                                   billinggroupid = cons.Billinggroupid,
                                   totalbillamount = t.TotalBillAmount,
                                   arrearamount = t.ArrearAmount ?? 0,
                                   totalpayableamount = t.TotalPayableAmount,
                                   billno = t.BillNo,
                                   monthName = fd.Monthname + "-" + fy.Finyearname,
                                   billingHeaderid = t.BillingHeaderId
                               }).ToList();
            if (billdetails != null)
            {
                if (billdetails.Count() == 0)
                {
                    consumerBillInfoViewModel.Message = _localizer["BillDtlNotFound"];
                    consumerBillInfoViewModel.ErrorStatus = BillStatus.NotFound.ToString();
                    return consumerBillInfoViewModel;
                }
                var billstatus = billdetails.FirstOrDefault().billStatus;
                if (billstatus.ToLower(CultureInfo.InvariantCulture) == BillStatus.Cancelled.ToString().ToLower(CultureInfo.InvariantCulture))
                {
                    consumerBillInfoViewModel.ErrorStatus = BillStatus.Cancelled.ToString();
                    consumerBillInfoViewModel.Message = _localizer["BillAlreadyCancel"];
                    return consumerBillInfoViewModel;
                }
                else if (billstatus.ToLower(CultureInfo.InvariantCulture) == BillStatus.Processed.ToString().ToLower(CultureInfo.InvariantCulture))
                {
                    consumerBillInfoViewModel.Message = _localizer["BillNotValidated"];
                    consumerBillInfoViewModel.ErrorStatus = BillStatus.NotValidated.ToString();
                    return consumerBillInfoViewModel;
                }
                else if (billstatus.ToLower(CultureInfo.InvariantCulture) == BillStatus.Validated.ToString().ToLower(CultureInfo.InvariantCulture))
                {
                    var billdetail = billdetails.FirstOrDefault();
                    if (billdetail.yrmon == null)
                    {
                        consumerBillInfoViewModel = new ConsumerBillInfoViewModel();
                        consumerBillInfoViewModel.Message = _localizer["BillDtlNotFound"];
                        consumerBillInfoViewModel.ErrorStatus = BillStatus.NotFound.ToString();
                        return consumerBillInfoViewModel;
                    }
                    var tariffminPaymentAmt = (from tp in _context.TariffPlanWiseMinPayAmounts where tp.TariffCategoryId == billdetail.tariffCategoryid select new { minPaymentAmt = tp.Amount, calculationtype = tp.CalculationType }).FirstOrDefault();

                    var billMonth = billdetail.finyrDtlsId; // finYr.billMonth;
                    var billYr = billdetail.finyrId;  // finYr.billYear;
                    var monthName = billdetail.monthName;

                    var paymentdetails = (from pc in _context.Paymentcollections
                                          join pcd in _context.PaymentcollectionDetails on pc.Paymentcollectionid equals pcd.Paymentcollectionid
                                          where pc.Billrefid == billNo && pc.Finyearid == billYr && pc.Finyeardetailid == billMonth
                                          select new
                                          {
                                              pc.Billrefid,
                                              pc.BillingHeaderId,
                                              pc.Dueamount,
                                              pc.Paidamount,
                                              pc.Payableamount,
                                              pcd.Paymentcollectiondate,
                                              pc.Finyeardetailid,
                                              pc.Finyearid,
                                              pc.Paymentcollectionmonth,
                                              pc.Paymentcollectionyear,
                                              pc.Paymentcollectionstatus
                                          }).FirstOrDefault();

                    var payMonth = (paymentdetails == null ? 0 : paymentdetails.Paymentcollectionmonth);
                    var payYr = (paymentdetails == null ? 0 : paymentdetails.Paymentcollectionyear);

                    if (pageName.ToLower(CultureInfo.InvariantCulture) == ApplicationPageName.CashDesk.ToString().ToLower(CultureInfo.InvariantCulture))    // "CashDesk"
                    {
                        var lastMonth = 0;
                        var lastYr = 0;
                        if (payMonth == 1)
                        {
                            lastMonth = 12;
                            lastYr = (payYr ?? 0) - 1;
                        }
                        else
                        {
                            lastMonth = (payMonth ?? 0) - 1;
                            lastYr = payYr ?? 0;
                        }
                        var _last_Month_DueAmt = (from pc in _context.Paymentcollections
                                                  where pc.Consumerid == billdetail.conid
                                                  && pc.Paymentcollectionstatus == PaymentCollectionStatus.PaymentProcessed.ToString()
                                                  && pc.Paymentcollectionyear == lastYr
                                                  && pc.Paymentcollectionmonth == lastMonth
                                                  select new { lastMonthDueAmt = pc.Dueamount }).FirstOrDefault();
                        decimal last_Month_DueAmt = Convert.ToDecimal(_last_Month_DueAmt == null ? billdetail.arrearamount : _last_Month_DueAmt.lastMonthDueAmt);

                        var _currMonthDueAmt = (from pcd in _context.PaymentcollectionDetails
                                                where pcd.Consumerid == billdetail.conid
                                                && pcd.Paymentcollectionmonth == payMonth
                                                && pcd.Paymentcollectionyear == payYr
                                                && pcd.Finyeardetailid == billMonth && pcd.Finyearid == billYr
                                                && pcd.Paymentcollectionstatus != PaymentCollectionStatus.Cancelled.ToString()
                                                orderby pcd.Paymentcollectiondetailid descending
                                                select new { dueamount = pcd.Dueamount }).ToList();
                        decimal currMonthDueAmt = Convert.ToDecimal(_currMonthDueAmt.Count() == 0 ? 0 : _currMonthDueAmt.FirstOrDefault().dueamount);

                        var billdate = billdetail.billdate;
                        var billduedate = billdetail.billduedate;
                        decimal minPaymentAmount = tariffminPaymentAmt?.minPaymentAmt ?? 0;
                        decimal totalbillamt = _currMonthDueAmt.Count() == 0 ?
                                               Convert.ToDecimal(Math.Round((billdetail.totalbillamount + last_Month_DueAmt))) :
                                               Convert.ToDecimal(Math.Round(currMonthDueAmt));
                        consumerBillInfoViewModel = new ConsumerBillInfoViewModel
                        {
                            Consumer_Name = billdetail.consumername,
                            Consumer_Id = billdetail.conid,
                            ConsumerNo = billdetail.consumerno,
                            Prvconsumerid = billdetail.prvconsumerid,
                            Email = billdetail.Email,
                            Tariff_Category = billdetail.tariffCategory,
                            Bill_Date = billdate,
                            Bill_Due_Date = billduedate,
                            AdminHierarchyDesc = billdetail.adminHierarchyDesc,
                            AdminHierarchyId = billdetail.adminhHierarchyid,
                            BillinggroupId = billdetail.billinggroupid,
                            Total_Bill_Amount = totalbillamt,
                            Bill_No = billNo,
                            BillMonth = (billMonth),
                            BillYear = billYr,
                            LastMonth_Due_Amount = last_Month_DueAmt,
                            MinPaymentAmount = minPaymentAmount,
                            FinyearMonthId = billdetail.finyrDtlsId,
                            FinyearId = billdetail.finyrId,
                            CurrDueAmount = currMonthDueAmt == null ? 0 : currMonthDueAmt,
                            BillMonthName = monthName,
                            BillingHeaderId = billdetail.billingHeaderid
                        };

                        var paymentcollectiondetails = GetPaymentCollectionDetails(consumerBillInfoViewModel.BillingHeaderId);
                        if (paymentcollectiondetails != null && paymentcollectiondetails.Count() > 0)
                        {
                            consumerBillInfoViewModel.paymentCollectionDetails = paymentcollectiondetails;
                        }
                        else
                        {
                            consumerBillInfoViewModel.paymentCollectionDetails = new List<PaymentCollectionDetailsViewModel>();
                        }

                        //if (paymentdetails?.Paymentcollectionstatus?.Replace(" ", "").ToLower().Trim() == PaymentCollectionStatus.PaymentProcessed.ToString().ToLower())
                        if (string.Equals(paymentdetails?.Paymentcollectionstatus, PaymentCollectionStatus.PaymentProcessed.ToString(), StringComparison.OrdinalIgnoreCase))
                        {
                            consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.PaymentProcessed.ToString();
                            consumerBillInfoViewModel.Message = _localizer["PaymentAlreadyProcessed"];
                            return consumerBillInfoViewModel;
                        }
                        else
                        {
                            consumerBillInfoViewModel.Message = _localizer["SearchSuccess"];
                            return consumerBillInfoViewModel;
                        }

                    }
                    else if (pageName.ToLower(CultureInfo.InvariantCulture) == ApplicationPageName.PaymentCancel.ToString().ToLower(CultureInfo.InvariantCulture))
                    {
                        var lastMonth = 0;
                        var lastYr = 0;
                        if (billMonth == 1)
                        {
                            lastMonth = 12;
                            lastYr = (billYr) - 1;
                        }
                        else
                        {
                            lastMonth = (billMonth) - 1;
                            lastYr = billYr;
                        }
                        var _last_Month_DueAmt = (from pc in _context.Paymentcollections
                                                  where pc.Consumerid == billdetail.conid
                                                  && pc.Paymentcollectionstatus == PaymentCollectionStatus.PaymentProcessed.ToString()
                                                  && pc.Paymentcollectionyear == lastYr
                                                  && pc.Paymentcollectionmonth == lastMonth
                                                  select new { lastMonthDueAmt = pc.Dueamount }).FirstOrDefault();
                        decimal last_Month_DueAmt = Convert.ToDecimal(_last_Month_DueAmt == null ? 0 : _last_Month_DueAmt);

                        var _currMonthDue = (from pcd in _context.PaymentcollectionDetails
                                             where pcd.Consumerid == billdetail.conid
                                             && pcd.Paymentcollectionmonth == billMonth
                                             && pcd.Paymentcollectionyear == billYr
                                             && pcd.Paymentcollectionstatus != PaymentCollectionStatus.Cancelled.ToString()
                                             orderby pcd.Paymentcollectiondetailid descending
                                             select new { dueamount = pcd.Dueamount }).ToList();
                        decimal currMonthDue = Convert.ToDecimal(_currMonthDue.Count() == 0 ? 0 : _currMonthDue.FirstOrDefault().dueamount);

                        var paymentDetls = (from tmp in _context.BillingHeaders
                                            join pc in _context.Paymentcollections on tmp.BillNo equals pc.Billrefid
                                            join tc in _context.Tariffcategories on tmp.TariffCategoryId equals tc.TariffCategoryId
                                            where tmp.ConsumerId == billdetails.FirstOrDefault().conid
                                            && tmp.FinyearId == billdetails.FirstOrDefault().finyrId
                                            && tmp.FinyearDetailId == billdetails.FirstOrDefault().finyrDtlsId
                                            && pc.Billrefid == billNo
                                            && tmp.BillStatus.ToLower() == BillStatus.Validated.ToString().ToLower()    // "Validated"
                                            select new
                                            {
                                                pc.Billrefid,
                                                pc.BillingHeaderId,
                                                pc.Dueamount,
                                                pc.Paidamount,
                                                pc.Payableamount,
                                                pc.Paymentcollectionid,
                                                tc.TariffCategoryLongDesc,
                                                tmp.TotalBillAmount
                                            }).FirstOrDefault();
                        if (paymentDetls == null)
                        {
                            consumerBillInfoViewModel.ErrorStatus = string.Format(_localizer["NotFoundFormat"], CheckMasterPageCode.PaymentDetails.GetDescription());
                            return consumerBillInfoViewModel;
                        }
                        else
                        {
                            var billdate = DateTime.SpecifyKind(new DateTime(payYr.Value, payMonth.Value, 10), DateTimeKind.Utc);
                            decimal minPaymentAmount = tariffminPaymentAmt?.minPaymentAmt ?? 0;
                            decimal totalbillamt = _currMonthDue.Count() == 0 ?
                                                   Convert.ToDecimal(Math.Round((paymentDetls.TotalBillAmount + last_Month_DueAmt))) :
                                                   Convert.ToDecimal(Math.Round(currMonthDue));

                            consumerBillInfoViewModel = (from pc in _context.Paymentcollections
                                                         join cons in _context.Consumers on pc.Consumerid equals cons.Consumerid
                                                         join p in _context.Persons on cons.PersonId equals p.PersonId
                                                         where pc.Billrefid == billNo
                                                         select new ConsumerBillInfoViewModel
                                                         {
                                                             Consumer_Name = cons.Fullname,
                                                             Consumer_Id = cons.Consumerid,
                                                             ConsumerNo = cons.ConsumerNo,
                                                             Prvconsumerid = cons.Prvconsumerid,
                                                             Email = p.EmailId,
                                                             Tariff_Category = paymentDetls.TariffCategoryLongDesc,
                                                             Bill_Date = billdate,
                                                             AdminHierarchyId = cons.Adminhierarchyid,
                                                             BillinggroupId = cons.Billinggroupid,
                                                             Total_Bill_Amount = totalbillamt,
                                                             LastMonth_Due_Amount = _currMonthDue.Count() == 0 ? last_Month_DueAmt : currMonthDue,
                                                             Bill_No = pc.Billrefid,
                                                             BillingHeaderId = paymentDetls.BillingHeaderId,
                                                             BillMonth = billMonth,
                                                             BillYear = billYr,
                                                             MinPaymentAmount = minPaymentAmount,
                                                             FinyearMonthId = billdetails.FirstOrDefault().finyrDtlsId,
                                                             FinyearId = billdetails.FirstOrDefault().finyrId,
                                                             PaidAmount = paymentDetls.Paidamount == null ? 0 : pc.Paidamount,
                                                             PayableAmount = paymentDetls.Payableamount == null ? 0 : pc.Payableamount,
                                                             ErrorStatus = pc.Paymentcollectionstatus
                                                         }).FirstOrDefault();
                            if (consumerBillInfoViewModel != null)
                            {
                                if (consumerBillInfoViewModel.ErrorStatus.ToLower(CultureInfo.InvariantCulture) == PaymentCollectionStatus.Cancelled.ToString().ToLower(CultureInfo.InvariantCulture))
                                {
                                    consumerBillInfoViewModel.Message = _localizer["PaymentAlreadyCancelled"];
                                    consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.Cancelled.ToString();
                                    return consumerBillInfoViewModel;
                                }
                                else
                                {
                                    var paymentcollectiondetails = GetPaymentCollectionDetails(consumerBillInfoViewModel.BillingHeaderId);
                                    if (paymentcollectiondetails != null && paymentcollectiondetails.Count() > 0)
                                    {
                                        consumerBillInfoViewModel.paymentCollectionDetails = paymentcollectiondetails;
                                    }
                                    else
                                    {
                                        consumerBillInfoViewModel.paymentCollectionDetails = new List<PaymentCollectionDetailsViewModel>();
                                    }
                                    consumerBillInfoViewModel.Message = _localizer["SuccessStatusMsg"];
                                    return consumerBillInfoViewModel;
                                }
                            }
                            else
                            {
                                consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.PaymentDtlNotFound.ToString();
                                consumerBillInfoViewModel.Message = string.Format(_localizer["NotFoundFormat"], CheckMasterPageCode.PaymentDetails.GetDescription());
                                return consumerBillInfoViewModel;
                            }
                        }
                    }
                    else
                    {
                        consumerBillInfoViewModel.Message = _localizer["InvalidPage"];
                        return consumerBillInfoViewModel;
                    }
                }
                else
                {
                    consumerBillInfoViewModel.ErrorStatus = BillStatus.NotValidated.ToString();
                    consumerBillInfoViewModel.Message = _localizer["BillNotValidated"];
                    return consumerBillInfoViewModel;
                }
            }
            else
            {
                consumerBillInfoViewModel.ErrorStatus = BillStatus.NotFound.ToString();
                consumerBillInfoViewModel.Message = _localizer["BillDtlNotFound"];
                return consumerBillInfoViewModel;
            }
        }

        public async Task<ConsumerBillInfoViewModel> GetConsumerBillDetailsByConsumerId(string ConsumerNo, string pageName, int? yearId, int? monthId)
        {
            ConsumerBillInfoViewModel consumerBillInfoViewModel = new ConsumerBillInfoViewModel();
            consumerBillInfoViewModel.paymentCollectionDetails = new List<PaymentCollectionDetailsViewModel>();
            // get year month params
            string mon = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string yrMonth = DateTime.Now.Year.ToString() + mon;

            if (!string.IsNullOrEmpty(ConsumerNo))
            {
                var billMonth = monthId;  // finYr.startdate.Month;
                var billYr = yearId; // finYr.startdate.Year;

                // latest refId by consumer id
                var BillRefDtls = await (from t in _context.BillingHeaders
                                         join cons in _context.Consumers on t.ConsumerId equals cons.Consumerid
                                         join p in _context.Persons on cons.PersonId equals p.PersonId
                                         join tc in _context.Tariffcategories on t.TariffCategoryId equals tc.TariffCategoryId
                                         join d in _context.Adminhierarchies on cons.Adminhierarchyid equals d.Adminhierarchyid
                                         join fy in _context.FinancialYears on t.FinyearId equals fy.Id
                                         join fd in _context.FinancialYearDetails on t.FinyearDetailId equals fd.Id
                                         where cons.ConsumerNo == ConsumerNo && t.FinyearDetailId == monthId && t.FinyearId == yearId
                                         orderby t.BillingHeaderId descending
                                         select new
                                         {
                                             refId = t.BillNo,
                                             billingHeaderId = t.BillingHeaderId,
                                             finyrId = t.FinyearId,
                                             finyrDtlsId = t.FinyearDetailId,
                                             billStatus = t.BillStatus,
                                             tariffCategoryid = t.TariffCategoryId,
                                             billdate = t.BillDate,
                                             billduedate = t.BillDueDate,
                                             consumername = cons.Fullname,
                                             consumerno = cons.ConsumerNo,
                                             consumerid = cons.Consumerid,
                                             prvconsumerid = cons.Prvconsumerid,
                                             Email = p.EmailId,
                                             tariffcategory = tc.TariffCategoryLongDesc,
                                             adminHierarchydescription = d.Adminhierarchylongdesc,
                                             adminHierarchyId = cons.Adminhierarchyid,
                                             billinggroupid = cons.Billinggroupid,
                                             totalbillamount = t.TotalBillAmount,
                                             billno = t.BillNo,
                                             ConsumerNo = cons.ConsumerNo,
                                             arrearamount = t.ArrearAmount ?? 0,
                                             totalpayableamount = t.TotalPayableAmount,
                                             monthName = fd.Monthname + "-" + fy.Finyearname
                                         }).FirstOrDefaultAsync();

                var TariffCategoryId = BillRefDtls?.tariffCategoryid ?? 0;
                var monthName = BillRefDtls?.monthName ?? ""; // finYr.startdate.Month;
                var tariffminPaymentAmt = (from tp in _context.TariffPlanWiseMinPayAmounts where tp.TariffCategoryId == TariffCategoryId select new { minPaymentAmt = tp.Amount, calculationtype = tp.CalculationType }).FirstOrDefault();
                decimal minPaymentAmount = tariffminPaymentAmt?.minPaymentAmt ?? 0;
                if (BillRefDtls != null)
                {
                    if (BillRefDtls.billStatus.ToLower() == BillStatus.Cancelled.ToString().ToLower(CultureInfo.InvariantCulture)) //"Cancelled")
                    {
                        consumerBillInfoViewModel.ErrorStatus = BillStatus.Cancelled.ToString();
                        consumerBillInfoViewModel.Message = _localizer["BillAlreadyCancel"];
                        return consumerBillInfoViewModel;
                    }
                    else if (BillRefDtls.billStatus.ToLower() == BillStatus.Processed.ToString().ToLower(CultureInfo.InvariantCulture))   //"Processed")
                    {
                        consumerBillInfoViewModel.ErrorStatus = BillStatus.NotValidated.ToString();
                        consumerBillInfoViewModel.Message = _localizer["BillNotValidated"];
                        return consumerBillInfoViewModel;
                    }
                    else if (BillRefDtls.billStatus.ToLower() == BillStatus.Validated.ToString().ToLower(CultureInfo.InvariantCulture))   //"Validated")
                    {
                        var payCollection = (from pc in _context.Paymentcollections
                                             join pcd in _context.PaymentcollectionDetails on pc.Paymentcollectionid equals pcd.Paymentcollectionid
                                             where pc.BillingHeaderId == BillRefDtls.billingHeaderId
                                             select new
                                             {
                                                 pc.Billrefid,
                                                 pc.BillingHeaderId,
                                                 pc.Dueamount,
                                                 pc.Paidamount,
                                                 pc.Payableamount,
                                                 pcd.Paymentcollectiondate,
                                                 pc.Finyeardetailid,
                                                 pc.Finyearid,
                                                 pc.Paymentcollectionmonth,
                                                 pc.Paymentcollectionyear,
                                                 pc.Paymentcollectionstatus
                                             }).FirstOrDefault();

                        var payMonth = (payCollection == null ? 0 : payCollection.Paymentcollectionmonth);
                        var payYr = (payCollection == null ? 0 : payCollection.Paymentcollectionyear);
                        var billdate = BillRefDtls.billdate;
                        var billduedate = BillRefDtls.billduedate;
                        var lastMonth = 0;
                        var lastYr = 0;
                        if (billMonth == 1)
                        {
                            lastMonth = 12;
                            lastYr = (payYr ?? 0) - 1;
                        }
                        else
                        {
                            lastMonth = (payMonth ?? 0) - 1;
                            lastYr = (payYr ?? 0);
                        }
                        var _last_Month_DueAmt = (from pc in _context.Paymentcollections
                                                  join c in _context.Consumers on pc.Consumerid equals c.Consumerid
                                                  where c.ConsumerNo == ConsumerNo
                                                  && pc.Paymentcollectionstatus == PaymentCollectionStatus.PaymentProcessed.ToString()
                                                   && pc.Paymentcollectionyear == lastYr && pc.Paymentcollectionmonth == lastMonth
                                                  select new { lastMonthDueAmt = pc.Dueamount }).FirstOrDefault();
                        decimal last_Month_DueAmt = Convert.ToDecimal(_last_Month_DueAmt == null ? BillRefDtls.arrearamount : _last_Month_DueAmt);

                        var _currMonthDue = (from pcd in _context.PaymentcollectionDetails
                                             join c in _context.Consumers on pcd.Consumerid equals c.Consumerid
                                             where c.ConsumerNo == ConsumerNo
                                             && pcd.Paymentcollectionmonth == payMonth && pcd.Paymentcollectionyear == payYr
                                             && pcd.Finyeardetailid == billMonth && pcd.Finyearid == billYr
                                             && pcd.Paymentcollectionstatus != PaymentCollectionStatus.Cancelled.ToString()
                                             orderby pcd.Paymentcollectiondetailid descending
                                             select new { dueamount = pcd.Dueamount }).ToList();
                        decimal currMonthDue = Convert.ToDecimal(_currMonthDue.Count() == 0 ? 0 : _currMonthDue.FirstOrDefault().dueamount);

                        if (pageName.ToLower(CultureInfo.InvariantCulture) == ApplicationPageName.CashDesk.ToString().ToLower(CultureInfo.InvariantCulture))
                        {
                            var billNo = (from pc in _context.Paymentcollections where pc.Billrefid == BillRefDtls.refId select new { pc.Billrefid, pc.BillingHeaderId, pc.Dueamount, pc.Paidamount, pc.Payableamount }).FirstOrDefault();

                            decimal totalbillamt = _currMonthDue.Count() == 0 ?
                                                   Convert.ToDecimal(Math.Round((BillRefDtls.totalbillamount + last_Month_DueAmt))) :
                                                   Convert.ToDecimal(Math.Round(currMonthDue));

                            consumerBillInfoViewModel = new ConsumerBillInfoViewModel
                            {
                                Consumer_Name = BillRefDtls.consumername,
                                Consumer_Id = BillRefDtls.consumerid,
                                ConsumerNo = BillRefDtls.consumerno,
                                Prvconsumerid = BillRefDtls.prvconsumerid,
                                Email = BillRefDtls.Email,
                                Tariff_Category = BillRefDtls.tariffcategory,
                                Bill_Date = billdate,
                                Bill_Due_Date = billduedate,
                                AdminHierarchyId = BillRefDtls.adminHierarchyId,
                                BillinggroupId = BillRefDtls.billinggroupid,
                                Total_Bill_Amount = totalbillamt,
                                LastMonth_Due_Amount = last_Month_DueAmt,
                                Bill_No = BillRefDtls.billno,
                                BillingHeaderId = BillRefDtls.billingHeaderId,
                                BillMonth = billMonth,
                                BillYear = billYr,
                                MinPaymentAmount = minPaymentAmount,
                                FinyearMonthId = BillRefDtls.finyrDtlsId,
                                FinyearId = BillRefDtls.finyrId,
                                BillMonthName = monthName
                            };

                            var paymentcollectiondetails = GetPaymentCollectionDetails(consumerBillInfoViewModel.BillingHeaderId);
                            if (paymentcollectiondetails != null && paymentcollectiondetails.Count() > 0)
                            {
                                consumerBillInfoViewModel.paymentCollectionDetails = paymentcollectiondetails;
                            }
                            else
                            {
                                consumerBillInfoViewModel.paymentCollectionDetails = new List<PaymentCollectionDetailsViewModel>();
                            }

                            if (string.Equals(payCollection?.Paymentcollectionstatus, PaymentCollectionStatus.PaymentProcessed.ToString(), StringComparison.OrdinalIgnoreCase))
                            {
                                consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.PaymentProcessed.ToString();
                                consumerBillInfoViewModel.Message = _localizer["PaymentAlreadyProcessed"];
                                return consumerBillInfoViewModel;
                            }
                            else
                            {
                                //consumerBillInfoViewModel.ErrorStatus = 
                                consumerBillInfoViewModel.Message = _localizer["SuccessStatusMsg"];
                                return consumerBillInfoViewModel;
                            }
                        }
                        else if (pageName.ToLower(CultureInfo.InvariantCulture) == ApplicationPageName.PaymentCancel.ToString().ToLower(CultureInfo.InvariantCulture)) //"PaymentCancel"
                        {
                            // ***** for Payment Cancellation *****
                            var paymentDetls = await (from tmp in _context.BillingHeaders
                                                      join pc in _context.Paymentcollections on tmp.BillingHeaderId equals pc.BillingHeaderId
                                                      join cons in _context.Consumers on tmp.ConsumerId equals cons.Consumerid
                                                      join tc in _context.Tariffcategories on tmp.TariffCategoryId equals tc.TariffCategoryId
                                                      where cons.ConsumerNo == ConsumerNo && tmp.FinyearId == yearId
                                                      && tmp.FinyearDetailId == monthId && pc.Billrefid == BillRefDtls.refId
                                                      && tmp.BillStatus.ToLower() == BillStatus.Validated.ToString().ToLower()   //"Validated"
                                                      select new
                                                      {
                                                          pc.Billrefid,
                                                          pc.BillingHeaderId,
                                                          pc.Dueamount,
                                                          pc.Paidamount,
                                                          pc.Payableamount,
                                                          pc.Paymentcollectionid,
                                                          tc.TariffCategoryLongDesc,
                                                          tmp.TotalBillAmount
                                                      }).FirstOrDefaultAsync();
                            if (paymentDetls != null)
                            {
                                consumerBillInfoViewModel = await (from pc in _context.Paymentcollections
                                                                   join cons in _context.Consumers on pc.Consumerid equals cons.Consumerid
                                                                   join p in _context.Persons on cons.PersonId equals p.PersonId
                                                                   where pc.Paymentcollectionid == paymentDetls.Paymentcollectionid
                                                                   && (BillRefDtls.billingHeaderId == null || pc.BillingHeaderId == BillRefDtls.billingHeaderId)
                                                                   select new ConsumerBillInfoViewModel
                                                                   {
                                                                       Consumer_Name = cons.Fullname,
                                                                       Consumer_Id = cons.Consumerid,
                                                                       ConsumerNo = cons.ConsumerNo,
                                                                       Prvconsumerid = cons.Prvconsumerid,
                                                                       Email = p.EmailId,
                                                                       Tariff_Category = paymentDetls.TariffCategoryLongDesc,
                                                                       Bill_Date = billdate,
                                                                       Bill_Due_Date = billduedate,
                                                                       AdminHierarchyId = cons.Adminhierarchyid,
                                                                       BillingHeaderId = BillRefDtls.billingHeaderId,
                                                                       BillinggroupId = cons.Billinggroupid,
                                                                       Total_Bill_Amount = _currMonthDue.Count() == 0 ?
                                                                          Convert.ToDecimal(Math.Round((paymentDetls.TotalBillAmount + last_Month_DueAmt))) :
                                                                          Convert.ToDecimal(Math.Round(currMonthDue)),

                                                                       LastMonth_Due_Amount = _currMonthDue.Count() == 0 ? last_Month_DueAmt : currMonthDue,

                                                                       Bill_No = pc.Billrefid,
                                                                       BillMonth = billMonth,
                                                                       BillYear = billYr,
                                                                       MinPaymentAmount = minPaymentAmount,
                                                                       FinyearMonthId = BillRefDtls.finyrDtlsId,
                                                                       FinyearId = BillRefDtls.finyrId,
                                                                       PaidAmount = paymentDetls.Paidamount == null ? 0 : pc.Paidamount,
                                                                       PayableAmount = paymentDetls.Payableamount == null ? 0 : pc.Payableamount,
                                                                       ErrorStatus = pc.Paymentcollectionstatus,
                                                                       BillMonthName = monthName
                                                                   }).FirstOrDefaultAsync();

                                if (consumerBillInfoViewModel != null)
                                {
                                    if (consumerBillInfoViewModel.ErrorStatus.ToLower() == PaymentCollectionStatus.Cancelled.ToString().ToLower())
                                    {
                                        consumerBillInfoViewModel.Message = _localizer["PaymentAlreadyCancelled"];
                                        consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.Cancelled.ToString();
                                        return consumerBillInfoViewModel;
                                    }
                                    else
                                    {
                                        var paymentcollectiondetails = GetPaymentCollectionDetails(consumerBillInfoViewModel.BillingHeaderId);
                                        if (paymentcollectiondetails != null && paymentcollectiondetails.Count() > 0)
                                        {
                                            consumerBillInfoViewModel.paymentCollectionDetails = paymentcollectiondetails;
                                        }
                                        else
                                        {
                                            consumerBillInfoViewModel.paymentCollectionDetails = new List<PaymentCollectionDetailsViewModel>();
                                        }

                                        consumerBillInfoViewModel.Message = _localizer["SuccessStatusMsg"];
                                        return consumerBillInfoViewModel;
                                    }
                                }
                                else
                                {
                                    consumerBillInfoViewModel.Message = _localizer["PaymentDtlNotFound"];
                                    consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.PaymentDtlNotFound.ToString();
                                    return consumerBillInfoViewModel;
                                }
                            }
                            else
                            {
                                consumerBillInfoViewModel.Message = _localizer["PaymentDtlNotFound"];
                                consumerBillInfoViewModel.ErrorStatus = PaymentCollectionStatus.PaymentDtlNotFound.ToString();
                                return consumerBillInfoViewModel;
                            }
                        }
                        else
                        {
                            consumerBillInfoViewModel.Message = _localizer["InvalidPage"];
                            return consumerBillInfoViewModel;
                        }
                    }
                    else
                    {
                        consumerBillInfoViewModel.Message = _localizer["BillNotValidated"];
                        consumerBillInfoViewModel.ErrorStatus = BillStatus.NotValidated.ToString();
                        return consumerBillInfoViewModel;
                    }
                }
                else
                {
                    consumerBillInfoViewModel.ErrorStatus = BillStatus.NotFound.ToString();
                    consumerBillInfoViewModel.Message = string.Format(_localizer["NotFoundFormat"], CheckMasterPageCode.BillDetail.GetDescription());
                    return consumerBillInfoViewModel;
                }
            }
            else
            {
                consumerBillInfoViewModel = new ConsumerBillInfoViewModel();
                consumerBillInfoViewModel.Message = string.Format(_localizer["NotFoundFormat"], CheckMasterPageCode.Consumer);    //"Consumer Not Found";
                return consumerBillInfoViewModel;
            }
        }

        public List<PaymentCollectionDetailsViewModel> GetPaymentCollectionDetails(long? billingHeaderId)
        {
            var paymentcollectiondetails = (from pcd in _context.PaymentcollectionDetails
                                            where pcd.BillingHeaderId == billingHeaderId
                                            select new PaymentCollectionDetailsViewModel
                                            {
                                                Paymentcollectiondetailid = pcd.Paymentcollectiondetailid,
                                                Paymentcollectionid = pcd.Paymentcollectionid,
                                                Paymentcollectionmonth = pcd.Paymentcollectionmonth,
                                                Paymentcollectionyear = pcd.Paymentcollectionyear,
                                                BillingHeaderId = pcd.BillingHeaderId,
                                                Billrefid = pcd.Billrefid,
                                                Consumerid = pcd.Consumerid,
                                                Paymentmode = pcd.Paymentmode,
                                                Paymentcollectiondate = pcd.Paymentcollectiondate,
                                                Payableamount = pcd.Payableamount,
                                                Paidamount = pcd.Paidamount,
                                                Dueamount = pcd.Dueamount,
                                                Paymentcollectionstatus = pcd.Paymentcollectionstatus,
                                                Chequeno = pcd.Chequeno,
                                                Chequedate = pcd.Chequedate,
                                                Draweebank = pcd.Draweebank,
                                                Trasactionno = pcd.Trasactionno,
                                                Trasactiondate = pcd.Trasactiondate,
                                                Finyearid = pcd.Finyearid,
                                                Finyeardetailid = pcd.Finyeardetailid,
                                                PaymentReceiptNo = pcd.PaymentReceiptNo
                                            }).ToList();
            return paymentcollectiondetails;
        }

        public async Task<string> GetConsumerWiseReceiptHtml(long refId, int consumerId, long receiptId = 0, bool isAdvanceReceipt = false)
        {
            StringBuilder htmlBuilder = new StringBuilder();
            AllConsumerBillViewModel? ConsumerBillDetail = new AllConsumerBillViewModel();
            PaymentCollectionViewModel? ConsumerPaymentDetail = new PaymentCollectionViewModel();

            string filePath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            decimal dueAmt = 0;

            #region Get Data
            if (isAdvanceReceipt == false)
            {
                if (refId > 0)
                {
                    ConsumerBillDetail = await (from t in _context.BillingHeaders.AsNoTracking()
                                                join c in _context.Consumers.AsNoTracking() on t.ConsumerId equals c.Consumerid
                                                join tc in _context.Tariffcategories.AsNoTracking() on t.TariffCategoryId equals tc.TariffCategoryId
                                                where t.BillNo == refId
                                                select new AllConsumerBillViewModel
                                                {
                                                    ConsumerId = t.ConsumerId,
                                                    Consumername = c.Fullname,
                                                    Tariffcategorydesc = tc.TariffCategoryLongDesc,
                                                    Billno = t.BillNo ?? 0,
                                                    Createddate = t.BillDate
                                                }).FirstOrDefaultAsync();

                    if (receiptId > 0)
                    {
                        ConsumerPaymentDetail = (from pc in _context.Paymentcollections
                                                 join pcd in _context.PaymentcollectionDetails on pc.Paymentcollectionid equals pcd.Paymentcollectionid
                                                 where pcd.Paymentcollectiondetailid == receiptId
                                                 select new PaymentCollectionViewModel
                                                 {
                                                     Paymentcollectiondate = pcd.Paymentcollectiondate,
                                                     Paidamount = pcd.Paidamount,
                                                     TotalPaidAmount = pc.Paidamount,
                                                     Dueamount = pcd.Dueamount ?? pc.Dueamount,
                                                     Payableamount = pc.Payableamount ?? 0,
                                                     Paymentmode = pcd.Paymentmode,
                                                     Paymentcollectionmonth = pc.Paymentcollectionmonth,
                                                     Paymentcollectionyear = pc.Paymentcollectionyear,
                                                     Receiptrefno = pcd.PaymentReceiptNo,
                                                     PaymentCollectionDetailId = pcd.Paymentcollectiondetailid
                                                 }).OrderByDescending(t => t.Paymentcollectiondate).FirstOrDefault();
                    }
                    else
                    {
                        ConsumerPaymentDetail = (from pc in _context.Paymentcollections
                                                 join pcd in _context.PaymentcollectionDetails
                                                on pc.Paymentcollectionid equals pcd.Paymentcollectionid
                                                 where pc.Billrefid == refId
                                                 select new PaymentCollectionViewModel
                                                 {
                                                     Paymentcollectiondate = pcd.Paymentcollectiondate,
                                                     Paidamount = pc.Paidamount,
                                                     TotalPaidAmount = pc.Paidamount,
                                                     Dueamount = pc.Dueamount ?? 0,
                                                     Payableamount = pc.Payableamount ?? 0,
                                                     Paymentmode = pcd.Paymentmode,
                                                     Paymentcollectionmonth = pc.Paymentcollectionmonth,
                                                     Paymentcollectionyear = pc.Paymentcollectionyear,
                                                     PaymentCollectionDetailId = pcd.Paymentcollectiondetailid
                                                 }).OrderByDescending(t => t.Paymentcollectiondate).FirstOrDefault();
                    }
                }
            }
            else
            {
                ConsumerBillDetail = await (from c in _context.Consumers.AsNoTracking()
                                            join csi in _context.ConsumerSupplyInfos.AsNoTracking() on c.Consumerid equals csi.ConsumerId
                                            join tc in _context.Tariffcategories.AsNoTracking() on csi.TariffId equals tc.TariffCategoryId
                                            where csi.IsActive == true && c.Consumerid == consumerId
                                            select new AllConsumerBillViewModel
                                            {
                                                ConsumerId = c.Consumerid,
                                                Consumername = c.Fullname,
                                                Tariffcategorydesc = tc.TariffCategoryLongDesc,
                                                Billno = 0,
                                                Createddate = DateTime.UtcNow
                                            }).FirstOrDefaultAsync();

                ConsumerPaymentDetail = (from pcd in _context.ConsumerAdvanceDetails
                                         where pcd.Id == receiptId
                                         select new PaymentCollectionViewModel
                                         {
                                             Paymentcollectiondate = pcd.PaymentDate,
                                             Paidamount = pcd.PaidAmount,
                                             TotalPaidAmount = pcd.PaidAmount,
                                             Dueamount = 0,
                                             Payableamount = pcd.PaidAmount,
                                             Paymentmode = pcd.PaymentMode,
                                             Paymentcollectionmonth = pcd.FinyearDetailId,
                                             Paymentcollectionyear = pcd.FinyearId,
                                             Receiptrefno = pcd.ReceiptNo,
                                             PaymentCollectionDetailId = pcd.PaymentCollectionDetailId
                                         }).OrderByDescending(t => t.Paymentcollectiondate).FirstOrDefault();
            }

            var company = await _context.Companies.Include(s => s.Currency).FirstOrDefaultAsync();


            var conAddress = (from cons in _context.Consumers
                              join p in _context.Persons on cons.PersonId equals p.PersonId
                              where cons.Consumerid == consumerId
                              select new { p.FullAddress, cons.Prvconsumerid }).FirstOrDefault();

            if (ConsumerBillDetail != null)
                dueAmt = ConsumerPaymentDetail?.Dueamount == null ? 0 : Convert.ToDecimal(ConsumerPaymentDetail.Dueamount);

            var _paymentDate = ConsumerPaymentDetail?.Paymentcollectiondate == null || ConsumerPaymentDetail?.Paymentcollectiondate == DateTime.MinValue ? DateTime.Now : Convert.ToDateTime(ConsumerPaymentDetail?.Paymentcollectiondate);
            var _paymentmode = ConsumerPaymentDetail?.Paymentmode == null ? "CASH" : ConsumerPaymentDetail?.Paymentmode;
            var _paidAmount = ConsumerPaymentDetail?.Paidamount == null ? 0 : Convert.ToDecimal(ConsumerPaymentDetail?.Paidamount);
            if (ConsumerPaymentDetail != null && ConsumerPaymentDetail.PaymentCollectionDetailId > 0)
            {
                var _advanceEntry = await _context.ConsumerAdvanceDetails.Where(s => s.PaymentCollectionDetailId == ConsumerPaymentDetail.PaymentCollectionDetailId).FirstOrDefaultAsync();
                if (_advanceEntry != null && _advanceEntry.Id > 0)
                    _paidAmount += _advanceEntry.PaidAmount;
            }
            var _amountInWords = _wordConversion.ConvertAmountToWords(Convert.ToDecimal(_paidAmount), company?.Currency?.CurrencyCode ?? "INR",
                                                                        company?.Currency?.CurrencyDescription ?? "Rupees", company?.Currency?.SubCurrencyUnit ?? "Paise");
            #endregion

            int year = ConsumerPaymentDetail?.Paymentcollectionyear ?? 0;
            int month = ConsumerPaymentDetail?.Paymentcollectionmonth ?? 0;
            string receiptnNo = ConsumerPaymentDetail?.Receiptrefno ?? _voucherGeneration.ReceiptGeneration(year.ToString(), month.ToString(), refId);

            var _companyLogo = "data:image/jpg;base64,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";

            string bill_No = refId.ToString();

            #region Print in HTML

            htmlBuilder.Append("<!DOCTYPE html><html xmlns='http://www.w3.org/1999/xhtml'><head>    <title>LT E-Bill</title>    <link href='https://wss.mahadiscom.in/wss/css/wss.css' rel='stylesheet' type='text/css' />    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />    <meta name='Referrer-Policy' content='no-referrer | same-origin' />    <style type='text/css'>        @media print {            .printButtonContainer {                display: none;            }        }        .printButtonContainer {            margin: 0px auto;            width: 700px;            text-align: right;        }        body {            background-image: none;            background-color: transparent;        }        .left_right_container .table_border_2 td.grey_bg_normal {            font-weight: normal;            background-color: #EAEAEC;        }        .left_right_container .table_border_2 td {            font-size: 11px        }        div,        td {            font-family: Arial, Verdana;        }        span.red,        span.red a {            color: red;            text-decoration: none;        }        .W700 {            text-align: center;        }        .W700 a {            color: #000;            text-decoration: none        }        .new_bill_container {            border: 1px solid #686868;            width: 730px;            margin: 0px auto;            padding: 10px 0px;        }        /* style sheet for 'A4' printing */        @page {            size: A4 portrait;            margin: 1.0cm;        }    </style></head><body>    <table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>                <tr>            <td align='center'>");

            var logoHtml = string.IsNullOrWhiteSpace(_companyLogo)
                ? $"<h1>{company.CompanyName}</h1>"
                : $"<img src='{_companyLogo}' alt='{company.CompanyName}' style='max-height:40px; max-width:160px; display:block; margin:0 auto;' />";
            htmlBuilder.Append(logoHtml);

            htmlBuilder.Append($"</td>        </tr>    </table>    <div class='new_bill_container'> <form name='electricityBillForm' method='post' action='wss' id='electricityBillForm'>            <div class='left_right_container'>                <div class=''>                    <div class='table_container'>                        <table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
            htmlBuilder.Append(" <tr> <td align='left'><b>Receipt No.</b></td>");
            htmlBuilder.Append($"<td align='left'><label id='billingUnit2'><b>{receiptnNo}</b></label><label id='Bu1'></label></td></tr>");
            htmlBuilder.Append(" <tr> <td align='left'><b>Bill No.</b></td>");
            htmlBuilder.Append($"<td align='left'><label id='billingUnit'><b>{bill_No}</b></label><label id='Bu1'></label></td></tr>");
            htmlBuilder.Append("<tr><td align='left'><b>Bill Date:</b></td>");
            htmlBuilder.Append($"<td align='left'><label id='consumerNumber1'><b>{ConsumerBillDetail.Createddate:dd-MMM-yyyy}</b></label></td>");
            htmlBuilder.Append(" </tr><tr> <td align='left'><b>Consumer Id:</b></td>");
            htmlBuilder.Append($" <td align='left'><label id='consumerid'>{conAddress.Prvconsumerid}</label></td>");
            htmlBuilder.Append(" </tr><tr> <td align='left'><b>Consumer Name:</b></td>");
            htmlBuilder.Append($" <td align='left'><label id='consumerName'>{ConsumerBillDetail.Consumername.FirstOrDefault()}</label></td>");
            htmlBuilder.Append("</tr> <tr><td align='left'><b>Address:</b></td>");
            htmlBuilder.Append($"<td align='left'>{conAddress.FullAddress}</td> ");
            htmlBuilder.Append(" </tr> <tr> <td align='left'><b>Tariff Category:</b></td> ");
            htmlBuilder.Append($"<td align='left'> {ConsumerBillDetail.Tariffcategorydesc.FirstOrDefault()}</td>");
            htmlBuilder.Append(" </tr>  </table> </div> <div class='left_right_container'   style='padding: 15px 0;display: block;height: auto;overflow: hidden;'>                        <div class='clear'></div>                        <div class='left_side'>                            <table width='95%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>                                <tr>                                    <td align='left' class='grey_bg'>Payment Date:</td>");
            htmlBuilder.Append($"<td align='left' class='grey_bg_light'><label id='processingCycle'></label>{_paymentDate:dd-MMM-yyyy HH:mm:ss} <label id='pcmrrouteSequence'></label></td> ");
            htmlBuilder.Append("</td> </tr> <tr><td align='center' colspan='3'></td></tr><tr> <td align='left' class='grey_bg'>Payment Mode: </td>");
            htmlBuilder.Append($" <td align='left' class='grey_bg_light'><label id='poleNumber'> {_paymentmode}</label></td> ");
            htmlBuilder.Append("</tr></table></div><div class='right_side'> <table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>");
            htmlBuilder.Append("<tr> <td align='left'><label id='meterNumber1'>Amount Received</label></td>   ");
            htmlBuilder.Append($"<td align='right'><label id='currentReading1'style='padding:0 10px'>{_paidAmount}</label></td></tr>");
            htmlBuilder.Append("</table></div>");
            htmlBuilder.Append($"<div class='table_container'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left'>Amount In Words : {_amountInWords}</td></tr></table></div>");
            htmlBuilder.Append("                   </div>                </div>                                <div class='clear'></div>            </div>            <div class='W700'>                <table width='100%' border='0' cellspacing='0' cellpadding='0' class='table_border_2'>                    <tr class='center'>                        <td align='center'>* For queries related to your online payment transactions, please contact                            <strong>helpdesk_pg@esyasoft.com</strong><br />Any unauthorised changes made in this bill                            will lead to non-acceptance of the bill.</td>                    </tr>                </table>            </div>        </form>        <div align='center' class='printButtonContainer'>            <div class='separator_H10'></div><button type='button' onclick='window.print();'><span><em>Print /                        Download</em></span></button><button id='close' onclick='window.close();'> <span><em>                        Close</em></span></button>        </div>    </div>    </body></html>");
            #endregion

            return htmlBuilder.ToString();
        }

        public async Task<PaymentCollectionStatusViewModel> GetPaymentCollectionList(BillGenerationScheduleParam searchParam)
        {
            int iPageNo = searchParam.PageNo;
            int iPagesize = searchParam.PageSize;
            int totalnoRowCnt = 0;

            string strMonth = searchParam.billMonth.ToString().Length == 1 ? "0" + searchParam.billMonth.ToString() : searchParam.billMonth.ToString();

            List<PaymentCollectionConsumerViewModel> paymentCollectionConsumerViewModels = await (from ttb in _context.BillingHeaders
                                                                                                  join pc in _context.Paymentcollections on ttb.BillNo equals pc.Billrefid into pcJoin
                                                                                                  from pc in pcJoin.DefaultIfEmpty()
                                                                                                  join con in _context.Consumers on ttb.ConsumerId equals con.Consumerid
                                                                                                  join cat in _context.Tariffcategories on ttb.TariffCategoryId equals cat.TariffCategoryId
                                                                                                  join bg in _context.Billinggroups on pc.Billinggroupid equals bg.Billinggroupid
                                                                                                  where pc.Paymentcollectionyear == searchParam.billYear && ttb.YearMonth.EndsWith(strMonth) && pc.Billinggroupid == searchParam.billingGroupId
                                                                                                  select new PaymentCollectionConsumerViewModel
                                                                                                  {
                                                                                                      Consumerid = ttb.ConsumerId,
                                                                                                      Consumername = con.Fullname,
                                                                                                      Tariffcategoryid = cat.TariffCategoryId,
                                                                                                      Tariffcategoryshortdesc = cat.TariffCategoryShortDesc,
                                                                                                      Billinggroupid = pc.Billinggroupid,
                                                                                                      Billinggroupdesc = bg.Billinggroupshortdesc,
                                                                                                      Payableamount = pc.Payableamount,
                                                                                                      Paymentcollectionstatus = pc.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString() ? "Y" : "N"
                                                                                                  }).ToListAsync();

            if (paymentCollectionConsumerViewModels != null && paymentCollectionConsumerViewModels.Count == 0)
            {
                return new PaymentCollectionStatusViewModel();
            }

            if (paymentCollectionConsumerViewModels != null && paymentCollectionConsumerViewModels.Count > 0)
            {
                if (!string.IsNullOrEmpty(searchParam.SearchColumn))
                {
                    paymentCollectionConsumerViewModels = _genericUtility.FilterListData(paymentCollectionConsumerViewModels, searchParam.SearchColumn, searchParam.SearchText.ToLower(), searchParam.SearchDataType);
                }
                totalnoRowCnt = paymentCollectionConsumerViewModels.Count;
                paymentCollectionConsumerViewModels = _genericUtility.UsePagingSortingInData(paymentCollectionConsumerViewModels, iPageNo, iPagesize, searchParam.OrderByColumn, searchParam.OrderBy);
                paymentCollectionConsumerViewModels.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
            }

            int noCollectionCount = paymentCollectionConsumerViewModels.Count(x => x.Paymentcollectionstatus == "N");
            var paymentCollectionStatusViewModel = new PaymentCollectionStatusViewModel()
            {
                PaymentCollectionConsumers = paymentCollectionConsumerViewModels,
                CollectionStatus = noCollectionCount > 0 ? 0 : 1
            };

            return paymentCollectionStatusViewModel;
        }

        public IList<PaymentCollectionDumpViewModel> GetPaymentCollectionDumpData(BaseSearchShortParams paramsObj, string utilityType)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var objdata = (from p in _context.Paymentcollections
                               join pd in _context.PaymentcollectionDetails on p.Paymentcollectionid equals pd.Paymentcollectionid
                               join c in _context.Consumers on p.Consumerid equals c.Consumerid
                               where p.IsActive == true && p.IsDeleted == false
                               orderby p.Paymentcollectionid
                               select new PaymentCollectionDumpViewModel
                               {
                                   Consumerid = p.Prvconsumerid,
                                   ConsumerNo = c.ConsumerNo,
                                   Paymentcollectiondate = DateTime.SpecifyKind(Convert.ToDateTime(pd.Paymentcollectiondate), DateTimeKind.Utc),
                                   Paymentmode = pd.Paymentmode,
                                   ReceiptRefNo = pd.PaymentReceiptNo,
                                   Paidamount = p.Paidamount,
                                   //Paymentcollectionstatus
                                   TnxRefNo = pd.Trasactionno,
                                   Bank = pd.Draweebank

                               }).ToList();

                if (objdata.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        objdata = _genericMethodUtility.FilterListData(objdata, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }

                    int totPage = objdata.Count();

                    objdata = _genericMethodUtility.UsePagingSortingInData(objdata, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    objdata.ForEach(t => { t.TotalRowNo = totPage; });
                }
                return objdata;
            }
            else
                return null;
        }

        public async Task<PaymentCollectionViewModel> GetById(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason)
        {
            return await _context.Paymentcollections.Where(t => t.Billrefid == billId && t.IsActive == true && t.IsDeleted == false)
                                        .Select(g => new PaymentCollectionViewModel
                                        {
                                            Paymentcollectionid = g.Paymentcollectionid,
                                            Billrefid = (int)g.Billrefid,
                                            BillingHeaderId = g.BillingHeaderId,
                                            Consumerid = g.Consumerid,
                                            Prvconsumerid = g.Prvconsumerid,
                                            Paymentcollectionmonth = g.Paymentcollectionmonth,
                                            Paymentcollectionyear = g.Paymentcollectionyear,
                                            Paymentcollectionstatus = g.Paymentcollectionstatus,
                                            Paidamount = g.Paidamount,
                                            Payableamount = g.Payableamount,
                                            Dueamount = g.Dueamount,
                                            AdminHierarchyId = g.AdminHierarchyId,
                                            Billinggroupid = (int)g.Billinggroupid,
                                            Finyearid = g.Finyearid,
                                            Finyeardetailid = g.Finyeardetailid,
                                            CancelReasonId = cancelReasonId,
                                            CancelReason = cancelReason,
                                            CancelOtherReason = cancelOtherReason
                                        }).FirstOrDefaultAsync();

        }

        public async Task<MonthlypaymentprocessArchivalViewModel> GetMonthlyPaymentProcessById(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason)
        {
            var billInfo = await (from mpp in _context.Monthlypaymentprocesses
                                  join mpc in _context.Paymentcollections on mpp.Paymentcollectionid equals mpc.Paymentcollectionid
                                  where (mpc.Billrefid == billId //&& mpp.IsActive == true && mpp.IsDeleted == false
                                   )
                                  select new MonthlypaymentprocessArchivalViewModel
                                  {
                                      Monthlypaymentprocessid = mpp.Monthlypaymentprocessid,
                                      Paymentcollectionid = mpp.Paymentcollectionid,
                                      Monthlypaymentprocessmonth = mpp.Monthlypaymentprocessmonth,
                                      Monthlypaymentprocessyear = mpp.Monthlypaymentprocessyear,
                                      Consumerid = mpp.Consumerid,
                                      Divisionid = mpp.Divisionid,
                                      Subdivisionid = mpp.Subdivisionid,
                                      Billinggroupid = mpp.Billinggroupid,
                                      Tariffcategoryid = mpp.Tariffcategoryid,
                                      Payableamount = mpp.Payableamount,
                                      Paidamount = mpp.Paidamount,
                                      Dueamount = mpp.Dueamount,
                                      Paymentprocessstatus = mpp.Paymentprocessstatus,
                                      Totaladjustmentamount = mpp.Totaladjustmentamount,
                                      Paymentprocessdate = mpp.Paymentprocessdate,
                                      Finyearid = mpp.Finyearid,
                                      Finyeardetailid = mpp.Finyeardetailid,
                                      IsDeleted = mpp.IsDeleted,
                                      CancelReasonId = mpc.CancelReasonId ?? 0,
                                      CancelReason = mpc.CancelReason,
                                      CancelOtherReason = mpc.CancelOtherReason != null ? mpc.CancelOtherReason.ToString() : "",
                                  }).FirstOrDefaultAsync();
            return billInfo;
        }

        public async Task BulkInsertAsync(List<Paymentcollection> buffer, BulkConfig bulkConfig, CancellationToken cancellationToken)
        {
            await _context.BulkInsertAsync(buffer, bulkConfig, null, null, cancellationToken);
        }

        /// <summary>
        /// Method for getting consumer 360 billing collection details
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<(List<Consumer360PaymentViewModel>, int)> GetConsumer360CollectionDetails(Consumer360SearchParam param)
        {
            var _data = await (from pc in _context.PaymentcollectionDetails.AsNoTracking()
                               join bh in _context.BillingHeaders.AsNoTracking() on pc.Billrefid equals bh.BillNo
                               join fd in _context.FinancialYearDetails.AsNoTracking() on bh.FinyearDetailId equals fd.Id
                               join f in _context.FinancialYears.AsNoTracking() on bh.FinyearId equals f.Id
                               join cad in _context.ConsumerAdvanceDetails.AsNoTracking() on pc.Paymentcollectiondetailid equals cad.PaymentCollectionDetailId into cadJoin
                               from cad in cadJoin.DefaultIfEmpty()
                               where pc.Consumerid == param.ConsumerId
                               orderby pc.Paymentcollectiondate descending
                               select new Consumer360PaymentViewModel
                               {
                                   ReceiptId = pc.Paymentcollectiondetailid,
                                   BillId = bh.BillingHeaderId,
                                   BillNo = bh.BillNo,
                                   BillDate = bh.BillDate,
                                   BillMonth = fd.Monthname + "-" + f.Finyearname,
                                   ReceiptDate = pc.Paymentcollectiondate,
                                   PaidAmount = pc.Paidamount + (cad != null ? cad.PaidAmount : 0),
                                   ReceiptNo = pc.PaymentReceiptNo,
                                   PaymentMode = pc.Paymentmode,
                                   IsAdvanceReceipt = false,
                                   CreatedOn = pc.CreatedOn
                               }).ToListAsync();

            var _advanceData = await (from cad in _context.ConsumerAdvanceDetails
                                      join fd in _context.FinancialYearDetails.AsNoTracking() on cad.FinyearDetailId equals fd.Id
                                      join f in _context.FinancialYears.AsNoTracking() on cad.FinyearId equals f.Id
                                      where cad.ConsumerId == param.ConsumerId && cad.PaymentCollectionDetailId == null
                                      orderby cad.PaymentDate descending
                                      select new Consumer360PaymentViewModel
                                      {
                                          ReceiptId = cad.Id,
                                          BillId = cad.Id,
                                          BillNo = 0,
                                          BillDate = cad.PaymentDate,
                                          BillMonth = fd.Monthname + "-" + f.Finyearname,
                                          ReceiptDate = cad.PaymentDate,
                                          PaidAmount = cad.PaidAmount,
                                          ReceiptNo = cad.ReceiptNo,
                                          PaymentMode = cad.PaymentMode,
                                          IsAdvanceReceipt = true,
                                          CreatedOn = cad.CreatedOn
                                      }).ToListAsync();
            if (_advanceData.Any())
                _data.AddRange(_advanceData);

            int total = _data.Count();
            _data = _genericMethodUtility.UsePagingSortingInData(_data, param.PageNo, param.PageSize, "createdOn", false);
            var result = _data.ToList();

            return (result, total);
        }

        public async Task<(List<PaymentCollectionDetailsViewModel> list, int total)> PaymentHistoryDetailsByBillNo(BaseSearchShortParams paramObj, int? billNo)
        {
            int total = 0;
            var _id = await _context.BillingHeaders.Where(t => t.BillNo == billNo).Select(t => t.BillingHeaderId).FirstOrDefaultAsync();
            var paymentcollectiondetails = GetPaymentCollectionDetails(_id);

            if (paymentcollectiondetails != null && paymentcollectiondetails.Count() > 0)
            {
                if (!string.IsNullOrEmpty(paramObj.SearchColumn))
                {
                    paymentcollectiondetails = _genericUtility.FilterListData(paymentcollectiondetails, paramObj.SearchColumn, paramObj.SearchText.ToLower(), paramObj.SearchDataType);
                }
                total = paymentcollectiondetails.Count();

                paymentcollectiondetails = _genericUtility.UsePagingSortingInData(paymentcollectiondetails, paramObj.PageNo, paramObj.PageSize, paramObj.OrderByColumn, paramObj.OrderBy);

            }

            return (paymentcollectiondetails, total);
        }

        /// <summary>
        /// Method to get payment collection info by billing header id
        /// </summary>
        /// <param name="billingHeaderId"></param>
        /// <returns></returns>
        public async Task<Paymentcollection> GetPaymentCollectionInfoByBillingId(long billingHeaderId)
        {
            return await _context.Paymentcollections.FirstOrDefaultAsync(pc => pc.BillingHeaderId == billingHeaderId && pc.IsActive == true && pc.IsDeleted == false);
        }

        public async Task<List<BillingHdrInfoViewModel>> GetBillingHeaderBillDueDateAsync(DateTime currentDate, CancellationToken cancellationToken = default)
        {
            var dueDateUtc = DateTime.SpecifyKind(currentDate.Date, DateTimeKind.Utc);

            var billingHeaders = await (from bh in _context.BillingHeaders
                                        join cbs in _context.ConsumerBillingSummaries
                                        on bh.ConsumerId equals cbs.ConsumerId
                                        where bh.BillStatus == BillStatus.Validated.ToString()
                                        && (bh.BillDueDate >= dueDateUtc && bh.BillDueDate < dueDateUtc.AddDays(1)) 
                                        select new BillingHdrInfoViewModel
                                        {
                                            BillNo = bh.BillNo,
                                            ConsumerId = bh.ConsumerId,
                                            TariffCategoryId = bh.TariffCategoryId,
                                            BillDueDate = bh.BillDueDate,
                                            TotalPayableAmount = bh.TotalPayableAmount,
                                            CurrentDueAmount = bh.CurrentDueAmount,
                                            AdminHierarchyId = bh.AdminHierarchyId,
                                            BillingGroupId = bh.BillingGroupId,
                                            BillingHeaderId = bh.BillingHeaderId,
                                            ConsumerAdvanceAmount = cbs.AdvanceAmount
                                        }).AsNoTracking()
                                          .ToListAsync(cancellationToken)
                                          .ConfigureAwait(false);
            return billingHeaders;
        }
        public async Task<FinancialYearDetailViewModel> GetFinYearDetailsAsync(DateTime current_date, CancellationToken cancellationToken = default)
        {
            var currentDateUtc = DateTime.SpecifyKind(current_date.Date, DateTimeKind.Utc);
            var finYrDetails = await (from fyd in _context.FinancialYearDetails
                                      join fy in _context.FinancialYears on fyd.Finyearid equals fy.Id
                                      where fyd.Enddate >= currentDateUtc && fyd.Startdate <= currentDateUtc
                                      select new FinancialYearDetailViewModel
                                      {
                                          Finyearid = fyd.Finyearid,
                                          Id = fyd.Id,
                                          Monthname = fyd.Monthname,
                                          Startdate = fyd.Startdate,
                                          Enddate = fyd.Enddate,
                                          Finyearname = fy.Finyearname
                                      }).AsNoTracking()
                                        .FirstOrDefaultAsync(cancellationToken)
                                        .ConfigureAwait(false);
            return finYrDetails;
        }
        public async Task<List<ConsumerBillingSummary>> GetConsumerBillingSummeryDataAsync(List<BillingHdrInfoViewModel> billingHeaders, CancellationToken cancellationToken)
        {
            const int batchSize = 1000;
            var consumerIds = billingHeaders.Select(x => x.ConsumerId).Distinct().ToList();

            var finalResult = new List<ConsumerBillingSummary>();

            foreach (var batch in consumerIds.Chunk(batchSize))
            {
                var data = await _context.ConsumerBillingSummaries
                    .Where(x => batch.Contains(x.ConsumerId))
                    .AsNoTracking()
                    .Select(x => new ConsumerBillingSummary
                    {
                        Id = x.Id,
                        ConsumerId = x.ConsumerId,
                        LastMeterReading = x.LastMeterReading,
                        LastMeterReadingDate = DateTime.SpecifyKind((DateTime)x.LastMeterReadingDate, DateTimeKind.Utc),
                        LastConsumeUnit = x.LastConsumeUnit,
                        AverageReading = x.AverageReading,
                        BillingHeaderId = x.BillingHeaderId,
                        LastBillNo = x.LastBillNo,
                        LastBillAmount = x.LastBillAmount,
                        PaymentCollectionDetailId = x.PaymentCollectionDetailId,
                        LastPaidAmount = x.LastPaidAmount,
                        LastPaymentDate = DateTime.SpecifyKind((DateTime)x.LastPaymentDate, DateTimeKind.Utc),
                        DueAmount = x.DueAmount,
                        AdvanceAmount = x.AdvanceAmount,
                        CreatedOn = DateTime.SpecifyKind((DateTime)x.CreatedOn, DateTimeKind.Utc),
                        Createdby = x.Createdby,
                        UpdatedOn = DateTime.SpecifyKind((DateTime)x.UpdatedOn, DateTimeKind.Utc),
                        Updatedby = x.Updatedby,
                    })
                    .ToListAsync(cancellationToken);

                finalResult.AddRange(data);
            }

            return finalResult;
        }
      
        //insert advance amount and updates consumer summaries in a single transaction.
        public async Task InsertAdvanceBufferAsync(List<Paymentcollection> insertBuffer,
                                                   Dictionary<int, decimal> advanceSumByConsumer,
                                                   Dictionary<int, ConsumerBillingSummary>? consumerSummaryMap,
                                                   int batchSize, CancellationToken cancellationToken)
        {
            if (insertBuffer == null || insertBuffer.Count == 0) return;

            // Bulk insert Paymentcollection graph (Paymentcollection + PaymentcollectionDetails)
            var bulkConfig = new BulkConfig
            {
                IncludeGraph = true,
                SetOutputIdentity = true,
                BatchSize = Math.Max(2000, Math.Min(batchSize, insertBuffer.Count))
            };

            // Use a transaction around the bulk operations to guarantee atomicity for the batch
            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await _context.BulkInsertAsync(insertBuffer, bulkConfig,null, null, cancellationToken).ConfigureAwait(false);

                // If we have consumer summaries preloaded, update only affected rows using BulkUpdate (fast)
                if (consumerSummaryMap != null && advanceSumByConsumer != null && advanceSumByConsumer.Count > 0)
                {
                    var toUpdate = new List<ConsumerBillingSummary>(advanceSumByConsumer.Count);
                    foreach (var kv in advanceSumByConsumer)
                    {
                        if (consumerSummaryMap.TryGetValue(kv.Key, out var summary))
                        {
                            // update advance amount (or set according to your business rule)
                            summary.AdvanceAmount = (summary.AdvanceAmount ?? 0m) - kv.Value;
                            toUpdate.Add(summary);
                        }
                    }

                    if (toUpdate.Count > 0)
                    {
                        // Bulk update consumer summaries (only the changed rows)
                        await _context.BulkUpdateAsync(toUpdate, new BulkConfig { BatchSize = Math.Max(2000, toUpdate.Count / 4) }, null, null, cancellationToken).ConfigureAwait(false);
                    }
                }

                await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw;
            }
        }
    }
}
