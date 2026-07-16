using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Vml;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Migrations;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Reports;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Reports
{
    public class MeterStatusReportRepository : IMeterStatusReportRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;

        public MeterStatusReportRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService, IAdminHierarchyRepository adminHierarchyRepository)
        {
            _dbContext = dbContext;
            _genericUtility = geneticDataProcessService;
            _adminHierarchyRepository = adminHierarchyRepository;
        }

        #region Meter Status Report
        /// <summary>
        /// Method for Meter Status Summary Report
        /// </summary>
        /// <param name="reportFilters"></param>
        /// <param name="tariffCategory"></param>
        /// <param name="FinancialYearPredicate"></param>
        /// <returns></returns>
        public async Task<(List<MeterStatusDataSummaryViewModel> list, int total)> MeterStatusSummaryReport(CommonReportFilters reportFilters, Expression<Func<Tariffcategory, bool>> tariffCategory,
        Expression<Func<(Meter mt, ConsumerWiseMeter cwh), bool>> FinancialYearPredicate)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;

            var Yearname = string.Empty;
            var Monthname = string.Empty;
            var Year = string.Empty;

            var baseQuery = (from mt in _dbContext.Meters
                             join cwh in _dbContext.ConsumerWiseMeters
                                 on mt.Id equals cwh.MeterId
                             where mt.IsActive == true && cwh.IsActive == true
                             select new { mt, cwh });

            if (reportFilters.FinYearId > 0 && reportFilters.FinYearDetailId > 0)
            {
                Yearname = _dbContext.FinancialYears.Where(c => c.Id == reportFilters.FinYearId)
                               .Select(c => c.Finyearname).FirstOrDefault();

                var MonthDetails = _dbContext.FinancialYearDetails.Where(c => c.Id == reportFilters.FinYearDetailId && c.Finyearid == reportFilters.FinYearId)
                               .Select(c => new { c.Id, c.Monthname, c.Enddate, c.Startdate }).FirstOrDefault();

                Monthname = MonthDetails.Monthname;

                int YearNo = reportFilters.FromDate?.Year ?? 0;


                baseQuery = baseQuery.Where(x => x.mt.Status == (int)MeterStatus.AVAILABLE
                                      || (x.mt.Status == (int)MeterStatus.INSTALLED &&
                                        x.cwh.MeterInstallDate.Year == MonthDetails.Enddate.Year &&
                                          x.cwh.MeterInstallDate.Month <= MonthDetails.Enddate.Month)
                                      || (x.mt.Status == (int)MeterStatus.DEFECTIVE &&
                                          x.cwh.MeterLastUsedDate.HasValue &&
                                          x.cwh.MeterLastUsedDate.Value.Year == MonthDetails.Enddate.Year &&
                                          x.cwh.MeterLastUsedDate.Value.Month <= MonthDetails.Enddate.Month)
                                  );

            }
            else
            {
                Yearname = reportFilters.FromDate.Value.Year.ToString();
                Monthname = reportFilters.FromDate.Value.ToString("MMMM");
                reportFilters.FinYearDetailId = reportFilters.FromDate.Value.Month;

                var fromDate = DateTime.SpecifyKind(reportFilters.FromDate.Value, DateTimeKind.Utc);
                var toDate = DateTime.SpecifyKind(reportFilters.ToDate.Value, DateTimeKind.Utc);

                baseQuery = baseQuery.Where(d =>
                                     d.mt.Status == (int)MeterStatus.AVAILABLE
                                      || (d.mt.Status == (int)MeterStatus.INSTALLED &&
                                        d.cwh.MeterLastUsedDate >= fromDate &&
                                         d.cwh.MeterLastUsedDate <= toDate)
                                      || (d.mt.Status == (int)MeterStatus.DEFECTIVE &&
                                          d.cwh.MeterLastUsedDate >= fromDate &&
                                          d.cwh.MeterLastUsedDate <= toDate)
                                  );

                // baseQuery = baseQuery.Where(fromandToDatePredicate);
            }

            List<MeterStatusDataSummaryViewModel> results = new();
            foreach (var item in reportFilters.AdminHierarchyIds)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                var query = await (from mt in baseQuery
                                   join cm in _dbContext.Consumers on mt.mt.Meterid equals cm.Meterid
                                   join cts in _dbContext.Consumertariffcategorysupplytypes on cm.Consumerid equals cts.Consumerid
                                   join tc in _dbContext.Tariffcategories.Where(tariffCategory) on cts.Tariffcategoryid equals tc.TariffCategoryId
                                   join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                   join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                   from par in parent.DefaultIfEmpty()
                                   where tc.IsActive == true && cm.IsActive == true && cts.IsActive == true && mt.cwh.IsActive == true && mt.mt.IsActive == true
                                        && _adminIds.Contains(cm.Adminhierarchyid)
                                   group mt by new
                                   {
                                       ParentAdminHierarchyId = par.Adminhierarchyid,
                                       AdminHierarchyId = chi.Adminhierarchyid,
                                       ParentAdminHierarchy = par.Adminhierarchysyscode,
                                       AdminHierarchy = chi.Adminhierarchysyscode,
                                       tc.TariffCategoryId,
                                       tc.TariffCategoryShortDesc
                                   } into g
                                   select new MeterStatusDataSummaryViewModel
                                   {
                                       Year = Yearname,
                                       Month = Monthname,
                                       MonthNo = reportFilters.FinYearDetailId,
                                       ParentAdminHierarchyId = g.Key.ParentAdminHierarchyId,
                                       AdminHierarchyId = g.Key.AdminHierarchyId,
                                       ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                                       AdminHierarchy = g.Key.AdminHierarchy,
                                       TariffCategoryId = g.Key.TariffCategoryId,
                                       TariffCategory = g.Key.TariffCategoryShortDesc,
                                       ActiveMeter = g.Count(x => x.mt.Status == (int)MeterStatus.INSTALLED),
                                       DefaultyMeter = g.Count(x => x.mt.Status == (int)MeterStatus.DEFECTIVE),
                                       TotalMeter = g.Count(x => x.mt.Status == (int)MeterStatus.INSTALLED) + g.Count(x => x.mt.Status == (int)MeterStatus.DEFECTIVE)

                                   }).ToListAsync();
                results.AddRange(query);
            }

            int total = results.Count();
            var meterStatusObj = results;

            if (meterStatusObj != null && meterStatusObj.Count() > 0)
            {
                if (!string.IsNullOrEmpty(reportFilters.SearchColumn))
                {
                    meterStatusObj = _genericUtility.FilterListData(meterStatusObj, reportFilters.SearchColumn, reportFilters.SearchText.ToLower(), reportFilters.SearchDataType);
                }

                total = meterStatusObj.Count();
                meterStatusObj = _genericUtility.UsePagingSortingInData(meterStatusObj, reportFilters.PageNo, reportFilters.PageSize, reportFilters.OrderByColumn, reportFilters.OrderBy);

            }
            return (meterStatusObj, total);
        }

        /// <summary>
        /// Method for Meter Status Detailed Report
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        public async Task<(List<MeterStatusDetailViewModel> list, int total)> MeterStatusDetailedReport(MeterStatusDetailFilter paramsObj)
        {
            int totalnoRowCnt = 0;

            var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { paramsObj.AdminHierarchyId });
            var detailedReport = await (from mt in _dbContext.Meters
                                        join cm in _dbContext.Consumers on mt.Meterid equals cm.Meterid
                                        join cwh in _dbContext.ConsumerWiseMeters on cm.Consumerid equals cwh.ConsumerId
                                        join cts in _dbContext.Consumertariffcategorysupplytypes on cm.Consumerid equals cts.Consumerid
                                        join tc in _dbContext.Tariffcategories on cts.Tariffcategoryid equals tc.TariffCategoryId
                                        join chi in _dbContext.Adminhierarchies on cm.Adminhierarchyid equals chi.Adminhierarchyid
                                        join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                        from par in parent.DefaultIfEmpty()
                                        where cm.IsActive == true && cm.IsDeleted == false && mt.IsActive == true
                                        && mt.Status == paramsObj.MeterStatus && cts.Tariffcategoryid == paramsObj.TariffCategoryId
                                        && _adminIds.Contains(cm.Adminhierarchyid)
                                        && (int)cwh.MeterInstallDate.Year == Convert.ToInt32(paramsObj.Year)
                                        && cwh.MeterInstallDate.Month <= paramsObj.FinYearDetailId
                                        orderby cm.Consumerid descending
                                        select new
                                        {
                                            Month = paramsObj.Month,
                                            Year = paramsObj.Year,
                                            ParentAdminHierarchy = par.Adminhierarchysyscode,
                                            AdminHierarchy = chi.Adminhierarchysyscode,
                                            AdminHierarchyId = cm.Adminhierarchyid,
                                            ConsumerId = cm.Consumerid,
                                            ConsumerName = cm.Fullname,
                                            ConsumerNo = cm.ConsumerNo,
                                            MeterId = mt.Meterid,
                                            MeterStatuss = ((MeterStatus)mt.Status).ToString(),
                                            MeterStatudId = mt.Status,
                                            TariffCategory = tc.TariffCategoryShortDesc

                                        }).ToListAsync();

            var groupedQuery = detailedReport.GroupBy(x => x.ConsumerId)
                                .Select(g => new MeterStatusDetailViewModel
                                {
                                    Month = paramsObj.Month,
                                    Year = paramsObj.Year,
                                    ParentAdminHierarchy = g.First().ParentAdminHierarchy,
                                    AdminHierarchy = g.First().AdminHierarchy,
                                    AdminHierarchyId = g.First().AdminHierarchyId,
                                    ConsumerId = g.First().ConsumerId,
                                    ConsumerName = g.First().ConsumerName,
                                    ConsumerNo = g.First().ConsumerNo,
                                    MeterId = g.First().MeterId,
                                    MeterStatus = g.First().MeterStatuss.ToString(),
                                    MeterStatudId = g.First().MeterStatudId,
                                    TariffCategory = g.First().TariffCategory
                                }).ToList();

            int total = 0;
            var MeterDetail = groupedQuery.ToList();

            if (MeterDetail.Any())
            {
                if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                {
                    MeterDetail = _genericUtility.FilterListData(MeterDetail, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                }

                total = MeterDetail.Count();

                MeterDetail = _genericUtility.UsePagingSortingInData(MeterDetail, paramsObj.PageNo, paramsObj.PageSize, paramsObj.OrderByColumn, paramsObj.OrderBy);
            }

            return (MeterDetail, total);
        }

        #endregion

        #region Billing Status Report
        public async Task<(List<BillingStatusReportViewModel> list, int total)> BillingStatusReport(SummaryReportDateParam request, Expression<Func<Tariffcategory, bool>> tariffCategory)
        {
            List<BillingStatusReportViewModel> results = [];

            foreach (var item in request.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });
                var query = await (from bh in _dbContext.BillingHeaders.Where(x => x.FinyearDetailId == request.FinYearDetailId)
                                   join cn in _dbContext.Consumers on bh.ConsumerId equals cn.Consumerid
                                   join cts in _dbContext.Consumertariffcategorysupplytypes on cn.Consumerid equals cts.Consumerid
                                   join tc in _dbContext.Tariffcategories.Where(tariffCategory) on cts.Tariffcategoryid equals tc.TariffCategoryId
                                   join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                   join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                   from par in parent.DefaultIfEmpty()
                                   join fy in _dbContext.FinancialYears on bh.FinyearId equals fy.Id
                                   join fyd in _dbContext.FinancialYearDetails on bh.FinyearDetailId equals fyd.Id
                                   where cn.ConsumerStatus == (int)ConsumerStatusEnum.Active
                                   && cn.IsActive == true && !cn.IsDeleted
                                   && cts.IsActive == true && !cts.IsDeleted
                                   && tc.IsActive == true && tc.IsDeleted == false
                                   && bh.BillBasis != null && bh.IsCancel == false
                                   && _adminIds.Contains(cn.Adminhierarchyid)
                                   group bh by new
                                   {
                                       ParentAdminHierarchy = par.Adminhierarchysyscode,
                                       AdminHierarchy = chi.Adminhierarchysyscode,
                                       tc.TariffCategoryShortDesc,
                                       fy.Finyearname,
                                       fyd.Monthname,
                                   } into g
                                   select new BillingStatusReportViewModel
                                   {
                                       Year = g.Key.Finyearname,
                                       Month = g.Key.Monthname,
                                       ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                                       AdminHierarchy = g.Key.AdminHierarchy,
                                       TariffCategory = g.Key.TariffCategoryShortDesc,
                                       Actual = new BillDetail
                                       {
                                           AmountBilled = g.Where(x => x.BillBasis == BillBasis.ACT.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Sum(x => (decimal?)x.TotalBillAmount) ?? 0,
                                           NumberOfBill = g.Where(x => x.BillBasis == BillBasis.ACT.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Count(),
                                           UnitBilled = g.Where(x => x.BillBasis == BillBasis.ACT.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Sum(x => (decimal?)x.TotalConsumtionUnit) ?? 0
                                       },
                                       Average = new BillDetail
                                       {
                                           AmountBilled = g.Where(x => x.BillBasis == BillBasis.AVG.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Sum(x => (decimal?)x.TotalBillAmount) ?? 0,
                                           NumberOfBill = g.Where(x => x.BillBasis == BillBasis.AVG.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Count(),
                                           UnitBilled = g.Where(x => x.BillBasis == BillBasis.AVG.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Sum(x => (decimal?)x.TotalConsumtionUnit) ?? 0
                                       },
                                       Total = new BillDetail
                                       {
                                           AmountBilled = g.Where(x => !x.IsCancel).Sum(x => (decimal?)x.TotalBillAmount) ?? 0,
                                           NumberOfBill = g.Where(x => !x.IsCancel).Select(x => x.BillNo).Distinct().Count(),
                                           UnitBilled = g.Where(x => !x.IsCancel).Sum(x => (decimal?)x.TotalConsumtionUnit) ?? 0
                                       }
                                   }).ToListAsync();
                results.AddRange(query);
            }
            int total = results.Count;
            results = _genericUtility.UsePagingSortingInData(results, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            return (results, total);
        }

        public async Task<(List<BillingStatusReportViewModel> list, int total)> BillingStatusCustomizedReport(SummaryReportDateParam request, Expression<Func<Tariffcategory, bool>> tariffCategory,
            List<DateRange> dateRange)
        {
            List<BillingStatusReportViewModel> results = [];

            foreach (var item in request.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                foreach (var range in dateRange)
                {
                    var query = await (from bh in _dbContext.BillingHeaders.Where(x => x.BillDate >= range.Start && x.BillDate <= range.End)
                                       join cn in _dbContext.Consumers on bh.ConsumerId equals cn.Consumerid
                                       join cts in _dbContext.Consumertariffcategorysupplytypes on cn.Consumerid equals cts.Consumerid
                                       join tc in _dbContext.Tariffcategories.Where(tariffCategory) on cts.Tariffcategoryid equals tc.TariffCategoryId
                                       join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                       join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                       from par in parent.DefaultIfEmpty()
                                       join fy in _dbContext.FinancialYears on bh.FinyearId equals fy.Id
                                       join fyd in _dbContext.FinancialYearDetails on bh.FinyearDetailId equals fyd.Id
                                       where cn.ConsumerStatus == (int)ConsumerStatusEnum.Active
                                       && cn.IsActive == true && !cn.IsDeleted
                                       && cts.IsActive == true && !cts.IsDeleted
                                       && tc.IsActive == true && tc.IsDeleted == false
                                       && bh.BillBasis != null && bh.IsCancel == false
                                       && _adminIds.Contains(cn.Adminhierarchyid)
                                       group bh by new
                                       {
                                           ParentAdminHierarchy = par.Adminhierarchysyscode,
                                           AdminHierarchy = chi.Adminhierarchysyscode,
                                           tc.TariffCategoryShortDesc,
                                           fy.Finyearname,
                                           fyd.Monthname,
                                       } into g
                                       select new BillingStatusReportViewModel
                                       {
                                           FromDate = range.StartDisplay,
                                           ToDate = range.End,
                                           ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                                           AdminHierarchy = g.Key.AdminHierarchy,
                                           TariffCategory = g.Key.TariffCategoryShortDesc,
                                           Actual = new BillDetail
                                           {
                                               AmountBilled = g.Where(x => x.BillBasis == BillBasis.ACT.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Sum(x => (decimal?)x.TotalBillAmount) ?? 0,
                                               NumberOfBill = g.Where(x => x.BillBasis == BillBasis.ACT.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Count(),
                                               UnitBilled = g.Where(x => x.BillBasis == BillBasis.ACT.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Sum(x => (decimal?)x.TotalConsumtionUnit) ?? 0
                                           },
                                           Average = new BillDetail
                                           {
                                               AmountBilled = g.Where(x => x.BillBasis == BillBasis.AVG.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Sum(x => (decimal?)x.TotalBillAmount) ?? 0,
                                               NumberOfBill = g.Where(x => x.BillBasis == BillBasis.AVG.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Count(),
                                               UnitBilled = g.Where(x => x.BillBasis == BillBasis.AVG.ToString() && !x.IsCancel && (x.BillStatus == BillStatus.Validated.ToString() || x.BillStatus == BillStatus.Processed.ToString())).Sum(x => (decimal?)x.TotalConsumtionUnit) ?? 0
                                           },
                                           Total = new BillDetail
                                           {
                                               AmountBilled = g.Where(x => !x.IsCancel).Sum(x => (decimal?)x.TotalBillAmount) ?? 0,
                                               NumberOfBill = g.Where(x => !x.IsCancel).Select(x => x.BillNo).Distinct().Count(),
                                               UnitBilled = g.Where(x => !x.IsCancel).Sum(x => (decimal?)x.TotalConsumtionUnit) ?? 0
                                           }
                                       }).ToListAsync();
                    results.AddRange(query);
                }
            }
            int total = results.Count;
            results = _genericUtility.UsePagingSortingInData(results, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            return (results, total);
        }

        #endregion

        #region Meter Reading Count Status Report
        /// <summary>
        /// Method for Monthly Meter Reading Summary Report
        /// </summary>
        /// <param name="reportFilters"></param>
        /// <param name="MeterreadingPredicate"></param>
        /// <param name="TariffCategoryPredicate"></param>
        /// <param name="FinancialYearPredicate"></param>
        /// <param name="fromandToDatePredicate"></param>
        /// <param name="MeterTypeAndMakePredicate"></param>
        /// <returns></returns>
        public async Task<(List<MeterReadingDataReportViewModel> list, int total)> MonthlyMeterReadingSummaryReport(MeterReadingSummaryReportFilter request,
            Expression<Func<Meterreading, bool>> MeterreadingPredicate, Expression<Func<Tariffcategory, bool>> TariffPredicate,
            Expression<Func<Meter, bool>> MeterMakePredicate, Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate)
        {
            List<MeterReadingDataReportViewModel> results = [];

            foreach (var item in request.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                var query = await (from mt in _dbContext.Meters.Where(MeterMakePredicate)
                                   join cm in _dbContext.Consumers on mt.Meterid equals cm.Meterid
                                   join csi in _dbContext.ConsumerSupplyInfos.Where(consumerSupplyInfoPredicate) on cm.Consumerid equals csi.ConsumerId
                                   join cts in _dbContext.Consumertariffcategorysupplytypes on cm.Consumerid equals cts.Consumerid
                                   join tc in _dbContext.Tariffcategories.Where(TariffPredicate) on cts.Tariffcategoryid equals tc.TariffCategoryId
                                   join fy in _dbContext.FinancialYears on request.FinYearId equals fy.Id
                                   join fyd in _dbContext.FinancialYearDetails on request.FinYearDetailId equals fyd.Id
                                   join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                   join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                   from par in parent.DefaultIfEmpty()
                                   join mrTemp in _dbContext.Meterreadings
                                    .Where(MeterreadingPredicate).Where(x => x.Finyearid == request.FinYearId && x.Finyeardetailid == request.FinYearDetailId && x.IsActive && !x.IsDeleted)
                                        on mt.Meterid equals mrTemp.Meterid into meterReadingsGroup
                                   from mr in meterReadingsGroup.DefaultIfEmpty()
                                   where mt.IsActive == true && mt.IsDeleted == false
                                       && tc.IsActive == true && tc.IsDeleted == false
                                       && cm.IsActive == true && cm.IsDeleted == false
                                       && mt.Status != (int)MeterStatus.AVAILABLE
                                       && _adminIds.Contains(cm.Adminhierarchyid)
                                   group new { mr, mt } by new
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
                                   select new MeterReadingDataReportViewModel
                                   {
                                       FinYearId = g.Key.FinyearId,
                                       FinYearDetailId = g.Key.FinyearDetailid,
                                       Year = g.Key.Finyearname,
                                       Month = g.Key.Monthname,
                                       ParentAdminHierarchyId = g.Key.ParentAdminHierarchyId,
                                       AdminHierarchyId = g.Key.AdminHierarchyId,
                                       ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                                       AdminHierarchy = g.Key.AdminHierarchy,
                                       TariffCategoryId = g.Key.TariffCategoryId,
                                       TariffCategory = g.Key.TariffCategoryShortDesc,
                                       TotalActiveMeter = g.Select(x => x.mt.Meterid).Distinct().Count(),
                                       TotalMeterReadingReceived = g.Select(x => x.mr.Meterid).Distinct().Count(),
                                       TotalMeterReadingNotReceived = g.Select(x => x.mt.Meterid).Distinct().Count() - g.Select(x => x.mr.Meterid).Distinct().Count(),
                                       TotalPercentageReceived = g.Select(x => x.mr.Meterid).Distinct().Count() * 100 / g.Select(x => x.mt.Meterid).Distinct().Count()
                                   }).ToListAsync();
                results.AddRange(query);
            }
            int total = results.Count;
            results = _genericUtility.UsePagingSortingInData(results, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            return (results, total);
        }

        public async Task<(List<MeterReadingDataReportViewModel> list, int total)> MonthlyMeterReadingSummaryCustomizedReport(MeterReadingSummaryReportFilter request,
            Expression<Func<Meterreading, bool>> MeterreadingPredicate, Expression<Func<Tariffcategory, bool>> TariffPredicate,
            Expression<Func<Meter, bool>> MeterMakePredicate, Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate, List<DateRange> dateRange)
        {
            List<MeterReadingDataReportViewModel> results = [];

            foreach (var item in request.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                foreach (var range in dateRange)
                {
                    var query = await (from mt in _dbContext.Meters.Where(MeterMakePredicate)
                                       join cm in _dbContext.Consumers on mt.Meterid equals cm.Meterid
                                       join csi in _dbContext.ConsumerSupplyInfos.Where(consumerSupplyInfoPredicate) on cm.Consumerid equals csi.ConsumerId
                                       join cts in _dbContext.Consumertariffcategorysupplytypes on cm.Consumerid equals cts.Consumerid
                                       join tc in _dbContext.Tariffcategories.Where(TariffPredicate) on cts.Tariffcategoryid equals tc.TariffCategoryId
                                       join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                       join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                       from par in parent.DefaultIfEmpty()
                                       join mrTemp in _dbContext.Meterreadings
                                        .Where(MeterreadingPredicate).Where(x => x.Metercurrentreadingddate >= range.Start && x.Metercurrentreadingddate <= range.End && x.IsActive && !x.IsDeleted)
                                            on mt.Meterid equals mrTemp.Meterid into meterReadingsGroup
                                       from mr in meterReadingsGroup.DefaultIfEmpty()
                                       where mt.IsActive == true && mt.IsDeleted == false
                                           && tc.IsActive == true && tc.IsDeleted == false
                                           && cm.IsActive == true && cm.IsDeleted == false
                                           && mt.Status != (int)MeterStatus.AVAILABLE
                                           && _adminIds.Contains(cm.Adminhierarchyid)
                                       group new { mr, mt } by new
                                       {
                                           ParentAdminHierarchyId = par.Adminhierarchyid,
                                           AdminHierarchyId = chi.Adminhierarchyid,
                                           ParentAdminHierarchy = par.Adminhierarchysyscode,
                                           AdminHierarchy = chi.Adminhierarchysyscode,
                                           tc.TariffCategoryShortDesc,
                                           tc.TariffCategoryId
                                       } into g
                                       select new MeterReadingDataReportViewModel
                                       {
                                           FromDate = range.StartDisplay,
                                           ToDate = range.End,
                                           ParentAdminHierarchyId = g.Key.ParentAdminHierarchyId,
                                           AdminHierarchyId = g.Key.AdminHierarchyId,
                                           ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                                           AdminHierarchy = g.Key.AdminHierarchy,
                                           TariffCategoryId = g.Key.TariffCategoryId,
                                           TariffCategory = g.Key.TariffCategoryShortDesc,
                                           TotalActiveMeter = g.Select(x => x.mt.Meterid).Distinct().Count(),
                                           TotalMeterReadingReceived = g.Select(x => x.mr.Meterid).Distinct().Count(),
                                           TotalMeterReadingNotReceived = g.Select(x => x.mt.Meterid).Distinct().Count() - g.Select(x => x.mr.Meterid).Distinct().Count(),
                                           TotalPercentageReceived = g.Select(x => x.mr.Meterid).Distinct().Count() * 100 / g.Select(x => x.mt.Meterid).Distinct().Count()
                                       }).ToListAsync();
                    results.AddRange(query);
                }
            }
            int total = results.Count;
            results = _genericUtility.UsePagingSortingInData(results, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            return (results, total);
        }

        public async Task<(List<MeterReadingDetailViewModel> list, int total)> MonthlyMeterReadingDetailedReceivedReport(MeterReadingDetailFilter request, Expression<Func<Meter, bool>> MeterMakePredicate,
            Expression<Func<Meterreading, bool>> fromandToDatePredicate)
        {
            var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { request.AdminHierarchyId });

            var query = from mt in _dbContext.Meters.Where(MeterMakePredicate)
                        join cm in _dbContext.Consumers on mt.Meterid equals cm.Meterid
                        join csi in _dbContext.ConsumerSupplyInfos on cm.Consumerid equals csi.ConsumerId
                        join cts in _dbContext.Consumertariffcategorysupplytypes on cm.Consumerid equals cts.Consumerid
                        join mr in _dbContext.Meterreadings.Where(fromandToDatePredicate) on mt.Meterid equals mr.Meterid
                        join lk in _dbContext.Lookups on mt.Communicationtype equals lk.Id
                        where mt.IsActive == true && mt.IsDeleted == false
                         && cm.IsActive == true && cm.IsDeleted == false
                         && mr.IsActive == true && mr.IsDeleted == false
                         && mt.Status != (int)MeterStatus.AVAILABLE
                         && _adminIds.Contains(cm.Adminhierarchyid)
                         && cts.Tariffcategoryid == request.TariffCategoryId
                        select new MeterReadingDetailViewModel
                        {
                            MeterId = mt.Meterid,
                            MeterMake = mt.Metermanufacturename,
                            CommunicationType = lk.Shortdescription,
                            MeterReadingDate = mr.Metercurrentreadingddate,
                            MeterCurrentReading = mr.Metercurrreading,
                            MeterStatus = ((MeterStatus)mt.Status).ToString()
                        };

            int total = await query.CountAsync();
            query = _genericUtility.UsePagingSortingInData(query, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            var results = await query.ToListAsync();

            return (results, total);
        }

        public async Task<(List<MeterReadingDetailViewModel> list, int total)> MonthlyMeterReadingDetailedNotReceivedReport(MeterReadingDetailFilter request, Expression<Func<Meter, bool>> MeterMakePredicate,
            Expression<Func<Meterreading, bool>> fromandToDatePredicate)
        {
            var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { request.AdminHierarchyId });

            var query = from mt in _dbContext.Meters.Where(MeterMakePredicate)
                        join cm in _dbContext.Consumers on mt.Meterid equals cm.Meterid
                        join csi in _dbContext.ConsumerSupplyInfos on cm.Consumerid equals csi.ConsumerId
                        join cts in _dbContext.Consumertariffcategorysupplytypes on cm.Consumerid equals cts.Consumerid
                        join lk in _dbContext.Lookups on mt.Communicationtype equals lk.Id
                        join mrTemp in _dbContext.Meterreadings
                            .Where(x => x.IsActive && !x.IsDeleted).Where(fromandToDatePredicate)
                        on mt.Meterid equals mrTemp.Meterid into meterReadingsGroup
                        from mr in meterReadingsGroup.DefaultIfEmpty()
                        where mt.IsActive == true && mt.IsDeleted == false
                         && cm.IsActive == true && cm.IsDeleted == false
                         && mt.Status != (int)MeterStatus.AVAILABLE
                         && _adminIds.Contains(cm.Adminhierarchyid)
                         && cts.Tariffcategoryid == request.TariffCategoryId
                         && mr == null
                        select new MeterReadingDetailViewModel
                        {
                            MeterId = mt.Meterid,
                            MeterMake = mt.Metermanufacturename,
                            CommunicationType = lk.Shortdescription,
                            MeterStatus = ((MeterStatus)mt.Status).ToString()
                        };

            int total = await query.CountAsync();
            query = _genericUtility.UsePagingSortingInData(query, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            var results = await query.ToListAsync();

            return (results, total);
        }

        #endregion

        public async Task<List<MeterDetailsV1>> GetMeterMake()
        {
            var MeterMakeList = await (from mt in _dbContext.Meters
                                       where mt.IsActive == true && mt.IsDeleted == false && mt.Metermanufacturename != null
                                       && mt.Metermanufacturename.Length > 0
                                       select new MeterDetailsV1
                                       {
                                           Metermanufacturename = mt.Metermanufacturename
                                       }).Distinct().ToListAsync();

            return MeterMakeList;
        }
    }
}