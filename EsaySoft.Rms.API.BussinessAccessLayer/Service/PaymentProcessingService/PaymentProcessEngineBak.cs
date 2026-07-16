using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Utilities;

namespace EsaySoft.Rms.API.Service.PaymentProcessingService
{
    public class PaymentProcessEngineBak
    {
        private readonly EsaysoftRmsContext _context;

        public PaymentProcessEngineBak(EsaysoftRmsContext context)
        {
            _context = context;
        }

        #region Monthly Payment Process
        private void PerformUnPaidProcessing(int billGrId, int month, int year, int billmonthId, int billyrId)
        {
            //billmonth = (billmonth.Length < 2) ? billmonth = "0" + billmonth : billmonth;
            var finYr = (from fyd in _context.FinancialYearDetails
                         join fy in _context.FinancialYears on fyd.Finyearid equals fy.Id
                         where fyd.Finyearid == billyrId && fyd.Id == billmonthId
                         select new { monthname = fyd.Monthname, startdt = fyd.Startdate, compid = fy.Companyid }).FirstOrDefault();
            int fyear = finYr.startdt.Year;
            int fymonth = finYr.startdt.Month;

            string billmonth = (month < 10) ? billmonth = "0" + month.ToString() : month.ToString();

            var yrMon = fyear.ToString() + fymonth.ToString(); // billmonth;

            var result = _context.BillingHeaders
                    .Join(
                        _context.Consumers,
                        tb => tb.ConsumerId,  // Key selector for TempTransBills
                        c => c.Consumerid,    // Key selector for Consumers
                        (tb, c) => new { TempTransBill = tb, Consumer = c } // Result selector
                    )
                    .Where(joined => joined.Consumer.Billinggroupid == billGrId &&
                    joined.TempTransBill.YearMonth == yrMon &&
                    !_context.Paymentcollections
                        .Any(pc => pc.Paymentcollectionmonth == int.Parse(billmonth) &&
                            pc.Paymentcollectionyear == year &&
                            pc.Billinggroupid == billGrId &&
                            pc.Billrefid == joined.TempTransBill.BillNo)).Select(o => new
                            {
                                o.TempTransBill.BillNo,
                                o.TempTransBill.ConsumerId,
                                o.TempTransBill.TotalBillAmount
                            }) // select refid
                            .Distinct() // distinct refid values
                            .ToList();

            //var result1 = result.Select{ refid }.Distinct().ToList();
            foreach (var pc in result)
            {
                var dueAmt = (from pc1 in _context.Paymentcollections
                              where pc1.Consumerid == pc.ConsumerId
                              && pc1.Paymentcollectionyear == year && pc1.Billinggroupid == billGrId
                              orderby pc.ConsumerId
                              select new { dueamount = pc1.Dueamount }).LastOrDefault();

                var DivSubDiv = _context.Consumers.Where(i => i.Consumerid == pc.ConsumerId).Select(t => new { t.Adminhierarchyid }).FirstOrDefault();

                Paymentcollection paymentcollection = new Paymentcollection();
                paymentcollection.Paymentcollectionmonth = int.Parse(billmonth);
                paymentcollection.Paymentcollectionyear = year;
                paymentcollection.Consumerid = pc.ConsumerId;
                paymentcollection.Billinggroupid = billGrId;
                paymentcollection.Payableamount = pc.TotalBillAmount + (dueAmt != null ? dueAmt.dueamount : 0);
                paymentcollection.Paidamount = 0;
                paymentcollection.Dueamount = pc.TotalBillAmount + (dueAmt != null ? dueAmt.dueamount : 0); //(0 - pc.Totalbillamount);
                paymentcollection.Paymentcollectionstatus = PaymentCollectionStatus.Completed.ToString();   //"Completed";
                paymentcollection.Billrefid = pc.BillNo;
                paymentcollection.Finyeardetailid = billmonthId;
                paymentcollection.Finyearid = billyrId;

                _context.Paymentcollections.Add(paymentcollection);

            }
            if (result != null && result.Count > 0)
            {
                _context.SaveChanges();
                //context.comm
            }

        }
        public void MonthlyPaymentProcessing(int billyrId, int billmonthId, int billGrId)
        {
            // Get Fin Year
            var finYr = (from fyd in _context.FinancialYearDetails
                         join fy in _context.FinancialYears on fyd.Finyearid equals fy.Id
                         where fyd.Finyearid == billyrId && fyd.Id == billmonthId
                         select new { monthname = fyd.Monthname, startdt = fyd.Startdate, FinancialYr = fy.Finyearname }).FirstOrDefault();
            int billyr = finYr.startdt.Year;
            int billmonth = finYr.startdt.Month;

            #region Perform Unpaid Processing
            PerformUnPaidProcessing(billGrId, billmonth, billyr, billmonthId, billyrId);
            #endregion

            #region Perform Payment Process
            try
            {
                //using (var context = new EsaysoftRmsContext())
                //{
                // get consumers and bill no
                var consumersBillInfo = (from pc1 in _context.Paymentcollections
                                         where pc1.Paymentcollectionmonth == billmonth && pc1.Paymentcollectionyear == billyr
                                               && pc1.Billinggroupid == billGrId && (pc1.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString()    //"Completed"
                                               || pc1.Paymentcollectionstatus == PaymentCollectionStatus.PartPayment.ToString())
                                         select new
                                         {
                                             ConsId = pc1.Consumerid,
                                             BillNo = pc1.Billrefid
                                         }).ToList();

                //billmonth = (billmonth.Length < 2) ? billmonth = "0" + billmonth : billmonth;

                foreach (var cb in consumersBillInfo)
                {
                    var billId = cb.BillNo;
                    var consumerId = cb.ConsId;
                    //int lastMonth = billmonth - 1;
                    int lastMonth = 0;
                    int lastYr = 0;
                    if (billmonth == 1)
                    {
                        lastMonth = 12;
                        lastYr = billyr - 1;
                    }
                    else
                    {
                        lastMonth = billmonth - 1;
                        lastYr = billyr;
                    }
                    // get last month due amount
                    var last_Month_DueAmt = (from pc in _context.Paymentcollections
                                             where pc.Consumerid == consumerId && pc.Paymentcollectionstatus == PaymentCollectionStatus.PaymentProcessed.ToString()  //"Payment Processed"
                                              && pc.Paymentcollectionyear == lastYr && pc.Paymentcollectionmonth == lastMonth
                                             select new { lastMonthDueAmt = pc.Dueamount }).FirstOrDefault();

                    // get payment collection details
                    var paymentColletion = (from pc in _context.Paymentcollections
                                            join bd in _context.BillingDetails on pc.Billrefid equals bd.BillHeaderId
                                            where pc.Billrefid == billId && pc.Consumerid == consumerId
                                            && (pc.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString() || pc.Paymentcollectionstatus == PaymentCollectionStatus.PartPayment.ToString())
                                            && pc.Paymentcollectionyear == billyr && pc.Paymentcollectionmonth == billmonth //&& pc.Billinggroupid == billGrId
                                            select new
                                            {
                                                PaymentcollectionId = pc.Paymentcollectionid,
                                                PayableAmt = pc.Payableamount,
                                                PaidAmt = pc.Paidamount,
                                                DueAmt = pc.Dueamount,
                                                ComponentPrice = bd.TotalPrice,
                                                TariffCategoryId = bd.TariffCategoryId,
                                                TariffComponentId = bd.TariffComponentId,
                                                Paymentcollectionstatus = pc.Paymentcollectionstatus,
                                                Divisionid = pc.Divisionid,
                                                Subdivisionid = pc.Subdivisionid,
                                            }).Distinct().ToList();

                    if (paymentColletion.Count > 0)
                    {
                        // get payment precedence list
                        var paymentPrecedences = (from pp in _context.Paymentprecedences
                                                  where pp.Tariffcategoryid == paymentColletion.FirstOrDefault().TariffCategoryId
                                                  orderby pp.Precedenceno
                                                  select new
                                                  {
                                                      TariffCategoryid = pp.Tariffcategoryid,
                                                      TariffComponentid = pp.Tariffcomponentid,
                                                      SequencePositionNo = pp.Precedenceno
                                                  }).ToList();
                        decimal paidAmt = 0;
                        decimal currDueAmt = paymentColletion.FirstOrDefault().DueAmt ?? 0;
                        decimal currPaidAmt = paymentColletion.FirstOrDefault().PaidAmt;
                        if (last_Month_DueAmt != null && currPaidAmt > 0)
                        {
                            if (currDueAmt == 0)
                            {
                                paidAmt = (paymentColletion.FirstOrDefault().PaidAmt);
                            }
                            else
                            {
                                if (last_Month_DueAmt.lastMonthDueAmt >= 0)
                                {
                                    // for arrear calculation
                                    paidAmt = ((paymentColletion.FirstOrDefault().PaidAmt) - (last_Month_DueAmt.lastMonthDueAmt ?? 0));
                                }
                                else
                                {
                                    // for advance calculation
                                    paidAmt = ((paymentColletion.FirstOrDefault().PaidAmt) - (last_Month_DueAmt.lastMonthDueAmt ?? 0));
                                }
                            }
                        }
                        else
                        {
                            if (last_Month_DueAmt == null)
                                paidAmt = ((paymentColletion.FirstOrDefault().PaidAmt));
                            else
                                paidAmt = (decimal)((paymentColletion.FirstOrDefault().PaidAmt) - (last_Month_DueAmt.lastMonthDueAmt));
                        }
                        //var adjDueAmt = paymentColletion.FirstOrDefault().DueAmt;
                        decimal adjDueAmt = 0;
                        decimal paidAmount = 0;
                        decimal chkDueAmt = 0;
                        // Monthly Payment process table data insert
                        Monthlypaymentprocess paymentprocess = new Monthlypaymentprocess();
                        paymentprocess.Consumerid = consumerId;
                        paymentprocess.Billinggroupid = billGrId;
                        paymentprocess.Monthlypaymentprocessyear = billyr;
                        paymentprocess.Monthlypaymentprocessmonth = billmonth;
                        paymentprocess.Paymentcollectionid = paymentColletion.FirstOrDefault().PaymentcollectionId;
                        paymentprocess.Tariffcategoryid = paymentColletion.FirstOrDefault().TariffCategoryId;
                        paymentprocess.Payableamount = paymentColletion.FirstOrDefault().PayableAmt;
                        paymentprocess.Paidamount = paymentColletion.FirstOrDefault().PaidAmt;
                        paymentprocess.Finyearid = billyrId;
                        paymentprocess.Finyeardetailid = billmonthId;
                        paymentprocess.Paymentprocessstatus = PaymentCollectionStatus.Completed.ToString();     // "Completed";

                        // Payment posting table data insert
                        PaymentPosting paymentposting = new PaymentPosting();
                        paymentposting.Finyr = finYr.FinancialYr; //DateTime.Now.Year.ToString();
                        paymentposting.VoucherNo = "";
                        paymentposting.VoucherDate = DateTime.UtcNow;
                        paymentposting.PrefixType = "";
                        paymentposting.BillingMonth = billmonth;
                        paymentposting.BillingYear = billyr;
                        paymentposting.DivisionId = paymentColletion.FirstOrDefault().Divisionid ?? 0;
                        paymentposting.SubDivisionId = paymentColletion.FirstOrDefault().Subdivisionid ?? 0;
                        paymentposting.BillingGroupId = billGrId;
                        paymentposting.PaymentCollectionId = paymentColletion.FirstOrDefault().PaymentcollectionId;
                        paymentposting.DrAmount = paymentColletion.FirstOrDefault().PaidAmt;
                        paymentposting.CrAmount = 0;
                        paymentposting.TransactionType = "";
                        paymentposting.Narration = "";
                        paymentposting.RefVoucherNo = Guid.NewGuid().ToString();
                        paymentposting.ConsumerId = consumerId;
                        paymentposting.CreatedOn = DateTime.SpecifyKind(Convert.ToDateTime(DateTime.Now), DateTimeKind.Utc);
                        List<PaymentPostingDetail> paymentPostingDetails = new List<PaymentPostingDetail>();
                        List<Monthlypaymentprocessdetail> monthlyPaymentProcessDetails = new List<Monthlypaymentprocessdetail>();

                        int i = 1;
                        foreach (var pp in paymentPrecedences)
                        {   // details table data insert
                            var compPrice = paymentColletion.Where(i => i.TariffComponentId == pp.TariffComponentid
                                                                   && (i.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString() || i.Paymentcollectionstatus == PaymentCollectionStatus.PartPayment.ToString())
                                                                   ).FirstOrDefault();
                            if (compPrice != null)
                            {
                                if (compPrice.ComponentPrice > 0)
                                {
                                    paidAmount = compPrice.PaidAmt;
                                    if (paidAmount > 0)
                                    {
                                        paidAmt -= compPrice.ComponentPrice ?? 0;
                                    }
                                    else
                                    {
                                        //paidAmt = paidAmount;
                                        if (paidAmt > 0)
                                        {
                                            adjDueAmt -= (paidAmt - compPrice.ComponentPrice ?? 0);
                                            paidAmt = 0;
                                        }
                                        else
                                        {
                                            adjDueAmt += compPrice.ComponentPrice ?? 0;
                                        }
                                    }

                                    //Save payment process details
                                    Monthlypaymentprocessdetail paymentprocessdtl = new Monthlypaymentprocessdetail();
                                    paymentprocessdtl.Monthlypaymentprocessid = paymentprocess.Monthlypaymentprocessid;
                                    paymentprocessdtl.Paymentcollectionid = paymentColletion.FirstOrDefault().PaymentcollectionId;
                                    paymentprocessdtl.Tariffcategoryid = pp.TariffCategoryid;
                                    paymentprocessdtl.Tariffcomponentid = pp.TariffComponentid;
                                    paymentprocessdtl.Componentamount = compPrice.ComponentPrice;
                                    if (paidAmt > 0)
                                    {
                                        paymentprocessdtl.Componentpaidamount = compPrice.PaidAmt > 0 ? compPrice.ComponentPrice : paidAmt;
                                        paymentprocessdtl.Componentdueamount = compPrice.PaidAmt > 0 ? 0 : (paidAmt - compPrice.ComponentPrice);
                                    }
                                    else
                                    {
                                        paymentprocessdtl.Componentpaidamount = compPrice.PaidAmt > 0 ? (chkDueAmt >= 0 ? (compPrice.ComponentPrice + paidAmt) : 0) : paidAmt;
                                        paymentprocessdtl.Componentdueamount = compPrice.PaidAmt > 0 ? paidAmt : (paidAmt - compPrice.ComponentPrice);
                                    }
                                    paymentprocessdtl.Totaladjustmentamount = compPrice.PaidAmt > 0 ? paidAmt : -adjDueAmt;
                                    chkDueAmt = paymentprocessdtl.Totaladjustmentamount ?? 0;
                                    paymentprocessdtl.Paymentprocessstatus = PaymentCollectionStatus.Completed.ToString();   //"Completed";
                                    monthlyPaymentProcessDetails.Add(paymentprocessdtl);

                                    // Payment Posting Details table data insert
                                    //long? ledgerId = _context.Tariffcategories.Where(o => o.Tariffcategoryid == pp.TariffCategoryid).FirstOrDefault().LedgerId;
                                    //long? parentLedgerId = _context.Tariffcomponents.Where(c => c.SubLedgerId == pp.TariffComponentid).FirstOrDefault().SubLedgerId;
                                    long? ledgerId = _context.Tariffcomponents.Where(o => o.TariffComponentId == pp.TariffComponentid).FirstOrDefault().LedgerId;
                                    PaymentPostingDetail paymentpostingdetail = new PaymentPostingDetail();
                                    paymentpostingdetail.PaymentPostingId = paymentposting.PaymentPostingId;
                                    paymentpostingdetail.SerialNo = i;
                                    paymentpostingdetail.TariffCategoryId = pp.TariffCategoryid;
                                    paymentpostingdetail.TariffComponentId = pp.TariffComponentid;
                                    paymentpostingdetail.LedgerId = (int)ledgerId;
                                    //paymentpostingdetail.ParentLedgerId = (int?)parentLedgerId;
                                    if (paidAmt > 0)
                                    {
                                        paymentpostingdetail.AmtCr = compPrice.ComponentPrice ?? 0;
                                        paymentpostingdetail.AmtDr = compPrice.PaidAmt > 0 ? compPrice.ComponentPrice ?? 0 : paidAmt;
                                    }
                                    else
                                    {
                                        paymentpostingdetail.AmtCr = compPrice.PaidAmt > 0 ? (compPrice.ComponentPrice + paidAmt) ?? 0 : paidAmt;
                                        paymentpostingdetail.AmtDr = compPrice.ComponentPrice ?? 0;
                                    }
                                    paymentpostingdetail.Narration = "";
                                    paymentPostingDetails.Add(paymentpostingdetail);
                                    i++;
                                }
                            }
                        }
                        paymentprocess.Monthlypaymentprocessdetails = monthlyPaymentProcessDetails;
                        paymentprocess.Totaladjustmentamount = paidAmount > 0 ? paidAmt : -adjDueAmt;
                        _context.Monthlypaymentprocesses.Add(paymentprocess);
                        var pcId = paymentColletion.FirstOrDefault().PaymentcollectionId;

                        // update payment collection details
                        var paymentcollDtl = _context.PaymentcollectionDetails.Where(p => p.Paymentcollectionid == pcId && (p.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString() || p.Paymentcollectionstatus == PaymentCollectionStatus.PartPayment.ToString())).ToList();
                        foreach (var pcd in paymentcollDtl)
                        {
                            //PaymentcollectionDetail paymentcollectionDetail = new PaymentcollectionDetail();
                            pcd.Paymentcollectionstatus = PaymentCollectionStatus.PaymentProcessed.ToString();    //"Payment Processed";
                            _context.PaymentcollectionDetails.Update(pcd);
                        }
                        // update payment collection
                        //Paymentcollection paymentcoll = _context.Paymentcollections.Where(x => x.Paymentcollectionid == pcId && (x.Paymentcollectionstatus == "Completed" || x.Paymentcollectionstatus == "PartPayment")).FirstOrDefault();
                        Paymentcollection paymentcoll = _context.Paymentcollections.Where(x => x.Paymentcollectionid == pcId && (x.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString() || x.Paymentcollectionstatus == PaymentCollectionStatus.PartPayment.ToString())).FirstOrDefault();
                        paymentcoll.Paymentcollectionstatus = PaymentCollectionStatus.PaymentProcessed.ToString();      //"Payment Processed";
                        _context.Paymentcollections.Update(paymentcoll);

                        // Save Payment Posting header details
                        paymentposting.PaymentPostingDetaiils = paymentPostingDetails;
                        _context.PaymentPostings.Add(paymentposting);

                        _context.SaveChanges();

                    }
                }
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            #endregion
        }
        #endregion

        #region Daily Payment process
        //------ Old Method - to be removed after testing
        public void DailyPaymentProcessing_Old(DateTime current_date)
        {
            // Get Fin Year
            var finYr = (from fyd in _context.FinancialYearDetails
                         join fy in _context.FinancialYears on fyd.Finyearid equals fy.Id
                         where fyd.Enddate >= current_date && fyd.Startdate <= current_date
                         select new
                         {
                             Finyearid = fyd.Finyearid,
                             Finyeardetailid = fyd.Id,
                             monthname = fyd.Monthname,
                             startdt = fyd.Startdate,
                             enddt = fyd.Enddate,
                             FinancialYr = fy.Finyearname
                         }).FirstOrDefault();


            int billyr = current_date.Year;
            int billmonth = current_date.Month;

            #region Perform Payment Process
            try
            {
                // get consumers and bill no
                var consumersBillInfo = (from pcd in _context.PaymentcollectionDetails
                                         join pc in _context.Paymentcollections on pcd.Paymentcollectionid equals pc.Paymentcollectionid
                                         join c in _context.Consumers on pc.Consumerid equals c.Consumerid
                                         where pcd.Paymentcollectiondate < current_date
                                               && pcd.IsProcessed == false
                                               && c.IsActive == true && c.IsDeleted == false
                                         //&& (pcd.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString()    //"Completed"
                                         //|| pcd.Paymentcollectionstatus == PaymentCollectionStatus.PartPayment.ToString()) 
                                         //&& pc.Billinggroupid == billGrId
                                         select new
                                         {
                                             ConsId = pc.Consumerid,
                                             BillNo = pc.Billrefid,
                                             BillGrId = pc.Billinggroupid,
                                             Paymentcollectiondate = pcd.Paymentcollectiondate,
                                             PaymentcollectionId = pcd.Paymentcollectionid,
                                             PayableAmt = pcd.Payableamount,
                                             PaidAmt = pcd.Paidamount,
                                             DueAmt = pcd.Dueamount,
                                             CreditBalance = c.CreditBalence
                                         }).ToList();

                foreach (var cb in consumersBillInfo)
                {
                    var billId = cb.BillNo;
                    var consumerId = cb.ConsId;
                    int billGrId = (int)cb.BillGrId!;
                    decimal creditBalance = cb.CreditBalance ?? 0;
                    decimal Paid_Amount = cb.PaidAmt;
                    DateTime Paymentcollectiondate = (DateTime)cb.Paymentcollectiondate;

                    // get last day due amount
                    var component_dueamt = (from bd in _context.BillingDetails
                                            join bh in _context.BillingHeaders on bd.BillNo equals bh.BillNo
                                            join tc in _context.Tariffcomponents on bd.TariffComponentId equals tc.TariffComponentId
                                            where bd.BillStatus == BillStatus.Validated.ToString()
                                            && bd.BillNo == billId
                                            select new
                                            {
                                                TariffCategoryId = bd.TariffCategoryId,
                                                TariffComponentId = bd.TariffComponentId,
                                                PayableAmount = bd.TotalPrice,
                                                DueAmount = bd.DueAmount,
                                                SubsidyAmount = bh.TotalSubsidyAmount,
                                                SlabType = bd.SlabType,
                                                CategoryType = tc.CategoryTypeId
                                            }).ToList();

                    if (consumersBillInfo.Count > 0)
                    {
                        // get payment precedence list
                        var paymentPrecedences = (from pp in _context.Paymentprecedences
                                                  where pp.Tariffcategoryid == component_dueamt.FirstOrDefault().TariffCategoryId
                                                  orderby pp.Precedenceno
                                                  select new
                                                  {
                                                      TariffCategoryid = pp.Tariffcategoryid,
                                                      TariffComponentid = pp.Tariffcomponentid,
                                                      SequencePositionNo = pp.Precedenceno
                                                  }).OrderBy(p => p.SequencePositionNo).ToList();

                        decimal paidAmt = 0, remAmt = 0;
                        decimal currDueAmt = consumersBillInfo.FirstOrDefault()?.DueAmt ?? 0;
                        decimal currPaidAmt = creditBalance >= 0 ? Paid_Amount : (Paid_Amount - creditBalance);
                        var ordered = component_dueamt //paymentColletion
                            .Join(paymentPrecedences,
                                p => p.TariffComponentId,
                                s => s.TariffComponentid,
                                (p, s) => new { p, s.SequencePositionNo })
                            .OrderBy(x => x.SequencePositionNo)
                            .ToList();

                        decimal totalPaid = currPaidAmt;
                        var paymentAllocations = new List<(int? TariffCategoryId,
                                                           long? TariffComponentId,
                                                           decimal PayableAmount,
                                                           decimal SubsidyAmount,
                                                           decimal AdjustedPayable,
                                                           decimal PaidAmount,
                                                           decimal DueAmount
                                                           )>();

                        decimal remainingPaid = totalPaid;
                        int ctype = 0;
                        foreach (var item in ordered)
                        {
                            decimal payable = item.p.DueAmount ?? 0m; // Ensure decimal, handle null
                            decimal allocatable = Math.Min(totalPaid, payable);
                            decimal subsidy = 0;
                            ctype = item.p.CategoryType ?? 0;

                            decimal adjustedPayable = (decimal)item.p.DueAmount; // - subsidy);
                            if (adjustedPayable < 0) adjustedPayable = 0;

                            decimal paidToComponent = Math.Min(remainingPaid, adjustedPayable);
                            remainingPaid -= paidToComponent;

                            decimal due = adjustedPayable - paidToComponent;
                            paymentAllocations.Add(new(
                                item.p.TariffCategoryId,
                                item.p.TariffComponentId,
                                payable,
                                subsidy,
                                adjustedPayable,
                                paidToComponent,
                                due
                            ));

                            totalPaid -= allocatable;

                            //if (totalPaid <= 0)
                            //    break;
                        }
                        //=======================

                        //var adjDueAmt = paymentColletion.FirstOrDefault().DueAmt;
                        decimal adjDueAmt = 0;
                        decimal paidAmount = 0;
                        decimal chkDueAmt = 0;
                        // Monthly Payment process table data insert
                        Monthlypaymentprocess paymentprocess = new Monthlypaymentprocess();
                        paymentprocess.Consumerid = consumerId;
                        paymentprocess.Billinggroupid = billGrId;
                        paymentprocess.Monthlypaymentprocessyear = billyr;
                        paymentprocess.Monthlypaymentprocessmonth = billmonth;
                        paymentprocess.Paymentcollectionid = consumersBillInfo.FirstOrDefault()?.PaymentcollectionId;
                        paymentprocess.Tariffcategoryid = component_dueamt.FirstOrDefault()?.TariffCategoryId;
                        paymentprocess.Payableamount = consumersBillInfo.FirstOrDefault()?.PayableAmt;
                        paymentprocess.Paidamount = consumersBillInfo.FirstOrDefault()?.PaidAmt;
                        paymentprocess.Dueamount = consumersBillInfo.FirstOrDefault()?.PayableAmt - consumersBillInfo.FirstOrDefault()?.PaidAmt;
                        paymentprocess.Finyearid = finYr?.Finyearid;
                        paymentprocess.Finyeardetailid = finYr?.Finyeardetailid;
                        paymentprocess.CreatedOn = DateTime.SpecifyKind(Convert.ToDateTime(DateTime.Now), DateTimeKind.Utc);
                        paymentprocess.IsActive = true;
                        paymentprocess.Paymentprocessstatus = PaymentCollectionStatus.Completed.ToString();     // "Completed";

                        List<Monthlypaymentprocessdetail> monthlyPaymentProcessDetails = new List<Monthlypaymentprocessdetail>();

                        int i = 1;
                        foreach (var pp in paymentAllocations)
                        {   // details table data insert
                            var compPrice = component_dueamt.Where(i => i.TariffComponentId == pp.TariffComponentId);

                            if (component_dueamt.Count > 0)
                            {
                                if (compPrice.FirstOrDefault()?.DueAmount > 0)
                                {
                                    paidAmount = currPaidAmt;

                                    //Save payment process details
                                    Monthlypaymentprocessdetail paymentprocessdtl = new Monthlypaymentprocessdetail();
                                    paymentprocessdtl.Monthlypaymentprocessid = paymentprocess.Monthlypaymentprocessid;
                                    paymentprocessdtl.Paymentcollectionid = consumersBillInfo.FirstOrDefault()?.PaymentcollectionId;
                                    paymentprocessdtl.Tariffcategoryid = pp.TariffCategoryId;
                                    paymentprocessdtl.Tariffcomponentid = pp.TariffComponentId;
                                    paymentprocessdtl.Componentamount = pp.AdjustedPayable;
                                    paymentprocessdtl.Componentpaidamount = pp.PaidAmount;
                                    paymentprocessdtl.Componentdueamount = pp.DueAmount;
                                    paymentprocessdtl.Totaladjustmentamount = pp.AdjustedPayable;

                                    chkDueAmt = paymentprocessdtl.Totaladjustmentamount ?? 0;
                                    paymentprocessdtl.Paymentprocessstatus = PaymentCollectionStatus.Completed.ToString();   //"Completed";
                                    paymentprocessdtl.CreatedOn = DateTime.SpecifyKind(Convert.ToDateTime(DateTime.Now), DateTimeKind.Utc);
                                    paymentprocessdtl.IsActive = true;

                                    monthlyPaymentProcessDetails.Add(paymentprocessdtl);

                                    var billingDetail = _context.BillingDetails.Where(p => p.BillNo == billId && p.TariffComponentId == pp.TariffComponentId).ToList();
                                    foreach (var d in billingDetail)
                                    {
                                        d.DueAmount = pp.DueAmount;
                                        _context.BillingDetails.Update(d);
                                    }
                                    i++;
                                }
                            }
                        }
                        paymentprocess.Monthlypaymentprocessdetails = monthlyPaymentProcessDetails;
                        paymentprocess.Totaladjustmentamount = paidAmount > 0 ? paidAmt : -adjDueAmt;
                        _context.Monthlypaymentprocesses.Add(paymentprocess);
                        var pcId = consumersBillInfo.FirstOrDefault()?.PaymentcollectionId;

                        // update payment collection details
                        var paymentcollDtl = _context.PaymentcollectionDetails.Where(p => p.Paymentcollectionid == pcId && p.IsProcessed == false).ToList();
                        foreach (var pcd in paymentcollDtl)
                        {
                            //PaymentcollectionDetail paymentcollectionDetail = new PaymentcollectionDetail();
                            pcd.Paymentcollectionstatus = PaymentCollectionStatus.PaymentProcessed.ToString();    //"Payment Processed";
                            pcd.IsProcessed = true;
                            _context.PaymentcollectionDetails.Update(pcd);
                        }

                        _context.SaveChanges();

                    }
                }
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            #endregion
        }
        #endregion
    }
}