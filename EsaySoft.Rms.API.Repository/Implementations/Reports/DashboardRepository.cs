using DocumentFormat.OpenXml.Drawing;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Reports;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Reports
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public DashboardRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService)
        {
            _dbContext = dbContext;
            _genericUtility = geneticDataProcessService;
        }

        /// <summary>
        /// Method for getting location wise process summary data
        /// </summary>
        /// <param name="finyearId"></param>
        /// <param name="finyearDetailId"></param>
        /// <param name="adminHierarchyIds"></param>
        /// <returns></returns>
        public async Task<List<LocationWiseProcessSummaryViewModel>> GetLocationWiseSummaryData(int finyearId, int finyearDetailId, List<int> adminHierarchyIds)
        {
            var _data = await (from lw in _dbContext.LocationWiseProcessSummaries
                               join ah in _dbContext.Adminhierarchies on lw.AdminHierarchyId equals ah.Adminhierarchyid
                               join bg in _dbContext.Billinggroups on lw.BillingGroupId equals bg.Billinggroupid
                               join lk in _dbContext.Lookups on lw.CategoryId equals lk.Id
                               join fm in _dbContext.FinancialYearDetails on lw.FinyearDetailId equals fm.Id
                               join fy in _dbContext.FinancialYears on fm.Finyearid equals fy.Id
                               where lw.FinyearId == finyearId
                               && lw.FinyearDetailId == finyearDetailId
                               && adminHierarchyIds.Contains(lw.AdminHierarchyId)
                               select new LocationWiseProcessSummaryViewModel
                               {
                                   Id = lw.Id,
                                   AdminHierarchyId = lw.AdminHierarchyId,
                                   AdminHierarcyName = ah.Adminhierarchysyscode,
                                   FinyearId = lw.FinyearId,
                                   FinyearDetailId = lw.FinyearDetailId,
                                   MonthName = fm.Monthname + "-" + fy.Finyearname,
                                   BillingGroupId = lw.BillingGroupId,
                                   BillingGroupName = bg.Billinggroupsyscode,
                                   CategoryId = lw.CategoryId,
                                   CategoryName = lk.Longdescription,
                                   TariffId = lw.TariffId,
                                   ActiveConsumerCount = lw.ActiveConsumerCount,
                                   TempDisconnectConsumerCount = lw.TempDisconnectConsumerCount,
                                   PermDisconnetConsumerCount = lw.PermDisconnetConsumerCount,
                                   TotalReadingReceiveCount = lw.TotalReadingReceiveCount,
                                   TotalValidReadingCount = lw.TotalValidReadingCount,
                                   TotalInValidReadingCount = lw.TotalInValidReadingCount,
                                   TotalConsumerUnit = lw.TotalConsumerUnit,
                                   TotalBilledConsumerCount = lw.TotalBilledConsumerCount,
                                   TotalValidBillConsumerCount = lw.TotalValidBillConsumerCount,
                                   TotalInvalidBillConsumerCount = lw.TotalInvalidBillConsumerCount,
                                   TotalUnBilledCounsumerCount = lw.TotalUnBilledCounsumerCount,
                                   TotalBilledAmount = lw.TotalBilledAmount,
                                   FullPaidConsumerCount = lw.FullPaidConsumerCount,
                                   PartialPaidConsumerCount = lw.PartialPaidConsumerCount,
                                   TotalReceiveAmount = lw.TotalReceiveAmount,
                                   DefaulterCount = lw.DefaulterCount,
                                   TotalDefaulterAmount = lw.TotalDefaulterAmount,
                                   Status = lw.Status,
                                   LastProcessedOn = lw.LastProcessedOn
                               }).ToListAsync();
            return _data;
        }

        /// <summary>
        /// Method for getting dashboard last three month data
        /// </summary>
        /// <param name="finyearDetailIds"></param>
        /// <param name="adminHierarchyIds"></param>
        /// <returns></returns>
        public async Task<List<LocationWiseProcessSummaryViewModel>> GetDashboardLastThreeMonthData(List<int> finyearDetailIds, List<int> adminHierarchyIds)
        {
            var _data = await (from lw in _dbContext.LocationWiseProcessSummaries
                               join ah in _dbContext.Adminhierarchies on lw.AdminHierarchyId equals ah.Adminhierarchyid
                               join bg in _dbContext.Billinggroups on lw.BillingGroupId equals bg.Billinggroupid
                               join lk in _dbContext.Lookups on lw.CategoryId equals lk.Id
                               join fm in _dbContext.FinancialYearDetails on lw.FinyearDetailId equals fm.Id
                               join fy in _dbContext.FinancialYears on fm.Finyearid equals fy.Id
                               where finyearDetailIds.Contains(lw.FinyearDetailId)
                               && adminHierarchyIds.Contains(lw.AdminHierarchyId)
                               select new LocationWiseProcessSummaryViewModel
                               {
                                   Id = lw.Id,
                                   AdminHierarchyId = lw.AdminHierarchyId,
                                   AdminHierarcyName = ah.Adminhierarchysyscode,
                                   FinyearId = lw.FinyearId,
                                   FinyearDetailId = lw.FinyearDetailId,
                                   MonthName = fm.Monthname + "-" + fy.Finyearname,
                                   BillingGroupId = lw.BillingGroupId,
                                   BillingGroupName = bg.Billinggroupsyscode,
                                   CategoryId = lw.CategoryId,
                                   CategoryName = lk.Longdescription,
                                   CategoryColorCode = lk.SpecialCode,
                                   TariffId = lw.TariffId,
                                   ActiveConsumerCount = lw.ActiveConsumerCount,
                                   TempDisconnectConsumerCount = lw.TempDisconnectConsumerCount,
                                   PermDisconnetConsumerCount = lw.PermDisconnetConsumerCount,
                                   TotalReadingReceiveCount = lw.TotalReadingReceiveCount,
                                   TotalValidReadingCount = lw.TotalValidReadingCount,
                                   TotalInValidReadingCount = lw.TotalInValidReadingCount,
                                   TotalConsumerUnit = lw.TotalConsumerUnit,
                                   TotalBilledConsumerCount = lw.TotalBilledConsumerCount,
                                   TotalValidBillConsumerCount = lw.TotalValidBillConsumerCount,
                                   TotalInvalidBillConsumerCount = lw.TotalInvalidBillConsumerCount,
                                   TotalUnBilledCounsumerCount = lw.TotalUnBilledCounsumerCount,
                                   TotalBilledAmount = lw.TotalBilledAmount,
                                   FullPaidConsumerCount = lw.FullPaidConsumerCount,
                                   PartialPaidConsumerCount = lw.PartialPaidConsumerCount,
                                   TotalReceiveAmount = lw.TotalReceiveAmount,
                                   DefaulterCount = lw.DefaulterCount,
                                   TotalDefaulterAmount = lw.TotalDefaulterAmount,
                                   Status = lw.Status,
                                   LastProcessedOn = lw.LastProcessedOn
                               }).ToListAsync();
            return _data;
        }

        /// <summary>
        /// Method for Retrieve Defaulter Data
        /// </summary>
        /// <param name="finyearId"></param>
        /// <param name="finyearDetailId"></param>
        /// <param name="adminHierarchyIds"></param>
        /// <param name="symbol"></param>
        /// <param name="unitSuffix"></param>
        /// <param name="divisor"></param>
        /// <returns></returns>
        public async Task<List<DashboardDefaulterAnalysisViewModel>> GetDefaulterAnalysisData(int finyearId, int finyearDetailId, List<int> adminHierarchyIds,
                                                                                                string symbol, string unitSuffix, decimal divisor)
        {
            var result = await (from da in _dbContext.LocationWiseProcessSummaries
                                join lk in _dbContext.Lookups on da.CategoryId equals lk.Id
                                where da.FinyearId == finyearId
                                && da.FinyearDetailId == finyearDetailId
                                && adminHierarchyIds.Contains(da.AdminHierarchyId)
                                group da by new { da.CategoryId, lk.Longdescription, lk.SpecialCode } into grouped
                                select new DashboardDefaulterAnalysisViewModel
                                {
                                    CategoryName = grouped.Key.Longdescription,
                                    DefaulterCount = grouped.Sum(x => x.DefaulterCount),
                                    DefaulterAmount = Math.Round(grouped.Sum(x => x.TotalDefaulterAmount)/divisor, 3),
                                    ColorCode = grouped.Key.SpecialCode,
                                    Unit = unitSuffix,
                                    Currency = symbol
                                }).ToListAsync();
            return result;
        }
    }
}