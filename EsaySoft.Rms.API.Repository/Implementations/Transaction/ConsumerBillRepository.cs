using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Math;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Linq.Expressions;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class ConsumerBillRepository : Repository<BillingHeader>, IConsumerBillRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public ConsumerBillRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = geneticDataProcessService;
        }

        public async Task<List<AllConsumerBillViewModel>> GetAllConsumerBill()
        {
            return await (from bh in _dbContext.BillingHeaders
                          join c in _dbContext.Consumers on bh.ConsumerId equals c.Consumerid
                          join tc in _dbContext.Tariffcategories on bh.TariffCategoryId equals tc.TariffCategoryId
                          join d in _dbContext.Adminhierarchies on bh.DivisionId equals d.Adminhierarchyid
                          join sd in _dbContext.Adminhierarchies on bh.SubDivisionId equals sd.Adminhierarchyid
                          join bg in _dbContext.Billinggroups on bh.BillingGroupId equals bg.Billinggroupid
                          orderby bh.BillNo
                          select new AllConsumerBillViewModel
                          {
                              ConsumerId = c.Consumerid,
                              Consumernumber = c.ConsumerNo,
                              Consumername = c.Fullname,
                              Tariffcategorydesc = tc.TariffCategoryLongDesc,
                              Billno = bh.BillNo ?? 0,
                              Createddate = bh.BillDate,
                              Divisiondesc = d.Adminhierarchylongdesc,
                              Subdivisionname = sd.Adminhierarchylongdesc,
                              Billinggroupdesc = bg.Billinggrouplongdesc,
                              Totalbillamount = bh.TotalBillAmount,
                              Totalprice = bh.TotalPayableAmount,
                              Yearmonth = bh.YearMonth
                          }).ToListAsync();
        }

        public async Task<ConsumerBillDetail> GetConsumerBillByRefId(int refId, string utilityName)
        {
            var billComponents = await (from bd in _dbContext.BillingDetails
                                        join tc in _dbContext.Tariffcomponents on bd.TariffComponentId equals tc.TariffComponentId
                                        where bd.BillNo == refId
                                        select new BillComponent
                                        {
                                            Tariffcomponentlongdesc = tc.TariffComponentLongDesc,
                                            Totalprice = bd.TotalPrice ?? 0,
                                        }).ToListAsync();

            if (billComponents == null || billComponents.Count == 0)
            {
                return null;
            }

            //get componentid
            var result = (from tcomp in _dbContext.Tariffcomponents
                          join tmp in _dbContext.BillingDetails on tcomp.TariffComponentId equals tmp.TariffComponentId
                          where tmp.BillNo == refId
                          select new
                          {
                              componentid = tcomp.TariffComponentId
                          }).FirstOrDefault();
            //if(result !=null)
            List<BillComponentDetails> bill_Component_Details = new();
            if (utilityName.ToUpper() == ServiceType.ENERGY.ToString())
            {

                ////get component details
                //var componentDetails = (from todconf in _dbContext.Todmeterconfigs
                //                        join todconfdtl in _dbContext.Todmeterconfigdetails
                //                        on todconf.Todmeterconfigid equals todconfdtl.Todmeterconfigid
                //                        where todconfdtl.Componentid == result.componentid
                //                        select new
                //                        {
                //                            todconfigid = todconf.Todmeterconfigid,
                //                            toddesc = todconf.Todmeterconfiglongdesc,
                //                            todprice = todconfdtl.Unitprice
                //                        }).ToList();
                //get tod readings
                var todreadings = (from con in _dbContext.Consumers
                                   join mr in _dbContext.Meterreadings on con.Meterid equals mr.Meterid
                                   join tmp in _dbContext.BillingHeaders on con.Consumerid equals tmp.ConsumerId
                                   join bd in _dbContext.BillingDetails on tmp.BillingHeaderId equals bd.BillHeaderId
                                   where tmp.BillNo == refId && bd.TariffComponentId == result.componentid &&
                                   tmp.IsCancel == false
                                   select new
                                   {
                                       pf = mr.Powerfactorrefvalue,
                                       kwh1 = mr.Kwhimp1 ?? 0,
                                       kwh2 = mr.Kwhimp2 ?? 0,
                                       kwh3 = mr.Kwhimp3 ?? 0,
                                       kwh4 = mr.Kwhimp4 ?? 0,
                                       kwh5 = mr.Kwhimp5 ?? 0,
                                       kwh6 = mr.Kwhimp6 ?? 0,
                                       kwh7 = mr.Kwhimp7 ?? 0,
                                       kwh8 = mr.Kwhimp8 ?? 0,
                                       kvah1 = mr.Kvahimp1 ?? 0,
                                       kvah2 = mr.Kvahimp2 ?? 0,
                                       kvah3 = mr.Kvahimp3 ?? 0,
                                       kvah4 = mr.Kvahimp4 ?? 0,
                                       kvah5 = mr.Kvahimp5 ?? 0,
                                       kvah6 = mr.Kvahimp6 ?? 0,
                                       kvah7 = mr.Kvahimp7 ?? 0,
                                       kvah8 = mr.Kvahimp8 ?? 0,
                                       kvah = mr.Kvahimp ?? 0,
                                   }).FirstOrDefault();
                var i = 1;


                //foreach (var itm in componentDetails)
                //{//For TOD data
                //    BillComponentDetails billComponentDetails = new();
                //    billComponentDetails.Todconfigdesc = itm.toddesc;
                //    billComponentDetails.Todprice = itm.todprice ?? 0;
                //    if (i == 1)
                //    {
                //        billComponentDetails.Todmeterconfigid = itm.todconfigid;
                //        billComponentDetails.Todunit = todreadings.kwh1;
                //        billComponentDetails.Todamount = todreadings.kwh1 * (itm.todprice ?? 0);
                //    }
                //    if (i == 2)
                //    {
                //        billComponentDetails.Todmeterconfigid = itm.todconfigid;
                //        billComponentDetails.Todunit = todreadings.kwh2;
                //        billComponentDetails.Todamount = todreadings.kwh2 * (itm.todprice ?? 0);
                //    }
                //    if (i == 3)
                //    {
                //        billComponentDetails.Todmeterconfigid = itm.todconfigid;
                //        billComponentDetails.Todunit = todreadings.kwh3;
                //        billComponentDetails.Todamount = todreadings.kwh3 * (itm.todprice ?? 0);
                //    }
                //    if (i == 4)
                //    {
                //        billComponentDetails.Todmeterconfigid = itm.todconfigid;
                //        billComponentDetails.Todunit = todreadings.kwh4;
                //        billComponentDetails.Todamount = todreadings.kwh4 * (itm.todprice ?? 0);
                //    }
                //    if (i == 5)
                //    {
                //        billComponentDetails.Todmeterconfigid = itm.todconfigid;
                //        billComponentDetails.Todunit = todreadings.kwh5;
                //        billComponentDetails.Todamount = todreadings.kwh5 * (itm.todprice ?? 0);
                //    }
                //    if (i == 6)
                //    {
                //        billComponentDetails.Todmeterconfigid = itm.todconfigid;
                //        billComponentDetails.Todunit = todreadings.kwh6;
                //        billComponentDetails.Todamount = todreadings.kwh6 * (itm.todprice ?? 0);
                //    }
                //    if (i == 7)
                //    {
                //        billComponentDetails.Todmeterconfigid = itm.todconfigid;
                //        billComponentDetails.Todunit = todreadings.kwh7;
                //        billComponentDetails.Todamount = todreadings.kwh7 * (itm.todprice ?? 0);
                //    }
                //    if (i == 8)
                //    {
                //        billComponentDetails.Todmeterconfigid = itm.todconfigid;
                //        billComponentDetails.Todunit = todreadings.kwh8;
                //        billComponentDetails.Todamount = todreadings.kwh8 * (itm.todprice ?? 0);
                //    }
                //    i = i + 1;
                //    bill_Component_Details.Add(billComponentDetails);
                //}
            }
            var consumerBillDetail = await (from bh in _dbContext.BillingHeaders
                                            join c in _dbContext.Consumers on bh.ConsumerId equals c.Consumerid
                                            join tc in _dbContext.Tariffcategories on bh.TariffCategoryId equals tc.TariffCategoryId
                                            join d in _dbContext.Adminhierarchies on bh.DivisionId equals d.Adminhierarchyid
                                            join sd in _dbContext.Adminhierarchies on bh.SubDivisionId equals sd.Adminhierarchyid
                                            join bg in _dbContext.Billinggroups on bh.BillingGroupId equals bg.Billinggroupid
                                            where bh.BillNo == refId
                                            select new ConsumerBillDetail
                                            {
                                                Consumername = c.Fullname!,
                                                Tariffcategory = tc.TariffCategoryLongDesc!,
                                                Billno = bh.BillNo ?? 0,
                                                Billdate = bh.BillDate,
                                                Totalbillamount = bh.TotalBillAmount,
                                                BillComponents = billComponents,
                                                BillComponentDetails = bill_Component_Details,
                                                BillDueDate = bh.BillDueDate,
                                                RebateAmount = bh.TotalRebateAmount,
                                                PayableAmount = bh.CurrentDueAmount,
                                                Yearmonth = bh.YearMonth!,
                                                ConsumerNo = c.ConsumerNo,
                                                Msn = c.Meterid,
                                                Divisiondesc = d.Adminhierarchylongdesc!,
                                                Subdivisionname = sd.Adminhierarchylongdesc!,
                                                Billinggroupdesc = bg.Billinggroupsyscode!,
                                                SubsidyAmount = bh.TotalSubsidyAmount ?? 0,
                                                TaxAmount = bh.TotalTaxAmount!,
                                                ArrearAmount = bh.ArrearAmount ?? 0,
                                                ConsumeUnit = bh.TotalConsumtionUnit,
                                                AdjustAmount = (bh.TotalPayableAmount - bh.CurrentDueAmount) * -1
                                            }
                                          ).FirstOrDefaultAsync();

            return consumerBillDetail;
        }

        public async Task<BillModel> BulkBillCancellationSearch(long BillGroupId, int FinYearId, int FinYearDetailId, int[]? adminHierarchyIds, int[]? SupplyType, int[]? TarrifCode)
        {
            BillModel billmodel = new BillModel();
            bool Iscancellable = true;
            string StatusMessage = "";
            var query = from tmp in _dbContext.BillingHeaders
                        join tc in _dbContext.Tariffcategories on tmp.TariffCategoryId equals tc.TariffCategoryId
                        join st in _dbContext.Supplytypes on tc.SupplyTypeId equals st.Supplytypeid
                        join c in _dbContext.Consumers on tmp.ConsumerId equals c.Consumerid
                        where tmp.BillingGroupId == BillGroupId
                              && tmp.FinyearId == FinYearId
                              && tmp.FinyearDetailId == FinYearDetailId
                              && (tmp.BillStatus == "Validated" || tmp.BillStatus == "Processed")
                              && tmp.IsCancel == false
                        select new
                        {
                            AdminHiererchyId = c.Adminhierarchyid,
                            Tariffcategoryid = tmp.TariffCategoryId,
                            TarrifCode = tc.TariffCategorySysCode,
                            Supplytypeid = st.Supplytypeid,
                            Supplytype = st.Supplytypesyscode,
                            Refid = tmp.BillNo,
                            Consumerid = tmp.ConsumerId,
                            ConsumerNo = c.ConsumerNo,
                            Totalbillamount = tmp.TotalBillAmount,
                            Tariffcategorydesc = tc.TariffCategoryLongDesc
                        };

            if (adminHierarchyIds != null && adminHierarchyIds.Length > 0)
            {
                query = query.Where(tmp => tmp.AdminHiererchyId > 0 && adminHierarchyIds.Contains(tmp.AdminHiererchyId));
            }
            if (TarrifCode != null && TarrifCode.Length > 0)
            {
                query = query.Where(tmp => tmp.Tariffcategoryid > 0 && TarrifCode.Contains(tmp.Tariffcategoryid));
            }

            if (SupplyType != null && SupplyType.Length > 0)
            {
                query = query.Where(tmp => tmp.Supplytypeid > 0 && SupplyType.Contains(tmp.Supplytypeid));
            }

            var billdetails = await query.Select(tmp => new BillDetails
            {
                BillNo = tmp.Refid,
                ConsumerID = tmp.Consumerid,
                ConsumerNo = tmp.ConsumerNo,
                Totalbillamount = tmp.Totalbillamount,
                Tariffcategorydesc = tmp.Tariffcategorydesc,
                SupplyType = tmp.Supplytype,
                Paybleamount = tmp.Totalbillamount,
                Paidamount = Convert.ToDecimal("0.00")
            }).ToListAsync();

            var payments_query = await (from bill in query
                                        join payment in _dbContext.Paymentcollections
                                            on bill.Refid equals payment.Billrefid
                                        where
                                            payment.IsActive == true
                                            && payment.IsDeleted != true
                                            && payment.Billinggroupid == BillGroupId
                                            && payment.Finyearid == FinYearId
                                            && payment.Finyeardetailid == FinYearDetailId
                                        group payment by new { payment.Billrefid } into g
                                        select new
                                        {
                                            Billrefid = g.Key.Billrefid,
                                            TotalPaid = g.Sum(p => p.Paidamount)
                                        }).ToListAsync();

            if (payments_query != null && payments_query.Count() > 0)
            {
                var paymentDict = payments_query.ToDictionary(p => p.Billrefid, p => p.TotalPaid);

                foreach (var bill in billdetails)
                {
                    if (paymentDict.TryGetValue(bill.BillNo, out var paid))
                    {
                        bill.Paidamount = paid;
                        StatusMessage += bill.BillNo + ",";
                        Iscancellable = false;
                    }
                }
            }

            billmodel.billdetails = billdetails;
            if (Iscancellable != true)
            {
                billmodel.StatusMessage = "Please cancel the paid Bills to proceed";
            }
            else
            {
                billmodel.StatusMessage = "";
            }
            billmodel.Iscancellable = Iscancellable;
            return billmodel;
        }

        public async Task<List<BillingConsumer>> GetConsumerForBillGenerateByParams(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            int iPageNo = billGenerationScheduleParam.PageNo;
            int iPagesize = billGenerationScheduleParam.PageSize;
            int totalnoRowCnt = 0;

            var finYr = (from fyd in _dbContext.FinancialYearDetails
                         join fy in _dbContext.FinancialYears on fyd.Finyearid equals fy.Id
                         where fyd.Finyearid == billGenerationScheduleParam.FinYearId
                         && fyd.Id == billGenerationScheduleParam.billMonthId
                         select new { compid = fy.Companyid, billMonth = fyd.Monthno, billYear = fy.Finyearname }).FirstOrDefault();
            string yearMonth = finYr.billYear.ToString() + finYr.billMonth.ToString();

            var billingConsumer = await (from c in _dbContext.Consumers
                                         join p in _dbContext.Persons on c.PersonId equals p.PersonId
                                         join ctcs in _dbContext.Consumertariffcategorysupplytypes on c.Consumerid equals ctcs.Consumerid
                                         join tc in _dbContext.Tariffcategories on ctcs.Tariffcategoryid equals tc.TariffCategoryId
                                         join mr in _dbContext.Meterreadings on c.Meterid equals mr.Meterid into meterReadings
                                         from mr in meterReadings.DefaultIfEmpty()
                                         join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid
                                         join bcy in _dbContext.Billingcycles on c.Billingcycleid equals bcy.Billingcycleid into billingCycle
                                         from bcy in billingCycle.DefaultIfEmpty()
                                         where mr.Finyearid == billGenerationScheduleParam.FinYearId && mr.Finyeardetailid == billGenerationScheduleParam.billMonthId && (mr.Validationstatus == 355 || mr.Validationstatus == 357) &&
                                               c.Adminhierarchyid == billGenerationScheduleParam.adminHierarchyId && c.Billinggroupid == billGenerationScheduleParam.billingGroupId && c.IsActive == true
                                               && !(from t in _dbContext.BillingHeaders where t.FinyearId == billGenerationScheduleParam.FinYearId && t.FinyearDetailId == billGenerationScheduleParam.billMonthId && t.BillStatus != "Cancelled" select t.ConsumerId).Distinct().Contains(c.Consumerid)
                                         orderby c.Consumerid
                                         select new BillingConsumer
                                         {
                                             Consumerid = c.Consumerid,
                                             ConsumerNo = c.ConsumerNo,
                                             Prvconsumerid = c.Prvconsumerid,
                                             Consumername = ($"{p.FirstName} " ?? "") + (p.LastName ?? ""),
                                             Lastmonthreading = mr.Meterpastreading ?? 0,
                                             Currentmonthreading = mr.Metercurrreading ?? 0,
                                             Unitconsumed = mr.Meterconsumeunits ?? 0,
                                             Billinggroup = bg.Billinggrouplongdesc,
                                             Billingfrequency = bcy.Billingcyclelongdesc,
                                             YearMonth = yearMonth,
                                             TariffCategoryDesc = tc.TariffCategoryLongDesc
                                         }).ToListAsync();

            if (billingConsumer != null && billingConsumer.Count > 0)
            {
                if (!string.IsNullOrEmpty(billGenerationScheduleParam.SearchColumn))
                {
                    billingConsumer = _genericUtility.FilterListData(billingConsumer, billGenerationScheduleParam.SearchColumn, billGenerationScheduleParam.SearchText.ToLower(), billGenerationScheduleParam.SearchDataType);
                }
                totalnoRowCnt = billingConsumer.Count;
                billingConsumer = _genericUtility.UsePagingSortingInData(billingConsumer, iPageNo, iPagesize, billGenerationScheduleParam.OrderByColumn, billGenerationScheduleParam.OrderBy);
                billingConsumer.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
            }

            return billingConsumer;
        }

        public async Task<List<BillingConsumer>> GetConsumerForGeneratedBillByParams(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            int iPageNo = billGenerationScheduleParam.PageNo;
            int iPagesize = billGenerationScheduleParam.PageSize;
            int totalnoRowCnt = 0;

            var finYr = (from fyd in _dbContext.FinancialYearDetails
                         join fy in _dbContext.FinancialYears on fyd.Finyearid equals fy.Id
                         where fyd.Finyearid == billGenerationScheduleParam.FinYearId
                         && fyd.Id == billGenerationScheduleParam.billMonthId
                         select new { compid = fy.Companyid, billMonth = fyd.Monthno, billYear = fy.Finyearname }).FirstOrDefault();
            string yearMonth = finYr.billYear.ToString() + finYr.billMonth.ToString();

            var query = await (from c in _dbContext.Consumers
                               join p in _dbContext.Persons on c.PersonId equals p.PersonId
                               join mr in _dbContext.Meterreadings on c.Meterid equals mr.Meterid
                               join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid
                               join bcy in _dbContext.Billingcycles on c.Billingcycleid equals bcy.Billingcycleid into billingCycleJoin
                               from bcy in billingCycleJoin.DefaultIfEmpty()
                               join t in _dbContext.BillingHeaders on c.Consumerid equals t.ConsumerId into tempTransBillJoin
                               from t in tempTransBillJoin.DefaultIfEmpty()
                               where mr.Finyearid == billGenerationScheduleParam.FinYearId && mr.Finyeardetailid == billGenerationScheduleParam.billMonthId && mr.Validationstatus == (int)MeterValidationTypeEnum.Valid
                                    && t.FinyearId == billGenerationScheduleParam.FinYearId && t.FinyearDetailId == billGenerationScheduleParam.billMonthId
                                    && c.Adminhierarchyid == billGenerationScheduleParam.adminHierarchyId
                                    && c.Billinggroupid == billGenerationScheduleParam.billingGroupId
                                    && t.BillStatus != BillStatus.Cancelled.ToString()
                                    && c.IsActive == true
                               //&& t.YearMonth == yearMonth
                               orderby c.Consumerid
                               select new BillingConsumer
                               {
                                   Consumerid = c.Consumerid,
                                   ConsumerNo = c.ConsumerNo,
                                   Prvconsumerid = c.Prvconsumerid,
                                   Consumername = ($"{p.FullName} " ?? ""), // + (p.LastName ?? ""),
                                   Lastmonthreading = mr.Meterpastreading ?? 0,
                                   Currentmonthreading = mr.Metercurrreading ?? 0,
                                   Unitconsumed = mr.Meterconsumeunits ?? 0,
                                   Billinggroup = bg.Billinggrouplongdesc,
                                   Status = (t == null || t.BillStatus == null ? BillStatus.New.ToString() : t.BillStatus),
                                   Billamount = (t == null || t.TotalBillAmount == null ? 0 : (decimal)t.TotalBillAmount),
                                   Refid = t.BillNo ?? 0,
                                   Billingfrequency = bcy.Billingcyclelongdesc ?? "",
                                   YearMonth = yearMonth ?? "",
                                   Rebateamount = t.TotalRebateAmount ?? 0,
                                   MeterId = c.Meterid ?? "",
                                   ArrearAmount = (decimal)(t == null || t.ArrearAmount == null ? 0 : t.ArrearAmount), //.ArrearAmount ?? 0,
                                   SubsidyAmount = (decimal)(t == null || t.TotalSubsidyAmount == null ? 0 : t.TotalSubsidyAmount),//t.TotalSubsidyAmount ?? 0,
                                   TaxAmount = (decimal)(t == null || t.TotalTaxAmount == null ? 0 : t.TotalTaxAmount),
                                   PayableAmount = (decimal)(t == null || t.CurrentDueAmount == null ? 0 : t.CurrentDueAmount)
                               }).ToListAsync();

            var billedConsumer = query.DistinctBy(c => c.Consumerid).ToList();

            if (billedConsumer != null)
            {
                if (!string.IsNullOrEmpty(billGenerationScheduleParam.SearchColumn))
                {
                    billedConsumer = _genericUtility.FilterListData(billedConsumer, billGenerationScheduleParam.SearchColumn, billGenerationScheduleParam.SearchText.ToLower(), billGenerationScheduleParam.SearchDataType);
                }
                totalnoRowCnt = billedConsumer.Count;
                billedConsumer = _genericUtility.UsePagingSortingInData(billedConsumer, iPageNo, iPagesize, billGenerationScheduleParam.OrderByColumn, billGenerationScheduleParam.OrderBy);
                billedConsumer.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
            }

            return billedConsumer;
        }


        public int CheckPaymentHistory(int billId)
        {
            return _dbContext.PaymentcollectionDetails.Where(t => t.Billrefid == billId && t.Paymentcollectionstatus != PaymentCollectionStatus.Cancelled.ToString()     //"Cancelled"
                                         && t.IsActive == true && t.IsDeleted == false)
                                         .Count();
        }

        public async Task<BillingConsumer> GetConsumerForBillGenerateByConsumerId(BillGenerationScheduleParam billGenerationScheduleParam)
        {
            int iPageNo = billGenerationScheduleParam.PageNo;
            int iPagesize = billGenerationScheduleParam.PageSize;
            int totalnoRowCnt = 0;

            var finYr = (from fyd in _dbContext.FinancialYearDetails
                         join fy in _dbContext.FinancialYears on fyd.Finyearid equals fy.Id
                         where fyd.Finyearid == billGenerationScheduleParam.FinYearId
                         && fyd.Id == billGenerationScheduleParam.billMonthId
                         select new { compid = fy.Companyid, billMonth = fyd.Monthno, billYear = fy.Finyearname }).FirstOrDefault();
            string yearMonth = finYr.billYear.ToString() + finYr.billMonth.ToString();

            var billingConsumer = await (from c in _dbContext.Consumers
                                         join p in _dbContext.Persons on c.PersonId equals p.PersonId
                                         join csi in _dbContext.ConsumerSupplyInfos on c.Consumerid equals csi.ConsumerId
                                         join tc in _dbContext.Tariffcategories on csi.TariffId equals tc.TariffCategoryId
                                         join mr in _dbContext.Meterreadings on new { Meterid = c.Meterid, FinyearId = (int?)billGenerationScheduleParam.FinYearId, FinyearDetailId = (int?)billGenerationScheduleParam.billMonthId }
                                            equals new { Meterid = mr.Meterid, FinyearId = mr.Finyearid, FinyearDetailId = mr.Finyeardetailid } into meterReadings
                                         from mr in meterReadings.DefaultIfEmpty()
                                         join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid
                                         join bcy in _dbContext.Billingcycles on c.Billingcycleid equals bcy.Billingcycleid into billingCycle
                                         from bcy in billingCycle.DefaultIfEmpty()
                                         join bh in _dbContext.BillingHeaders on new { ConsumerId = c.Consumerid, FinyearId = (int)billGenerationScheduleParam.FinYearId, FinyearDetailId = (int)billGenerationScheduleParam.billMonthId }
                                            equals new { ConsumerId = bh.ConsumerId, FinyearId = bh.FinyearId, FinyearDetailId = bh.FinyearDetailId } into billingHeader
                                         from bh in billingHeader.DefaultIfEmpty()
                                         where csi.IsActive == true
                                                && (mr == null || (mr.Finyearid == billGenerationScheduleParam.FinYearId && mr.Finyeardetailid == billGenerationScheduleParam.billMonthId && mr.Validationstatus == 355))
                                                && (!string.IsNullOrEmpty(billGenerationScheduleParam.consumerNo) && c.ConsumerNo == billGenerationScheduleParam.consumerNo)
                                                && (bh == null || (bh.BillStatus != BillStatus.Cancelled.ToString() && !bh.IsCancel))
                                         orderby c.Consumerid
                                         select new BillingConsumer
                                         {
                                             Consumerid = c.Consumerid,
                                             ConsumerNo = c.ConsumerNo,
                                             Prvconsumerid = c.Prvconsumerid,
                                             Consumername = ($"{p.FirstName} " ?? "") + (p.LastName ?? ""),
                                             Lastmonthreading = mr != null ? mr.Meterpastreading ?? 0 : 0,
                                             Currentmonthreading = mr != null ? mr.Metercurrreading ?? 0 : 0,
                                             Unitconsumed = mr != null ? mr.Meterconsumeunits ?? 0 : 0,
                                             Billinggroup = bg.Billinggrouplongdesc,
                                             Billingfrequency = bcy != null ? bcy.Billingcyclelongdesc : null,
                                             YearMonth = yearMonth,
                                             TariffCategoryDesc = tc.TariffCategoryLongDesc,
                                             BillingGroupId = c.Billinggroupid,
                                             BillingGroupSysCode = bg.Billinggroupsyscode,
                                             Refid = bh != null ? bh.BillNo : 0,
                                             Billamount = bh != null ? bh.TotalPayableAmount : 0
                                         }).FirstOrDefaultAsync();

            return billingConsumer;
        }

        public async Task<List<BillingDetailsViewModel>> GetBillDetailsByRefIdConsumerId(int? refId, string searchType, string? consumerNo, int? yearId, int? monthId)
        {
            List<BillingDetailsViewModel> obj = new List<BillingDetailsViewModel>();

            if (searchType == "BillWise")
            {
                obj = await (from t in _dbContext.BillingHeaders
                             join c in _dbContext.Consumers on t.ConsumerId equals c.Consumerid
                             join m in _dbContext.Meterreadings on new { Meterid = c.Meterid, FinyearDetailId = (int?)t.FinyearDetailId, FinyearId = (int?)t.FinyearId }
                                 equals new { Meterid = m.Meterid, FinyearDetailId = m.Finyeardetailid, FinyearId = m.Finyearid }
                             join pc in _dbContext.Paymentcollections on t.BillingHeaderId equals pc.BillingHeaderId into paymentGroup
                             from p in paymentGroup.DefaultIfEmpty() // Left outer join
                             where t.BillNo == refId && t.BillStatus != BillStatus.Cancelled.ToString() && !t.IsCancel
                             select new BillingDetailsViewModel
                             {
                                 ConsumerId = t.ConsumerId,
                                 ConsumerNo = c.ConsumerNo!,
                                 ConsumerName = c.Fullname!,
                                 Prvconsumerid = c.Prvconsumerid,
                                 Meterid = m.Meterid,
                                 MeterPastReading = m.Meterpastreading,
                                 MeterCurrReading = m.Metercurrreading,
                                 MeterConsumeUnits = m.Meterconsumeunits,
                                 TotalBillAmount = t.TotalBillAmount,
                                 Billdate = (DateTime)t.BillDate!,
                                 PaidAmount = p.Paidamount,
                                 Paymentdate = (DateTime?)p.CreatedOn,
                                 BillId = t.BillNo,
                                 PaymentStatus = p.Paymentcollectionstatus,
                                 ScheduledDate = (DateTime?)t.BillDueDate
                             }).Distinct().ToListAsync();
            }
            else if (searchType == "ConsumerWise")
            {
                obj = await (from t in _dbContext.BillingHeaders
                             join c in _dbContext.Consumers on t.ConsumerId equals c.Consumerid
                             join m in _dbContext.Meterreadings on new { Meterid = c.Meterid, FinyearDetailId = (int?)t.FinyearDetailId, FinyearId = (int?)t.FinyearId }
                                 equals new { Meterid = m.Meterid, FinyearDetailId = m.Finyeardetailid, FinyearId = m.Finyearid }
                             join pc in _dbContext.Paymentcollections on t.BillingHeaderId equals pc.BillingHeaderId into paymentGroup
                             from p in paymentGroup.DefaultIfEmpty() // Left outer join
                             where c.ConsumerNo == consumerNo && t.FinyearDetailId == monthId //&& pd.IsAutoPosting == false
                             && t.FinyearId == yearId && t.BillStatus != BillStatus.Cancelled.ToString() && !t.IsCancel
                             select new BillingDetailsViewModel
                             {
                                 ConsumerId = t.ConsumerId,
                                 ConsumerNo = c.ConsumerNo!,
                                 ConsumerName = c.Fullname!,
                                 Prvconsumerid = c.Prvconsumerid,
                                 Meterid = m.Meterid,
                                 MeterPastReading = m.Meterpastreading,
                                 MeterCurrReading = m.Metercurrreading,
                                 MeterConsumeUnits = m.Meterconsumeunits,
                                 TotalBillAmount = t.TotalBillAmount,
                                 Billdate = (DateTime)t.BillDate!,
                                 PaidAmount = p.Paidamount,
                                 BillId = t.BillNo,
                                 PaymentStatus = p.Paymentcollectionstatus,
                                 ScheduledDate = (DateTime?)t.BillDueDate
                             }).Distinct().ToListAsync();
            }
            return obj;
        }

        public async Task<List<BillingHeader>> GetById(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason)
        {
            List<BillingHeader> billingHeaders = new List<BillingHeader>();
            billingHeaders = await (from t in _dbContext.BillingHeaders
                                    where t.BillNo == billId && t.IsCancel == false
                                    select new BillingHeader
                                    {
                                        BillingHeaderId = t.BillingHeaderId,
                                        BillNo = t.BillNo,
                                        ConsumerId = t.ConsumerId,
                                        BillStatus = t.BillStatus,
                                        TotalConsumtionUnit = t.TotalConsumtionUnit,
                                        YearMonth = t.YearMonth,
                                        TariffCategoryId = t.TariffCategoryId,
                                        DivisionId = t.DivisionId,
                                        SubDivisionId = t.SubDivisionId,
                                        BillingGroupId = t.BillingGroupId,
                                        FinyearId = t.FinyearId,
                                        FinyearDetailId = t.FinyearDetailId,
                                        TotalBillAmount = t.TotalBillAmount,
                                        TotalRebateAmount = t.TotalRebateAmount,
                                        TotalPayableAmount = t.TotalPayableAmount,
                                        CancelReasonId = t.CancelReasonId,
                                        CancelReason = t.CancelReason,
                                        CancelOtherReason = t.CancelOtherReason,
                                        CreatedOn = t.CreatedOn,
                                        BillDate = t.BillDate,
                                        BillDueDate = t.BillDueDate,
                                        AdminHierarchyId = t.AdminHierarchyId,
                                        IndividualPrintDate = t.IndividualPrintDate,
                                        BulkPrintDate = t.BulkPrintDate,
                                        ReceiptFilePath = t.ReceiptFilePath,
                                        ReceiptFileName = t.ReceiptFileName,
                                        ArrearAmount = t.ArrearAmount,
                                        CurrentDueAmount = t.CurrentDueAmount,
                                        BillBasis = t.BillBasis,
                                        Createdby = t.Createdby,
                                        TotalSubsidyAmount = t.TotalSubsidyAmount,
                                        ServiceId = t.ServiceId,
                                    }).ToListAsync();
            return billingHeaders;
        }

        public async Task<Dictionary<long, ConsumerMeterInfoViewModel>> GetConsumerMeterReadingsBulkAsync(List<long> consumerIds, int finYearDetailId, int finYearId)
        {
            var query = from a in _dbContext.Consumers.AsNoTracking()
                        join b in _dbContext.Meterreadings.AsNoTracking() on a.Meterid equals b.Meterid
                        join cwm in _dbContext.ConsumerWiseMeters.AsNoTracking() on a.Consumerid equals cwm.ConsumerId
                        where b.Finyearid == finYearId && b.Finyeardetailid == finYearDetailId
                        && b.IsActive && !b.IsDeleted
                        && consumerIds.Contains(a.Consumerid)
                        select new
                        {
                            a.Consumerid,
                            a.Meterid,
                            b.Metercurrreading,
                            b.Meterpastreading,
                            b.Meterconsumeunits,
                            b.Meterpastreadingdate,
                            b.Metercurrentreadingddate,
                            b.cf,
                            cwm.Sanctionload,
                            cwm.Connectionload,
                            b.Meterreadingid,
                            b.Status
                        };

            var result = await query.ToListAsync();

            var dict = result.GroupBy(x => x.Consumerid).ToDictionary(
                        g => g.Key,
                        g =>
                        {
                            var x = g.OrderByDescending(r => r.Meterreadingid).First();
                            return new ConsumerMeterInfoViewModel
                            {
                                MeterNo = x.Meterid,
                                CurrentReading = x.Metercurrreading ?? 0,
                                PreviousReading = x.Meterpastreading ?? 0,
                                CurrentConsumption = x.Meterconsumeunits ?? 0,
                                PreviousReadingDate = x.Meterpastreadingdate,
                                CurrentReadingDate = x.Metercurrentreadingddate,
                                Cf = x.cf,
                                SancLoad = x.Sanctionload ?? 0,
                                ConLoad = x.Connectionload ?? 0,
                                Status = x.Status
                            };
                        });

            return dict;
        }

        public async Task<ConsumerMeterInfoViewModel?> GetConsumerMeterReadingAsync(long consumerId)
        {
            // Project directly into the ViewModel to skip intermediate anonymous object allocation
            var result = await (
                from a in _dbContext.Consumers.AsNoTracking()
                join b in _dbContext.Meterreadings.AsNoTracking() on a.Meterid equals b.Meterid
                join cwm in _dbContext.ConsumerWiseMeters.AsNoTracking() on a.Consumerid equals cwm.ConsumerId
                where a.Consumerid == consumerId
                select new ConsumerMeterInfoViewModel
                {
                    MeterNo = a.Meterid,
                    CurrentReading = b.Metercurrreading ?? 0,
                    PreviousReading = b.Meterpastreading ?? 0,
                    CurrentConsumption = b.Meterconsumeunits ?? 0,
                    PreviousReadingDate = b.Meterpastreadingdate,
                    CurrentReadingDate = b.Metercurrentreadingddate,
                    Cf = b.cf,
                    SancLoad = cwm.Sanctionload ?? 0,
                    ConLoad = cwm.Connectionload ?? 0
                }
            ).FirstOrDefaultAsync();

            return result;
        }

        public async Task<Dictionary<long, PaymentCollectionViewModelv2>> GetConsumerDueAmounts(List<long> headerIds)
        {
            if (headerIds == null || headerIds.Count == 0)
                return new Dictionary<long, PaymentCollectionViewModelv2>();

            var baseHeaders = _dbContext.BillingHeaders.AsNoTracking()
                .Where(h => headerIds.Contains(h.BillingHeaderId)
                            && h.BillStatus == BillStatus.Validated.ToString());

            var result =
                from h in baseHeaders
                from p in _dbContext.PaymentcollectionDetails.AsNoTracking()
                    .Where(p => p.Consumerid == h.ConsumerId
                                && p.Paymentcollectiondate < h.BillDate)
                    .OrderByDescending(p => p.Paymentcollectiondate)
                    .Take(1)
                    .DefaultIfEmpty()
                select new
                {
                    h.ConsumerId,
                    h.BillingHeaderId,
                    h.BillDate,
                    PreviousPaidAmount = p != null ? p.Paidamount : 0,
                    Dueamount = p != null ? p.Dueamount : 0,
                    Paymentcollectiondetailid = p != null ? p.Paymentcollectiondetailid : 0
                };

            var latestPayments = await result
                .GroupBy(x => x.ConsumerId)
                .ToDictionaryAsync(
                    g => g.Key,
                    g =>
                    {
                        var x = g.First();
                        return new PaymentCollectionViewModelv2
                        {
                            Consumerid = x.ConsumerId,
                            Dueamount = x.Dueamount,
                            Paidamount = x.PreviousPaidAmount,
                            Paymentcollectiondetailid = x.Paymentcollectiondetailid,
                            Paymentcollectiondate = x.BillDate
                        };
                    });

            return latestPayments;
        }
    }
}
