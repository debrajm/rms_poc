using Azure.Core;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Reports;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Linq.Expressions;
using ZXing;

namespace EsaySoft.Rms.API.Repository.Implementations.Reports
{
    public class PaymentReportRepository : IPaymentReportRepository
    {
        private readonly EsaysoftRmsContext _context;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;

        public PaymentReportRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService, IAdminHierarchyRepository adminHierarchyRepository)
        {
            _context = dbContext;
            _genericMethodUtility = geneticDataProcessService;
            _adminHierarchyRepository = adminHierarchyRepository;
        }

        public async Task<(List<PaymentConsumerReportViewModel> list, int total)> GetConsumerPaymentReportByParams(PaymentProcessReport paymentProcessReport,
            Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate,
            Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate, Expression<Func<Consumer, bool>> consumerIdPredicate)
        {
            List<PaymentConsumerReportViewModel> results = new();
            foreach (var item in paymentProcessReport.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });
                var query = await (from pc in _context.Paymentcollections
                                   join pcd in _context.PaymentcollectionDetails.Where(modeOfPaymentPredicate).Where(fromandToDatePredicate)
                                      on pc.Paymentcollectionid equals pcd.Paymentcollectionid
                                   join c in _context.Consumers.Where(consumerIdPredicate) on pc.Consumerid equals c.Consumerid
                                   join ctcs in _context.Consumertariffcategorysupplytypes on c.Consumerid equals ctcs.Consumerid
                                   join tc in _context.Tariffcategories on ctcs.Tariffcategoryid equals tc.TariffCategoryId
                                   join chi in _context.Adminhierarchies on item equals chi.Adminhierarchyid
                                   join par in _context.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                   from par in parent.DefaultIfEmpty()
                                   where c.IsActive && !c.IsDeleted
                                  && pcd.Paymentcollectionstatus != PaymentCollectionStatus.Cancelled.ToString()
                                  && pcd.Paymentcollectionstatus != PaymentCollectionStatus.PaymentDtlNotFound.ToString()
                                  && pcd.IsAutoPosting == false && _adminIds.Contains(c.Adminhierarchyid)
                                   select new PaymentConsumerReportViewModel
                                   {
                                       ParentAdminHierarchy = par.Adminhierarchysyscode,
                                       AdminHierarchy = chi.Adminhierarchysyscode,
                                       Consumerid = c.Consumerid,
                                       PaymentDate = pcd.Paymentcollectiondate,
                                       ModeOfPayment = pcd.Paymentmode,
                                       Consumername = c.Fullname,
                                       ConsumerNo = c.ConsumerNo,
                                       Tariffcode = tc.TariffCategoryLongDesc,
                                       PaymentReceiptNumber = pcd.PaymentReceiptNo,
                                       Totalamountbilled = pcd.Payableamount,
                                       Totalamountreceived = pcd.Paidamount
                                   }).ToListAsync();
                results.AddRange(query);
            }
            int total = results.Count;
            results = _genericMethodUtility.UsePagingSortingInData(results, paymentProcessReport.PageNo, paymentProcessReport.PageSize, paymentProcessReport.OrderByColumn, paymentProcessReport.OrderBy);
            return (results, total);
        }

        public async Task<(List<PaymentAreaReportViewModel> list, int total)> GetAreaPaymentReportByParams(PaymentProcessReport paymentProcessReport,
            Expression<Func<Consumer, bool>> consumerPredicate,
            Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate, Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate)
        {
            List<PaymentAreaReportViewModel> results = new();

            foreach (var item in paymentProcessReport.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                var consumerQuery = (
                from c in _context.Consumers.Where(consumerPredicate)
                join sub in _context.Adminhierarchies on c.Adminhierarchyid equals sub.Adminhierarchyid
                where c.IsActive && !c.IsDeleted && _adminIds.Contains(c.Adminhierarchyid)
                group new { sub } by new
                {
                    SubDivId = c.Adminhierarchyid,
                } into g
                select new
                {
                    g.Key.SubDivId,
                    TotalConsumers = g.Count()
                });
                var billQurery = _context.BillingHeaders
                        .Where(b => b.BillStatus == BillStatus.Validated.ToString())
                        .GroupBy(t => t.SubDivisionId)
                        .Select(t => new
                        {
                            SubDivId = (int?)t.Key,
                            TotalConsumersBilled = (int?)t.Select(x => x.ConsumerId).Distinct().Count(),
                            TotalAmountBilled = t.Sum(x => x.TotalBillAmount)
                        });


                var paidQuery = (
                    from pc in _context.Paymentcollections
                    join pcd in _context.PaymentcollectionDetails
                        .Where(p => p.Paymentcollectionstatus == PaymentCollectionStatus.Completed.ToString() || p.Paymentcollectionstatus == PaymentCollectionStatus.PartPayment.ToString())
                        .Where(modeOfPaymentPredicate)
                        .Where(fromandToDatePredicate)
                        on pc.Paymentcollectionid equals pcd.Paymentcollectionid
                    where pcd.Paymentcollectionstatus != PaymentCollectionStatus.Cancelled.ToString()
                        && pcd.Paymentcollectionstatus != PaymentCollectionStatus.PaymentDtlNotFound.ToString()
                        && pcd.IsAutoPosting == false
                    group new { pc, pcd } by pc.Subdivisionid into g
                    select new
                    {
                        SubDivId = (int?)g.Key,
                        TotalAmountPaid = (decimal?)g.Sum(x => x.pcd.Paidamount),
                        TotalNumberConsumersPaid = (int?)g.Select(x => x.pc.Paymentcollectionid).Distinct().Count()
                    }
                    );

                var finalQuery = (
                     from con in consumerQuery
                     join paid in paidQuery on con.SubDivId equals paid.SubDivId
                     join bill in billQurery on con.SubDivId equals bill.SubDivId
                     join chi in _context.Adminhierarchies on item equals chi.Adminhierarchyid
                     join par in _context.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                     from par in parent.DefaultIfEmpty()
                     select new PaymentAreaReportViewModel
                     {
                         ParentAdminHierarchy = par.Adminhierarchysyscode,
                         AdminHierarchy = chi.Adminhierarchysyscode,
                         TotalConsumers = con.TotalConsumers,
                         TotalConsumersBilled = bill.TotalConsumersBilled,
                         TotalAmountBilled = bill.TotalAmountBilled,
                         TotalConsumersPaid = paid.TotalNumberConsumersPaid,
                         TotalAmountReceived = paid.TotalAmountPaid
                     });

                var query = await finalQuery.ToListAsync();
                results.AddRange(finalQuery);
            }

            int total = results.Count();
            results = _genericMethodUtility.UsePagingSortingInData(results, paymentProcessReport.PageNo, paymentProcessReport.PageSize, paymentProcessReport.OrderByColumn, paymentProcessReport.OrderBy);
            return (results, total);
        }


        public async Task<(PaymentModeReportViewModel Report, int Total)> GetPaymentModeReportByParams(PaymentProcessReport paymentProcessReport,
                            Expression<Func<Paymentcollection, bool>> paymentCollectionPredicate,
                            Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate, Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate,
                            Expression<Func<Paymentcollection, bool>> paymentCollectionFinancialYearPredicate, Expression<Func<Consumer, bool>> consumerPredicate)
        {

            int iPageNo = 0;
            int iPagesize = 0;

            if (paymentProcessReport != null)
            {
                iPageNo = paymentProcessReport.PageNo;
                iPagesize = paymentProcessReport.PageSize;

                var query = from pc in _context.Paymentcollections.Where(paymentCollectionPredicate).Where(paymentCollectionFinancialYearPredicate)
                            join pcd in _context.PaymentcollectionDetails.Where(modeOfPaymentPredicate).Where(fromandToDatePredicate)
                               on pc.Paymentcollectionid equals pcd.Paymentcollectionid
                            join c in _context.Consumers.Where(consumerPredicate) on pc.Consumerid equals c.Consumerid
                            join d in _context.Adminhierarchies on pc.Divisionid equals d.Adminhierarchyid
                            join s in _context.Adminhierarchies on pc.Subdivisionid equals s.Adminhierarchyid
                            where pcd.IsAutoPosting == false
                            group pcd by new { Division = d.Adminhierarchysyscode, Subdivision = s.Adminhierarchysyscode, pcd.Paymentmode } into g
                            select new
                            {
                                Division = g.Key.Division,
                                Subdivision = g.Key.Subdivision,
                                ModeOfPayment = g.Key.Paymentmode,
                                NoOfReceipt = g.Count(),
                                AmountReceived = g.Sum(x => x.Paidamount)
                            };

                var queryResult = await query.ToListAsync();

                var paymentModes = queryResult
                                    .Select(x => x.ModeOfPayment.ToUpper())
                                    .Distinct()
                                    .ToList();


                var pivot = queryResult
               .GroupBy(x => new { x.Division, x.Subdivision })
               .Select(g =>
               {
                   var subdivisionRecord = new SubdivisionWiseReport
                   {
                       Division = g.Key.Division,
                       Subdivision = g.Key.Subdivision
                   };

                   int totalReceipts = 0;
                   decimal totalAmount = 0;

                   foreach (var modes in paymentModes)
                   {
                       var modeData = g.FirstOrDefault(x => x.ModeOfPayment == modes);
                       subdivisionRecord.PaymentModes[modes] = new PaymentModeSummary
                       {
                           Mode = modeData?.ModeOfPayment ?? modes,
                           NoOfReceipt = modeData?.NoOfReceipt ?? 0,
                           AmountReceived = modeData?.AmountReceived ?? 0
                       };

                       totalReceipts += modeData?.NoOfReceipt ?? 0;
                       totalAmount += modeData?.AmountReceived ?? 0;
                   }

                   subdivisionRecord.TotalNoOfReceipt = totalReceipts;
                   subdivisionRecord.TotalAmountReceived = totalAmount;
                   return subdivisionRecord;
               }).ToList();

                if (!string.IsNullOrEmpty(paymentProcessReport.SearchColumn))
                {
                    pivot = _genericMethodUtility.FilterListData(pivot, paymentProcessReport.SearchColumn, paymentProcessReport.SearchText.ToLower(), paymentProcessReport.SearchDataType);
                }
                int total = pivot.Count;
                pivot = _genericMethodUtility.UsePagingSortingInData(pivot, iPageNo, iPagesize, paymentProcessReport.OrderByColumn, paymentProcessReport.OrderBy);


                var modeWiseTotals = paymentModes.ToDictionary(
                    mode => mode,
                    mode =>
                    {
                        var receipts = pivot.Sum(x => x.PaymentModes.ContainsKey(mode) ? x.PaymentModes[mode].NoOfReceipt : 0);
                        var amount = pivot.Sum(x => x.PaymentModes.ContainsKey(mode) ? x.PaymentModes[mode].AmountReceived : 0);
                        return new ModeWiseTotal { TotalReceipts = receipts, TotalAmount = amount };
                    });

                var SubdivisionTotals = new OverallTotal()
                {
                    TotalNoOfReceipt = pivot.Sum(x => x.TotalNoOfReceipt),
                    TotalAmountReceived = pivot.Sum(x => x.TotalAmountReceived)
                };

                var report = (new PaymentModeReportViewModel
                {
                    SubdivisionWise = pivot,
                    ModeWiseTotals = modeWiseTotals,
                    OverallTotals = SubdivisionTotals
                });

                //int total = pivot.Count;
                return (report, total);
            }

            return (new PaymentModeReportViewModel
            {
                SubdivisionWise = new List<SubdivisionWiseReport>(),
                ModeWiseTotals = new Dictionary<string, ModeWiseTotal>(),
                OverallTotals = new OverallTotal()
            }, 0);

        }

        public async Task<(List<PaymentCancellationSummaryViewModel> list, int total)> PaymentCancellationSummaryReport(PaymentCancellationReport paymentCancellationReport,
            Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate, Expression<Func<Tariffcategory, bool>> tariffPredicate)
        {
            List<PaymentCancellationSummaryViewModel> results = new();

            foreach (var item in paymentCancellationReport.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                var query = await (
                from pcd in _context.PaymentcollectionDetails.Where(fromandToDatePredicate)
                join c in _context.Consumers on pcd.Consumerid equals c.Consumerid
                join chi in _context.Adminhierarchies on item equals chi.Adminhierarchyid
                join par in _context.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                from par in parent.DefaultIfEmpty()
                join ctcs in _context.Consumertariffcategorysupplytypes on c.Consumerid equals ctcs.Consumerid
                join tc in _context.Tariffcategories.Where(tariffPredicate) on ctcs.Tariffcategoryid equals tc.TariffCategoryId
                join bh in _context.BillingHeaders on pcd.Billrefid equals bh.BillNo
                where pcd.Paymentcollectionstatus == PaymentCollectionStatus.Cancelled.ToString()
                && pcd.IsAutoPosting == false && _adminIds.Contains(c.Adminhierarchyid)
                group pcd by new
                {
                    tc.TariffCategorySysCode,
                    tc.TariffCategoryId,
                    ParentAdminHierarchyId = par.Adminhierarchyid,
                    AdminHierarchyId = chi.Adminhierarchyid,
                    ParentAdminHierarchy = par.Adminhierarchysyscode,
                    AdminHierarchy = chi.Adminhierarchysyscode,
                    Month = pcd.UpdatedOn.HasValue ? pcd.UpdatedOn.Value.Month : (int?)null,
                    Year = pcd.UpdatedOn.HasValue ? pcd.UpdatedOn.Value.Year : (int?)null
                } into g
                select new PaymentCancellationSummaryViewModel
                {
                    Month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(g.Key.Month.Value),
                    Year = g.Key.Year,
                    ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                    AdminHierarchy = g.Key.AdminHierarchy,
                    Tariff = g.Key.TariffCategorySysCode,
                    BillCancelledCount = g.Count(),
                    ParentAdminHierarchyId = g.Key.ParentAdminHierarchyId,
                    AdminHierarchyId = g.Key.AdminHierarchyId,
                    Tariffcategoryid = g.Key.TariffCategoryId,
                    FinYearId = paymentCancellationReport.FinYearId,
                    FinYearDetailId = paymentCancellationReport.FinYearDetailId,
                    FromDate = paymentCancellationReport.FromDate,
                    ToDate = paymentCancellationReport.ToDate
                }).ToListAsync();
                results.AddRange(query);
            }
            int total = results.Count;
            results = _genericMethodUtility.UsePagingSortingInData(results, paymentCancellationReport.PageNo, paymentCancellationReport.PageSize, paymentCancellationReport.OrderByColumn, paymentCancellationReport.OrderBy);
            return (results, total);
        }

        public async Task<(PaymentCancellationReportViewModel data, int total)> PaymentCancellationDetailReport(PaymentCancellationReport paymentCancellationReport,
            Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate, Expression<Func<Tariffcategory, bool>> tariffPredicate)
        {
            List<PaymentCancellationDetailViewModel> results = new();
            foreach (var item in paymentCancellationReport.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                var query = await (
                from pcd in _context.PaymentcollectionDetails.Where(fromandToDatePredicate)
                join c in _context.Consumers on pcd.Consumerid equals c.Consumerid
                join chi in _context.Adminhierarchies on item equals chi.Adminhierarchyid
                join par in _context.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                from par in parent.DefaultIfEmpty()
                join ctcs in _context.Consumertariffcategorysupplytypes on c.Consumerid equals ctcs.Consumerid
                join tc in _context.Tariffcategories.Where(tariffPredicate) on ctcs.Tariffcategoryid equals tc.TariffCategoryId
                join bh in _context.BillingHeaders on pcd.Billrefid equals bh.BillNo
                join fy in _context.FinancialYears on bh.FinyearId equals fy.Id
                join fyd in _context.FinancialYearDetails on bh.FinyearDetailId equals fyd.Id
                join pfy in _context.FinancialYears on pcd.Finyearid equals pfy.Id
                join pfyd in _context.FinancialYearDetails on pcd.Finyeardetailid equals pfyd.Id
                where pcd.Paymentcollectionstatus == PaymentCollectionStatus.Cancelled.ToString() && pcd.IsAutoPosting == false
                && _adminIds.Contains(c.Adminhierarchyid)
                select new PaymentCancellationDetailViewModel
                {
                    ConsumerNo = c.ConsumerNo,
                    FullName = c.Fullname,
                    PaymentReceiptNo = pcd.PaymentReceiptNo,
                    PaymentCollectionDate = pcd.Paymentcollectiondate,
                    BillYear = fy.Finyearname,
                    BillMonth = fyd.Monthname,
                    BillAmount = bh.TotalPayableAmount,
                    PaymentMode = pcd.Paymentmode,
                    PaidAmount = pcd.Paidamount,
                    PaymentCancellationDate = pcd.UpdatedOn,
                    CancelReason = pcd.CancelReason,
                    PaymentMonth = pfyd.Monthname,
                    PaymentYear = pfy.Finyearname,
                    FromDate = paymentCancellationReport.FromDate,
                    ToDate = paymentCancellationReport.ToDate,
                    Tariff = tc.TariffCategorySysCode,
                    ParentAdminHierarchy = par.Adminhierarchysyscode,
                    AdminHierarchy = chi.Adminhierarchysyscode
                }).ToListAsync();
                results.AddRange(query);
            }

            int total = results.Count;
            results = _genericMethodUtility.UsePagingSortingInData(results, paymentCancellationReport.PageNo, paymentCancellationReport.PageSize, paymentCancellationReport.OrderByColumn, paymentCancellationReport.OrderBy);

            var header = results.DistinctBy(x => new { x.PaymentMonth, x.PaymentYear, x.FromDate, x.ToDate, x.Tariff, x.ParentAdminHierarchy, x.AdminHierarchy }).FirstOrDefault();
            var data = new PaymentCancellationReportViewModel()
            {
                PaymentMonth = header != null ? header.PaymentMonth : "",
                PaymentYear = header != null ? header.PaymentYear : "",
                FromDate = header != null ? header.FromDate : null,
                ToDate = header != null ? header.ToDate : null,
                Tariff = header != null ? header.Tariff : "",
                BillYear = header != null ? header.BillYear : "",
                BillMonth = header != null ? header.BillMonth : "",
                Details = results
            };

            return (data, total);
        }

        public async Task<(List<CollectionBillingHeadWiseSummaryReportViewModel> list, int total)> CollectionBillingHeadWiseSummaryReport(PaymentReport paymentReport,
            Expression<Func<BillingHeader, bool>> financialYearPredicate,
            Expression<Func<BillingHeader, bool>> tariffPredicate)
        {
            List<CollectionBillingHeadWiseSummaryReportViewModel> results = new();
            foreach (var item in paymentReport.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                var pcQuery =
                from bh in _context.BillingHeaders.Where(tariffPredicate).Where(financialYearPredicate)
                join pc in _context.Paymentcollections on bh.BillNo equals pc.Billrefid
                join fy in _context.FinancialYears on pc.Finyearid equals fy.Id
                join fyd in _context.FinancialYearDetails on bh.FinyearDetailId equals fyd.Id
                join chi in _context.Adminhierarchies on item equals chi.Adminhierarchyid
                join par in _context.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                from par in parent.DefaultIfEmpty()
                join tcat in _context.Tariffcategories on bh.TariffCategoryId equals tcat.TariffCategoryId
                where pc.Paymentcollectionstatus != BillStatus.Cancelled.ToString() && _adminIds.Contains(bh.AdminHierarchyId)
                select new
                {
                    PaymentMonth = fyd.Monthname,
                    PaymentYear = fy.Finyearname,
                    ParentAdminHierarchyId = par.Adminhierarchyid,
                    AdminHierarchyId = chi.Adminhierarchyid,
                    Tariff = tcat.TariffCategorySysCode,
                    pc.Paymentcollectionid,
                    PC_Paid = pc.Paidamount,

                    ParentAdminHierarchy = par.Adminhierarchysyscode,
                    AdminHierarchy = chi.Adminhierarchysyscode,
                    TariffCategoryId = tcat.TariffCategoryId,
                    FinYearId = fy.Id,
                    FinYearDetailId = fyd.Id
                };

                var mppQuery =
                    from mpp in _context.Monthlypaymentprocesses
                    join mppd in _context.Monthlypaymentprocessdetails on mpp.Monthlypaymentprocessid equals mppd.Monthlypaymentprocessid
                    join tcom in _context.Tariffcomponents on mppd.Tariffcomponentid equals tcom.TariffComponentId
                    join lk in _context.Lookups on tcom.CategoryTypeId equals lk.Id
                    group new { mpp, mppd, lk } by new { mpp.Paymentcollectionid, mpp.Paidamount } into g
                    select new
                    {
                        g.Key.Paymentcollectionid,
                        MPP_Paid = g.Key.Paidamount,
                        ECAmount = g.Sum(x => x.lk.Syscode == "REV" ? x.mppd.Componentpaidamount : 0),
                        TaxAmount = g.Sum(x => x.lk.Syscode == "TAX" ? x.mppd.Componentpaidamount : 0),
                        RebateAmount = g.Sum(x => x.lk.Syscode == "RBT" ? x.mppd.Componentpaidamount : 0)
                    };

                var finalQuery =
                    await (from payCol in pcQuery
                           join monPay in mppQuery on payCol.Paymentcollectionid equals monPay.Paymentcollectionid
                           group new { payCol, monPay } by new
                           {
                               payCol.FinYearDetailId,
                               payCol.FinYearId,
                               payCol.TariffCategoryId,
                               payCol.AdminHierarchyId,
                               payCol.ParentAdminHierarchyId,

                               payCol.PaymentMonth,
                               payCol.PaymentYear,
                               payCol.ParentAdminHierarchy,
                               payCol.AdminHierarchy,
                               payCol.Tariff
                           } into g
                           select new CollectionBillingHeadWiseSummaryReportViewModel
                           {
                               PaymentMonth = g.Key.PaymentMonth,
                               PaymentYear = g.Key.PaymentYear,
                               ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                               AdminHierarchy = g.Key.AdminHierarchy,
                               Tariff = g.Key.Tariff,

                               ECAmount = g.Sum(x => x.monPay.ECAmount),
                               TaxAmount = g.Sum(x => x.monPay.TaxAmount),
                               RebateAmount = g.Sum(x => x.monPay.RebateAmount),
                               AdvanceAmount = g.Sum(x => x.payCol.PC_Paid - x.monPay.MPP_Paid),
                               TotalAmount = g.Sum(x => x.payCol.PC_Paid),

                               TariffCategoryId = g.Key.TariffCategoryId,
                               ParentAdminHierarchyId = g.Key.ParentAdminHierarchyId,
                               AdminHierarchyId = g.Key.AdminHierarchyId,
                               FinYearId = g.Key.FinYearId,
                               FinYearDetailId = g.Key.FinYearDetailId,
                               FromDate = paymentReport.FromDate,
                               ToDate = paymentReport.ToDate
                           }).ToListAsync();

                results.AddRange(finalQuery);
            }
            int total = results.Count;
            results = _genericMethodUtility.UsePagingSortingInData(results, paymentReport.PageNo, paymentReport.PageSize, paymentReport.OrderByColumn, paymentReport.OrderBy);
            return (results, total);
        }

        public async Task<(CollectionBillingHeadWiseReportViewModel data, int total)> CollectionBillingHeadWiseDetailReport(PaymentReport paymentReport,
             Expression<Func<BillingHeader, bool>> financialYearPredicate,
             Expression<Func<BillingHeader, bool>> tariffPredicate)
        {
            List<CollectionBillingHeadWiseDetailReportViewModel> results = new();

            foreach (var item in paymentReport.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                var query =
                from bh in _context.BillingHeaders.Where(tariffPredicate).Where(financialYearPredicate)
                join bfy in _context.FinancialYears on bh.FinyearId equals bfy.Id
                join bfyd in _context.FinancialYearDetails on bh.FinyearDetailId equals bfyd.Id
                join pc in _context.Paymentcollections on bh.BillNo equals pc.Billrefid
                join fy in _context.FinancialYears on pc.Finyearid equals fy.Id
                join fyd in _context.FinancialYearDetails on pc.Finyeardetailid equals fyd.Id
                join chi in _context.Adminhierarchies on item equals chi.Adminhierarchyid
                join par in _context.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                from par in parent.DefaultIfEmpty()
                join tcat in _context.Tariffcategories on bh.TariffCategoryId equals tcat.TariffCategoryId
                join c in _context.Consumers on pc.Consumerid equals c.Consumerid
                where pc.Paymentcollectionstatus != BillStatus.Cancelled.ToString() && _adminIds.Contains(bh.AdminHierarchyId)
                select new
                {
                    PaymentMonth = fyd.Monthname,
                    PaymentYear = fy.Finyearname,
                    ParentAdminHierarchy = par.Adminhierarchysyscode,
                    AdminHierarchy = chi.Adminhierarchysyscode,
                    Tariff = tcat.TariffCategorySysCode,
                    pc.Paymentcollectionid,
                    PC_Paid = pc.Paidamount,
                    c.Fullname,
                    c.ConsumerNo,
                    BillMonth = bfyd.Monthname,
                    BillYear = bfy.Finyearname,
                    bh.BillNo
                };

                var mppQuery =
                    from mpp in _context.Monthlypaymentprocesses
                    join mppd in _context.Monthlypaymentprocessdetails on mpp.Monthlypaymentprocessid equals mppd.Monthlypaymentprocessid
                    join tcom in _context.Tariffcomponents on mppd.Tariffcomponentid equals tcom.TariffComponentId
                    join lk in _context.Lookups on tcom.CategoryTypeId equals lk.Id
                    group new { mpp, mppd, lk } by new { mpp.Paymentcollectionid, mpp.Paidamount } into g
                    select new
                    {
                        g.Key.Paymentcollectionid,
                        MPP_Paid = g.Key.Paidamount,
                        ECAmount = g.Sum(x => x.lk.Syscode == "REV" ? x.mppd.Componentpaidamount : 0),
                        TaxAmount = g.Sum(x => x.lk.Syscode == "TAX" ? x.mppd.Componentpaidamount : 0),
                        RebateAmount = g.Sum(x => x.lk.Syscode == "RBT" ? x.mppd.Componentpaidamount : 0)
                    };

                var latestPaymentDetails =
                    from pcd in _context.PaymentcollectionDetails
                    where pcd.IsAutoPosting == false
                    group pcd by pcd.Paymentcollectionid into g
                    select new
                    {
                        PaymentCollectionId = g.Key,
                        PaymentReceiptCount = g.Count(),
                        LatestDate = g.Max(x => (DateTime?)x.Paymentcollectiondate)
                    };

                var latQuery =
                    from pcd in _context.PaymentcollectionDetails
                    where pcd.IsAutoPosting == false
                    join latest in latestPaymentDetails on pcd.Paymentcollectiondate equals latest.LatestDate
                    where pcd.Paymentcollectionid == latest.PaymentCollectionId
                    select new
                    {
                        pcd.Paymentcollectionid,
                        pcd.Paymentmode,
                        pcd.Paymentcollectiondate,
                        pcd.PaymentReceiptNo,
                        latest.PaymentReceiptCount
                    };

                var finalQuery = await (
                    from payCo in query
                    join monPay in mppQuery on payCo.Paymentcollectionid equals monPay.Paymentcollectionid
                    join latPay in latQuery on payCo.Paymentcollectionid equals latPay.Paymentcollectionid
                    select new CollectionBillingHeadWiseDetailReportViewModel
                    {
                        PaymentMonth = payCo.PaymentMonth,
                        PaymentYear = payCo.PaymentYear,
                        ParentAdminHierarchy = payCo.ParentAdminHierarchy,
                        AdminHierarchy = payCo.AdminHierarchy,
                        Tariff = payCo.Tariff,
                        Fullname = payCo.Fullname,
                        ConsumerNo = payCo.ConsumerNo,

                        PaymentReceiptNo = latPay.PaymentReceiptNo,
                        Paymentcollectiondate = latPay.Paymentcollectiondate,
                        Paymentmode = latPay.Paymentmode,
                        PaymentReceiptCount = latPay.PaymentReceiptCount,

                        ECAmount = monPay.ECAmount,
                        TaxAmount = monPay.TaxAmount,
                        RebateAmount = monPay.RebateAmount,
                        AdvanceAmount = payCo.PC_Paid - monPay.MPP_Paid,
                        TotalAmount = payCo.PC_Paid,

                        BillMonth = payCo.BillMonth,
                        BillYear = payCo.BillYear,
                        BillNo = payCo.BillNo
                    }).ToListAsync();
                results.AddRange(finalQuery);
            }
            int total = results.Count;
            results = _genericMethodUtility.UsePagingSortingInData(results, paymentReport.PageNo, paymentReport.PageSize, paymentReport.OrderByColumn, paymentReport.OrderBy);

            var header = results.DistinctBy(x => new { x.PaymentMonth, x.PaymentYear, x.ParentAdminHierarchy, x.AdminHierarchy, x.Tariff }).FirstOrDefault();
            var data = new CollectionBillingHeadWiseReportViewModel()
            {
                PaymentMonth = header != null ? header.PaymentMonth : "",
                PaymentYear = header != null ? header.PaymentYear : "",
                Tariff = header != null ? header.Tariff : "",
                Details = results
            };

            return (data, total);
        }
        public async Task<(List<UnbilledSummaryReport> list, int total)> UnbilledSummaryReport(SummaryReportDateParam unBilledReport, Expression<Func<Meterreading, bool>> readingFinancialYearPredicate, Expression<Func<BillingHeader, bool>> financialYearPredicate, Expression<Func<Tariffcategory, bool>> tariffPredicate)
        {
            List<UnbilledSummaryReport> unBilledResults = [];
            int total = 0;

            var monthYear = await (from f in _context.FinancialYears
                                   join fd in _context.FinancialYearDetails on f.Id equals fd.Finyearid
                                   where f.Id == unBilledReport.FinYearId && fd.Id == unBilledReport.FinYearDetailId
                                   select new
                                   {
                                       f.Finyearname,
                                       fd.Monthname
                                   }).FirstOrDefaultAsync();

            foreach (var item in unBilledReport.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });


                var query = await (from mt in _context.Meterreadings.Where(readingFinancialYearPredicate)//.Where(x => x.IsActive && !x.IsDeleted)
                                   join c in _context.Consumers on mt.Meterid equals c.Meterid
                                   join cts in _context.Consumertariffcategorysupplytypes on c.Consumerid equals cts.Consumerid
                                   join tc in _context.Tariffcategories.Where(tariffPredicate) on cts.Tariffcategoryid equals tc.TariffCategoryId

                                   //join sub in _context.Adminhierarchies on c.Adminhierarchyid equals sub.Adminhierarchyid
                                   //join div in _context.Adminhierarchies on sub.Adminhierarchyparentid equals div.Adminhierarchyid

                                   join fy in _context.FinancialYears on unBilledReport.FinYearId equals fy.Id
                                   join fyd in _context.FinancialYearDetails on unBilledReport.FinYearDetailId equals fyd.Id
                                   join chi in _context.Adminhierarchies on item equals chi.Adminhierarchyid
                                   join par in _context.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                   from par in parent.DefaultIfEmpty()
                                   join b in _context.BillingHeaders.Where(financialYearPredicate)
                                       .Where(x => x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())
                                       on c.Consumerid equals b.ConsumerId into bhLeft
                                   from bh in bhLeft.DefaultIfEmpty()
                                   where mt.Validationstatus == (Int32)MeterValidationTypeEnum.Valid && mt.IsDeleted == false && mt.IsActive == true
                                   && c.IsActive == true && c.IsDeleted == false
                                   && tc.IsActive == true && tc.IsDeleted == false && bh == null

                                   group new { bh, mt } by new
                                   {
                                       ParentAdminHierarchyId = par.Adminhierarchyid,
                                       AdminHierarchyId = chi.Adminhierarchyid,
                                       ParentAdminHierarchy = par.Adminhierarchysyscode,
                                       AdminHierarchy = chi.Adminhierarchysyscode,
                                       tc.TariffCategoryShortDesc,
                                       tc.TariffCategoryId,
                                       fy.Finyearname,
                                       fyd.Monthname,
                                       FinyearId = fy.Id,
                                       FinyearDetailid = fyd.Id
                                   } into g
                                   select new UnbilledSummaryReport
                                   {
                                       FinYearId = g.Key.FinyearId,
                                       FinYearDetailId = g.Key.FinyearDetailid,
                                       BillMonth = g.Key.Monthname,
                                       BillYear = g.Key.Finyearname,
                                       ParentAdminHierarchyId = g.Key.ParentAdminHierarchyId,
                                       AdminHierarchyId = g.Key.AdminHierarchyId,
                                       ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                                       AdminHierarchy = g.Key.AdminHierarchy,
                                       Tariff = g.Key.TariffCategoryShortDesc,
                                       Tariffcategoryid = g.Key.TariffCategoryId,
                                       UnbilledCount = g.Count()
                                   }).ToListAsync();
                unBilledResults.AddRange(query);

            }

            total = unBilledResults.Count;
            unBilledResults = _genericMethodUtility.UsePagingSortingInData(unBilledResults, unBilledReport.PageNo, unBilledReport.PageSize, unBilledReport.OrderByColumn, unBilledReport.OrderBy);
            return (unBilledResults, total);

            //if (monthYear != null)
            //{
            //var query = from c in _context.Consumers.Where(adminHierarchyPredicate).Where(x => x.IsActive && !x.IsDeleted)
            //            join sub in _context.Adminhierarchies on c.Adminhierarchyid equals sub.Adminhierarchyid
            //            join div in _context.Adminhierarchies on sub.Adminhierarchyparentid equals div.Adminhierarchyid
            //            join ctcs in _context.Consumertariffcategorysupplytypes on c.Consumerid equals ctcs.Consumerid
            //            join tc in _context.Tariffcategories.Where(tariffPredicate) on ctcs.Tariffcategoryid equals tc.TariffCategoryId
            //            join b in _context.BillingHeaders
            //                .Where(financialYearPredicate)
            //                .Where(x => x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())
            //                on c.Consumerid equals b.ConsumerId into bhLeft
            //            from bh in bhLeft.DefaultIfEmpty()
            //            where bh == null




            // }


        }

        public async Task<(List<UnbilledDetailReport> data, int total)> UnbilledDetailReport(UnBilledDetailedReportSearchParams detailedSearchParams)
        {

            var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { detailedSearchParams.AdminHierarchyId });

            var monthYear = await (from f in _context.FinancialYears
                                   join fd in _context.FinancialYearDetails on f.Id equals fd.Finyearid
                                   where f.Id == detailedSearchParams.FinYearId && fd.Id == detailedSearchParams.FinYearDetailId
                                   select new
                                   {
                                       f.Finyearname,
                                       fd.Monthname
                                   }).FirstOrDefaultAsync();

            //var lastBilledQuery = (from bh in _context.BillingHeaders.Where(x => x.FinyearDetailId == detailedSearchParams.FinYearDetailId && x.FinyearId == detailedSearchParams.FinYearId)
            //                  .OrderByDescending(b => b.BillDate)
            //                  .Skip(1)
            //                       select new
            //                       {
            //                           bh.ConsumerId,
            //                           bh.BillDate
            //                       });

            if (monthYear != null)
            {
                var query = from mt in _context.Meterreadings
                            join m in _context.Meters on mt.Meterid equals m.Meterid
                            join c in _context.Consumers on m.Meterid equals c.Meterid
                            join off in _context.Adminhierarchies on c.Adminhierarchyid equals off.Adminhierarchyid
                            join cts in _context.Consumertariffcategorysupplytypes on c.Consumerid equals cts.Consumerid
                            join tc in _context.Tariffcategories on cts.Tariffcategoryid equals tc.TariffCategoryId

                            // LEFT JOIN Billing
                            join b in _context.BillingHeaders
                                .Where(x => x.FinyearDetailId == detailedSearchParams.FinYearDetailId && x.FinyearId == detailedSearchParams.FinYearId
                                 && x.BillStatus == BillStatus.Validated.ToString() ||
                                    x.BillStatus == BillStatus.Processed.ToString())
                                on c.Consumerid equals b.ConsumerId into bhLeft
                            from bh in bhLeft.DefaultIfEmpty()

                                //// LEFT JOIN Last Bill
                                //join lb in lastBilledQuery
                                //    on c.Consumerid equals lb.ConsumerId into lbLeft
                                //from lb in lbLeft.DefaultIfEmpty()


                            where mt.Finyeardetailid == detailedSearchParams.FinYearDetailId && mt.Finyearid == detailedSearchParams.FinYearId
                            && c.IsActive == true && c.IsDeleted == false && _adminIds.Contains(off.Adminhierarchyid)
                            && m.IsActive == true
                            && c.Adminhierarchyid == detailedSearchParams.AdminHierarchyId
                            && tc.TariffCategoryId == detailedSearchParams.TariffCategoryId
                            && bh == null
                            select new UnbilledDetailReport
                            {
                                ConsumerNo = c.ConsumerNo,
                                FullName = c.Fullname,
                                MeterSerialNumber = m.Meterserialno,
                                MeterStatus = ((MeterStatus)m.Status).ToString(),
                                CurrentMeterReading = mt.Metercurrreading,
                                CurrentMeterReadingDate = mt.Metercurrentreadingddate,
                                LastMeterReadingDate = mt.Meterpastreadingdate,
                                LastBillDate = _context.BillingHeaders.Where(b => b.ConsumerId == c.Consumerid
                                               && (b.BillStatus == BillStatus.Validated.ToString() || b.BillStatus == BillStatus.Processed.ToString())).Max(b => (DateTime?)b.BillDate),
                                Remarks = bh != null ? bh.CancelReason : null,
                                BillMonth = monthYear.Monthname,
                                BillYear = monthYear.Finyearname,
                                AdminOffice = off.Adminhierarchysyscode,
                                AdminOfficeId = off.Adminhierarchyid,
                                Tariff = tc.TariffCategorySysCode,
                            };

                int total = await query.CountAsync();
                query = _genericMethodUtility.UsePagingSortingInData(query, detailedSearchParams.PageNo, detailedSearchParams.PageSize, detailedSearchParams.OrderByColumn, detailedSearchParams.OrderBy);
                List<UnbilledDetailReport> unBilled = await query.ToListAsync();

                //var header = unBilled.DistinctBy(x => new { x.BillMonth, x.BillYear, x.AdminOffice, x.Tariff }).FirstOrDefault();
                //UnbilledReport data = new UnbilledReport()
                //{
                //    BillMonth = header != null ? header.BillMonth : "",
                //    BillYear = header != null ? header.BillYear : "",
                //    AdminOffice = header != null ? header.AdminOffice : "",
                //    Tariff = header != null ? header.Tariff : "",
                //    Details = unBilled
                //};
                return (unBilled, total);
            }

            return (new(), default);
        }

        public async Task<(List<BillingSummaryReport> data, int total)> BillingSummaryReport(BillingSummaryReportParams billingSummaryReportParams,
            Expression<Func<BillingHeader, bool>> financialYearPredicate, Expression<Func<BillingHeader, bool>> tariffPredicate, Expression<Func<BillingHeader, bool>> billingGroupPredicate)
        {
            List<BillingSummaryReport> results = [];

            foreach (var item in billingSummaryReportParams.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                var billQuery =
                from bh in _context.BillingHeaders
                    .Where(financialYearPredicate)
                    .Where(tariffPredicate)
                    .Where(billingGroupPredicate)
                join bfy in _context.FinancialYears on bh.FinyearId equals bfy.Id
                join bfyd in _context.FinancialYearDetails on bh.FinyearDetailId equals bfyd.Id
                join chi in _context.Adminhierarchies on item equals chi.Adminhierarchyid
                join par in _context.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                from par in parent.DefaultIfEmpty()
                join tcat in _context.Tariffcategories on bh.TariffCategoryId equals tcat.TariffCategoryId
                join bg in _context.Billinggroups on bh.BillingGroupId equals bg.Billinggroupid
                join pc in _context.Paymentcollections on bh.BillNo equals pc.Billrefid
                where _adminIds.Contains(bh.AdminHierarchyId)
                select new
                {
                    BillMonth = bfyd.Monthname,
                    BillYear = bfy.Finyearname,
                    ParentAdminHierarchy = par.Adminhierarchysyscode,
                    AdminHierarchy = chi.Adminhierarchysyscode,
                    BillingGroup = bg.Billinggroupsyscode,
                    Tariff = tcat.TariffCategorySysCode,
                    pc.Paymentcollectionid,
                    bh.BillBasis,
                    bh.TotalConsumtionUnit,
                    bh.TotalBillAmount
                };

                var mppQuery =
                    from mpp in _context.Monthlypaymentprocesses
                    join mppd in _context.Monthlypaymentprocessdetails on mpp.Monthlypaymentprocessid equals mppd.Monthlypaymentprocessid
                    join tcom in _context.Tariffcomponents on mppd.Tariffcomponentid equals tcom.TariffComponentId
                    join lk in _context.Lookups on tcom.CategoryTypeId equals lk.Id
                    group new { mpp, mppd, lk, tcom } by new { mpp.Paymentcollectionid, mpp.Paidamount } into g
                    select new
                    {
                        g.Key.Paymentcollectionid,
                        MPP_Paid = g.Key.Paidamount,
                        ECAmount = g.Sum(x => x.lk.Syscode == "REV" ? x.mppd.Componentpaidamount : 0),
                        RebateAmount = g.Sum(x => x.lk.Syscode == "RBT" ? x.mppd.Componentpaidamount : 0),
                        MTax = g.Sum(x => x.tcom.TariffComponentSysCode == "MTAX" ? x.mppd.Componentpaidamount : 0),
                        VAT = g.Sum(x => x.tcom.TariffComponentSysCode == "VAT" ? x.mppd.Componentpaidamount : 0)
                    };

                var finalQuery = await (
                    from billHead in billQuery
                    join monPay in mppQuery on billHead.Paymentcollectionid equals monPay.Paymentcollectionid
                    group new { billHead, monPay } by new
                    {
                        billHead.BillMonth,
                        billHead.BillYear,
                        billHead.Tariff,
                        billHead.AdminHierarchy,
                        billHead.ParentAdminHierarchy,
                        billHead.BillingGroup,
                        billHead.BillBasis
                    } into g
                    select new BillingSummaryReport()
                    {
                        Month = g.Key.BillMonth,
                        Year = g.Key.BillYear,
                        ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                        AdminHierarchy = g.Key.AdminHierarchy,
                        Tariff = g.Key.Tariff,
                        BillingGroup = g.Key.BillingGroup,
                        BillBasis = g.Key.BillBasis,

                        NumberOfBills = g.Count(),
                        UnitBilled = g.Sum(x => x.billHead.TotalConsumtionUnit),
                        ECAmount = g.Sum(x => x.monPay.ECAmount),
                        MTax = g.Sum(x => x.monPay.MTax),
                        VAT = g.Sum(x => x.monPay.VAT),
                        RebateAmount = g.Sum(x => x.monPay.RebateAmount),
                        TotalBillAmount = g.Sum(x => x.billHead.TotalBillAmount)
                    }).ToListAsync();

                results.AddRange(finalQuery);
            }

            int total = results.Count;
            return (results, total);
        }

    }
}