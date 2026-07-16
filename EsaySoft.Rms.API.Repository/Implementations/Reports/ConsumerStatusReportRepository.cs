using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Reports;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Reports
{
    public class ConsumerStatusReportRepository : IConsumerStatusReportRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;

        public ConsumerStatusReportRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService, IAdminHierarchyRepository adminHierarchyRepository)
        {
            _dbContext = dbContext;
            _genericUtility = geneticDataProcessService;
            _adminHierarchyRepository = adminHierarchyRepository;
        }

        /// <summary>
        /// Method for Consumer Status Summary Report
        /// </summary>
        /// <param name="reportFilters"></param>
        /// <param name="userId"></param>
        /// <param name="tariffPredicate"></param>
        /// <returns></returns>
        public async Task<(List<ConsumerStatusDataSummaryViewModel> list, int total)> ConsumerStatusSummaryReport(SummaryReportParam request,
            Expression<Func<LocationWiseProcessSummary, bool>> tariffPredicate)
        {
            List<ConsumerStatusDataSummaryViewModel> results = [];

            foreach (var item in request.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });
                var query = await (from lwps in _dbContext.LocationWiseProcessSummaries.Where(tariffPredicate)
                                   join fy in _dbContext.FinancialYears on lwps.FinyearId equals fy.Id
                                   join fyd in _dbContext.FinancialYearDetails on lwps.FinyearDetailId equals fyd.Id
                                   join t in _dbContext.Tariffcategories on lwps.TariffId equals t.TariffCategoryId
                                   join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                   join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                   from par in parent.DefaultIfEmpty()
                                   where lwps.FinyearDetailId == request.FinYearDetailId
                                      && _adminIds.Contains(lwps.AdminHierarchyId)
                                   group lwps by new
                                   {
                                       ParentAdminHierarchyId = par.Adminhierarchyid,
                                       AdminHierarchyId = chi.Adminhierarchyid,
                                       lwps.TariffId,
                                       FinYearId = fy.Id,
                                       FinYearDetailId = fyd.Id,
                                       Year = fy.Finyearname,
                                       Month = fyd.Monthname,
                                       ParentAdminHierarchy = par.Adminhierarchysyscode,
                                       AdminHierarchy = chi.Adminhierarchysyscode,
                                       Tariff = t.TariffCategorySysCode
                                   } into g
                                   select new ConsumerStatusDataSummaryViewModel
                                   {
                                       Year = g.Key.Year,
                                       Month = g.Key.Month,
                                       ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                                       AdminHierarchy = g.Key.AdminHierarchy,
                                       TariffCategory = g.Key.Tariff,
                                       FinYearId = g.Key.FinYearId,
                                       FinYearDetailId = g.Key.FinYearDetailId,
                                       ParentAdminHierarchyId = g.Key.ParentAdminHierarchyId,
                                       AdminHierarchyId = g.Key.AdminHierarchyId,
                                       TariffCategoryId = g.Key.TariffId,
                                       ActiveConsumer = (int)g.Sum(x => x.ActiveConsumerCount),
                                       TemporaryDisconnected = (int)g.Sum(x => x.TempDisconnectConsumerCount),
                                       PermanentDisconnected = (int)g.Sum(x => x.PermDisconnetConsumerCount),
                                       TotalConsumer = (int)g.Sum(x => x.ActiveConsumerCount + x.TempDisconnectConsumerCount + x.PermDisconnetConsumerCount)
                                   }).ToListAsync();
                results.AddRange(query);
            }
            int total = results.Count;
            results = _genericUtility.UsePagingSortingInData(results, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            return (results, total);
        }

        /// <summary>
        /// Method for Consumer Status Detailed Report
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        public async Task<(List<ConsumerStatusDetailViewModel> list, int total)> ConsumerStatusDetailedReport(ConsumerStatusDetailFilter request, Expression<Func<Consumer, bool>> consumerPredicate,
            Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate)
        {
            var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { request.AdminHierarchyId });
            var query = from c in _dbContext.Consumers.Where(consumerPredicate)
                        join p in _dbContext.Persons on c.PersonId equals p.PersonId
                        join csi in _dbContext.ConsumerSupplyInfos.Where(consumerSupplyInfoPredicate) on c.Consumerid equals csi.ConsumerId
                        join cts in _dbContext.Consumertariffcategorysupplytypes on c.Consumerid equals cts.Consumerid
                        join tc in _dbContext.Tariffcategories on cts.Tariffcategoryid equals tc.TariffCategoryId
                        join chi in _dbContext.Adminhierarchies on c.Adminhierarchyid equals chi.Adminhierarchyid
                        join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                        from par in parent.DefaultIfEmpty()
                        where c.ConsumerStatus == request.ConsumerStatus && c.IsActive && !c.IsDeleted &&
                            cts.IsActive && !cts.IsDeleted && cts.Tariffcategoryid == request.TariffCategoryId
                            && _adminIds.Contains(c.Adminhierarchyid)
                        select new ConsumerStatusDetailViewModel
                        {
                            ServiceStartDate = csi.ServiceStartDate,
                            ConsumerNo = c.ConsumerNo,
                            ConsumerName = c.Fullname,
                            ConsumerStatus = ((ConsumerStatusEnum)c.ConsumerStatus).ToString(),
                        };

            int total = await query.CountAsync();
            query = _genericUtility.UsePagingSortingInData(query, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);

            var results = await query.ToListAsync();

            return (results, total);
        }

        public async Task<(List<BillingCycleMappingOutput> list, int total)> BillingProcessingCycleMappingReport(BillingGroupFilter billingGroupFilter, Expression<Func<Billinggroup, bool>> BillingGroupPredicate)
        {
            int total = 0;
            var Yearname = string.Empty;
            var Monthname = string.Empty;
            var Year = string.Empty;

            List<BillingProcessCycleMappingReportViewModel> BillingGroup = [];

            foreach (var item in billingGroupFilter.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });
                Expression<Func<Consumer, bool>> FinancialYearPredicate = c => true;

                if (billingGroupFilter.FinYearId > 0 && billingGroupFilter.FinYearDetailId > 0)
                {
                    Yearname = _dbContext.FinancialYears.Where(c => c.Id == billingGroupFilter.FinYearId)
                                   .Select(c => c.Finyearname).FirstOrDefault();

                    var MonthDetails = _dbContext.FinancialYearDetails.Where(c => c.Id == billingGroupFilter.FinYearDetailId && c.Finyearid == billingGroupFilter.FinYearId)
                                   .Select(c => new { c.Id, c.Monthname, c.Enddate, c.Startdate }).FirstOrDefault();

                    Monthname = MonthDetails.Monthname;


                    FinancialYearPredicate = c => ((c.ConsumerStatus == (int)ConsumerStatusEnum.Active && c.CreatedOn.Month <= MonthDetails.Enddate.Month
                    && c.CreatedOn.Year == MonthDetails.Enddate.Year) ||
                    (c.ConsumerStatus == (int)ConsumerStatusEnum.TemporarilyDisconnected
                    && c.StatusChangeDate.HasValue
                    && c.StatusChangeDate.Value.Year.ToString() == Yearname
                    && c.StatusChangeDate.Value.Month == billingGroupFilter.FinYearDetailId));


                }

                var query = await (from bl in _dbContext.Billinggroups.Where(BillingGroupPredicate)
                                   join cn in _dbContext.Consumers.Where(FinancialYearPredicate) on bl.Billinggroupid equals cn.Billinggroupid
                                   join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                   join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                   from par in parent.DefaultIfEmpty()
                                   join pc in _dbContext.Processcreations on bl.Billinggroupid equals pc.Billgroupid
                                   //join pct in _dbContext.Processtypes on pc.Processtypeid equals pct.Id
                                   where bl.IsActive == true && cn.IsActive == true && cn.ConsumerStatus != (int)ConsumerStatusEnum.PermanentlyDisconnected
                                   && par.IsActive == true && chi.IsActive == true
                                   && pc.Processtypeid == (int)ProcessTypeEnum.BILLGENERATION
                                   && _adminIds.Contains(cn.Adminhierarchyid)
                                   group new { bl, cn, pc } by new
                                   {
                                       ParentAdminHierarchyId = par.Adminhierarchyid,
                                       AdminHierarchyId = chi.Adminhierarchyid,
                                       ParentAdminHierarchy = par.Adminhierarchysyscode,
                                       AdminHierarchy = chi.Adminhierarchysyscode,
                                       BillGroupId = bl.Billinggroupid,
                                       //BillGrpName = bl.Billinggroupshortdesc,
                                       ////BillGrpShortDesc = bl.Billinggroupshortdesc,
                                       ////processName = pc.Processname,
                                       //startDay = pc.StartDay,
                                       //startTime = pc.Starttime,
                                       //cutoffDay = pc.Cutoffday

                                   } into grp

                                   select new BillingProcessCycleMappingReportViewModel
                                   {
                                       Year = Yearname,
                                       Month = Monthname,
                                       ParentAdminHierarchy = grp.Key.ParentAdminHierarchy,
                                       AdminHierarchy = grp.Key.AdminHierarchy,
                                       ParentAdminHierarchyId = grp.Key.ParentAdminHierarchyId,
                                       AdminHierarchyId = grp.Key.AdminHierarchyId,
                                       BillingGroupId = grp.Key.BillGroupId,
                                       Billinggroupsyscode = grp.FirstOrDefault().bl.Billinggroupsyscode,
                                       Billinggroupshortdesc = grp.FirstOrDefault().bl.Billinggroupshortdesc,
                                       ProcessName = grp.FirstOrDefault().pc.Processname,
                                       StartDay = grp.FirstOrDefault().pc.StartDay,
                                       StartTime = grp.FirstOrDefault().pc.Starttime,
                                       CuttoffDay = grp.FirstOrDefault().pc.Cutoffday,
                                       TotalConsumerCount = grp.Select(x => x.cn.Consumerid).Distinct().Count()
                                   }).ToListAsync();

                BillingGroup.AddRange(query);
            }
            total = BillingGroup.Count();
            var consolidatedTotal = BillingGroup.Sum(x => x.TotalConsumerCount);

            if (BillingGroup != null && BillingGroup.Any())
            {
                total = BillingGroup.Count();
                BillingGroup = _genericUtility.UsePagingSortingInData(BillingGroup, billingGroupFilter.PageNo, billingGroupFilter.PageSize, billingGroupFilter.OrderByColumn, billingGroupFilter.OrderBy);

            }

            var groupTotals = BillingGroup.GroupBy(x => new { x.BillingGroupId, x.Billinggroupshortdesc })
            .Select(g => new BillingGroupSummary
            {
                BillingGroupId = g.Key.BillingGroupId,
                BillingGroupName = g.Key.Billinggroupshortdesc,
                TotalConsumerCount = g.Sum(x => x.TotalConsumerCount ?? 0)
            }).ToList();

            foreach (var item in BillingGroup)
            {
                var group = groupTotals.First(x => x.BillingGroupId == item.BillingGroupId);
                item.GroupWiseTotalConsumerCount = group.TotalConsumerCount;
                item.ConsolidatedTotal = consolidatedTotal;
            }

            //var consolidatedTotal = groupTotals.Sum(x => x.TotalConsumerCount);

            var output = new BillingCycleMappingOutput
            {
                RecordList = BillingGroup,
                GroupWiseTotal = groupTotals,
                ConsolidatedTotal = consolidatedTotal
            };
            return (new List<BillingCycleMappingOutput> { output }, total);
        }

        /*
        public async Task<(List<SlabWiseConsumptionSummaryReportViewModel> list, int total)> SlabWiseConsumptionSummaryReportOriginal(CommonReportFilters reportFilters, Expression<Func<BillingHeader, bool>> OfficePredicate, Expression<Func<Tariffcategory, bool>> TariffPredicate, Expression<Func<BillingHeader, bool>> FinancialYearPredicate, Expression<Func<BillingHeader, bool>> FromandToDatePredicate)
        {
            int totalnoRowCnt = 0;
            var Yearname = string.Empty;
            var Monthname = string.Empty;
            var Year = string.Empty;
            var ToMonthname = string.Empty;
            var ToYearname = string.Empty;


            var baseQuery = _dbContext.BillingHeaders.Where(OfficePredicate);

            if (reportFilters.FinYearId > 0 && reportFilters.FinYearDetailId > 0)
            {
                Yearname = _dbContext.FinancialYears.Where(c => c.Id == reportFilters.FinYearId)
                               .Select(c => c.Finyearname).FirstOrDefault();

                var MonthDetails = _dbContext.FinancialYearDetails.Where(c => c.Id == reportFilters.FinYearDetailId && c.Finyearid == reportFilters.FinYearId)
                               .Select(c => new { c.Id, c.Monthname, c.Enddate, c.Startdate }).FirstOrDefault();

                Monthname = MonthDetails.Monthname;

                int Monthnumber = reportFilters.FromDate?.Month ?? 0;

                baseQuery = baseQuery.Where(FinancialYearPredicate);
            }
            else
            {
                Yearname = reportFilters.FromDate.Value.Year.ToString();
                Monthname = reportFilters.FromDate.Value.ToString("MMMM");
                ToYearname = reportFilters.ToDate.Value.Year.ToString();
                ToMonthname = reportFilters.ToDate.Value.ToString("MMMM");
                baseQuery = baseQuery.Where(FromandToDatePredicate);
            }


            var query = await (from bh in baseQuery
                               join tc in _dbContext.Tariffcategories.Where(TariffPredicate)
                               on bh.TariffCategoryId equals tc.Tariffcategoryid
                               join d in _dbContext.Adminhierarchies on bh.AdminHierarchyId equals d.Adminhierarchyid
                               join tctc in _dbContext.Tariffcategorytariffcomponents on tc.Tariffcategoryid equals tctc.Tariffcategoryid
                               join tccr in _dbContext.Tariffcomponentcategoryrateslabs on new { tctc.Tariffcategoryid, tctc.Tariffcomponentid } equals new { Tariffcategoryid = tccr.Tariffcategoryid, Tariffcomponentid = tccr.Tariffcomponentid }
                               //join tcom in _dbContext.Tariffcomponents on tccr.Tariffcomponentid equals tcom.Tariffcomponentid
                               join rs in _dbContext.Rateslabs on tccr.Rateslabid equals rs.Rateslabid
                               join rsd in _dbContext.Rateslabdetails on rs.Rateslabid equals rsd.Rateslabid

                               where tc.IsActive == true && rs.IsActive == true && tccr.IsActive == true
                               && bh.TotalConsumtionUnit >= rsd.Minunit && bh.TotalConsumtionUnit <= rsd.Maxunit
                               group bh by new
                               {
                                   AdminHierarchyid = d.Adminhierarchyid,
                                   AdminOffice = d.Adminhierarchyshortdesc,
                                   tc.Tariffcategoryshortdesc,
                                   tc.Tariffcategoryid,
                                   rsd.Rateslabid,
                                   rsd.Id,
                                   SlabMin = rsd.Minunit,
                                   SlabMax = rsd.Maxunit
                               } into g
                               select new
                               {
                                   Year = Yearname,
                                   Month = Monthname,
                                   ToYearName = ToYearname,
                                   ToMonthName = ToMonthname,
                                   AdminHierarchyid = g.Key.AdminHierarchyid,
                                   AdminOffice = g.Key.AdminOffice,
                                   TariffCategoryId = g.Key.Tariffcategoryid,
                                   TariffCategory = g.Key.Tariffcategoryshortdesc,
                                   RateSlabid = g.Key.Rateslabid,
                                   RatesladDetailid = g.Key.Id,
                                   g.Key.SlabMin,
                                   g.Key.SlabMax,
                                   NoOfBill = g.Select(x => x.BillNo).Distinct().Count(),
                                   UnitBilled = g.Select(x => x.TotalConsumtionUnit).Sum(),
                                   Amount = g.Sum(x => x.TotalPayableAmount)

                               }).ToListAsync();

            var groupQuery = query.Select(x => new
            {
                x.AdminHierarchyid,
                x.AdminOffice,
                x.TariffCategoryId,
                x.TariffCategory,
                x.RateSlabid,
                x.RatesladDetailid,
                SlabNo = $"{x.SlabMin}-{x.SlabMax}", // OR number slabs later
                x.NoOfBill,
                x.UnitBilled,
                x.Amount
            }).GroupBy(x => new
            {
                x.AdminHierarchyid,
                x.AdminOffice,
                x.TariffCategoryId,
                x.TariffCategory,
                x.RateSlabid
            }).Select(g => new SlabWiseConsumptionSummaryReportViewModel
            {
                Year = Yearname,
                Month = Monthname,
                ToYear = ToYearname,
                ToMonth = ToMonthname,
                AdminOfficeId = g.Key.AdminHierarchyid,
                OfficeName = g.Key.AdminOffice,
                TariffCategoryId = g.Key.TariffCategoryId,
                TariffCategory = g.Key.TariffCategory,
                RateSlabId = g.Key.RateSlabid,
                slabdetailModel = g.Select(s => new SlabDetailModel
                {
                    RateSlabDetailId = s.RatesladDetailid,
                    SlabName = s.SlabNo,
                    NoOfBill = s.NoOfBill,
                    UnitBilled = s.UnitBilled,
                    Amount = s.Amount
                }).ToList(),
                TotalBills = g.Sum(x => x.NoOfBill),
                TotalUnits = g.Sum(x => x.UnitBilled),
                TotalAmount = g.Sum(x => x.Amount)
            }).ToList();

            int total = groupQuery.Count();
            var SlabwiseConsumption = groupQuery;

            if (SlabwiseConsumption != null && SlabwiseConsumption.Count() > 0)
            {
                if (!string.IsNullOrEmpty(reportFilters.SearchColumn))
                {
                    SlabwiseConsumption = _genericUtility.FilterListData(SlabwiseConsumption, reportFilters.SearchColumn, reportFilters.SearchText.ToLower(), reportFilters.SearchDataType);
                }

                total = SlabwiseConsumption.Count();
                SlabwiseConsumption = _genericUtility.UsePagingSortingInData(SlabwiseConsumption, reportFilters.PageNo, reportFilters.PageSize, reportFilters.OrderByColumn, reportFilters.OrderBy);

            }
            return (SlabwiseConsumption, total);

        }

        public async Task<(List<SlabWiseConsumptionDetailReportViewModel> list, int total)> SlabWiseConsumptionDetailedReportOriginal(SlabWiseConsumptionDetailSearchFilter slabWiseDetailSearchFilter)
        {
            int totalnoRowCnt = 0;
            int PageSize = 10;

            slabWiseDetailSearchFilter.PageSize = PageSize;

            var SelectedSlab = await _dbContext.Rateslabdetails.Where(x => x.Rateslabid == slabWiseDetailSearchFilter.RateSlabId && x.Id == slabWiseDetailSearchFilter.RateslabDetailId 
                               && x.IsActive == true && x.IsDeleted == false).ToListAsync();

            var query = await (from bh in _dbContext.BillingHeaders
                               join cm in _dbContext.Consumers on bh.ConsumerId equals cm.Consumerid
                               join tc in _dbContext.Tariffcategories on bh.TariffCategoryId equals tc.Tariffcategoryid
                               join d in _dbContext.Adminhierarchies on bh.AdminHierarchyId equals d.Adminhierarchyid
                               join tctc in _dbContext.Tariffcategorytariffcomponents on tc.Tariffcategoryid equals tctc.Tariffcategoryid
                               join tccr in _dbContext.Tariffcomponentcategoryrateslabs on new { tctc.Tariffcategoryid, tctc.Tariffcomponentid } equals new { Tariffcategoryid = tccr.Tariffcategoryid, Tariffcomponentid = tccr.Tariffcomponentid }
                               //join tcom in _dbContext.Tariffcomponents on tccr.Tariffcomponentid equals tcom.Tariffcomponentid
                               join rs in _dbContext.Rateslabs on tccr.Rateslabid equals rs.Rateslabid
                               join rsd in _dbContext.Rateslabdetails on rs.Rateslabid equals rsd.Rateslabid


                               where tc.IsActive == true && rs.IsActive == true && tccr.IsActive == true && tctc.IsActive == true
                               && tc.Tariffcategoryid == slabWiseDetailSearchFilter.TariffCategoryId && rs.Rateslabid == slabWiseDetailSearchFilter.RateSlabId
                               && d.Adminhierarchyid == slabWiseDetailSearchFilter.AdminHierarchyId
                               orderby cm.Consumerid descending


                               select new
                               {
                                   BillNo = bh.BillNo,
                                   AdminOfficeId = d.Adminhierarchyid,
                                   OfficeName = d.Adminhierarchysyscode,
                                   ConsumerId = cm.Consumerid,
                                   ConsumerNo = cm.ConsumerNo,
                                   ConsumerName = cm.Fullname,
                                   MeterNo = cm.Meterid,
                                   TariffCategory = tc.Tariffcategoryshortdesc!,
                                   TotalAmount = bh.TotalPayableAmount,
                                   TotalConsumption = bh.TotalConsumtionUnit,
                                   //MinimumUnit = rsd.Minunit,
                                   //MaximumUnit = rsd.Maxunit,
                                   rateslabdetailId = rsd.Id
                               }).ToListAsync();


            var FilterQuery = (from uq in query
                               join rsd in _dbContext.Rateslabdetails on uq.rateslabdetailId equals rsd.Id
                               where uq.rateslabdetailId == slabWiseDetailSearchFilter.RateslabDetailId
                               && rsd.IsActive == true
                               select new SlabWiseConsumptionDetailReportViewModel
                               {
                                   AdminOfficeId = uq.AdminOfficeId,
                                   OfficeName = uq.OfficeName,
                                   ConsumerId = uq.ConsumerId,
                                   ConsumerName = uq.ConsumerName,
                                   ConsumerNo = uq.ConsumerNo,
                                   MeterNo = uq.MeterNo,
                                   TariffCategory = uq.TariffCategory,
                                   TotalAmount = uq.TotalAmount,
                                   TotalConsumption = uq.TotalConsumption
                               }).ToList();


            var SlabwiseConsumption = FilterQuery.ToList();
            int total = 0;
            if (SlabwiseConsumption.Any())
            {
                if (!string.IsNullOrEmpty(slabWiseDetailSearchFilter.SearchColumn))
                {
                    SlabwiseConsumption = _genericUtility.FilterListData(SlabwiseConsumption, slabWiseDetailSearchFilter.SearchColumn, slabWiseDetailSearchFilter.SearchText.ToLower(), slabWiseDetailSearchFilter.SearchDataType);
                }

                total = SlabwiseConsumption.Count();
                SlabwiseConsumption = _genericUtility.UsePagingSortingInData(SlabwiseConsumption, slabWiseDetailSearchFilter.PageNo, slabWiseDetailSearchFilter.PageSize, slabWiseDetailSearchFilter.OrderByColumn, slabWiseDetailSearchFilter.OrderBy);

            }
            return (SlabwiseConsumption, total);
        }
        */

        public async Task<List<YearMonthModel>> GetYearsAndMonthDetails()
        {
            var finYearMonthDetail = await (from yr in _dbContext.FinancialYears
                                            join mo in _dbContext.FinancialYearDetails on yr.Id equals mo.Finyearid
                                            orderby mo.Id ascending
                                            select new YearMonthModel
                                            {
                                                YearId = yr.Id,
                                                YearCode = yr.Finyearcode,
                                                YearName = yr.Finyearname,
                                                MonthId = mo.Id,
                                                MonthName = mo.Monthname,
                                                MonthCode = mo.Monthcode,
                                                MonthNumber = mo.Monthno
                                            }).ToListAsync();
            return finYearMonthDetail;
        }
        public async Task<(List<SlabWiseConsumptionSummaryReportViewModel> list, int total)> SlabWiseConsumptionSummaryReport(CommonReportFilters reportFilters, Expression<Func<Tariffcategory, bool>> TariffPredicate, Expression<Func<BillingHeader, bool>> FinancialYearPredicate, Expression<Func<BillingHeader, bool>> FromandToDatePredicate)
        {
            var Yearname = string.Empty;
            var Monthname = string.Empty;
            var Year = string.Empty;
            var ToMonthname = string.Empty;
            var ToYearname = string.Empty;
            int FromMonthnumber = 0;
            int ToMonthnumber = 0;
            int total = 0;
            int iPageNo = 0;
            int iPagesize = 0;

            List<SlabWiseConsumptionSummaryReportViewModel> SlabwiseConsumption = [];

            var finYearMonthDetail = await GetYearsAndMonthDetails();

            foreach (var item in reportFilters.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });
                IQueryable<BillingHeader> baseQuery = _dbContext.BillingHeaders;

                if (reportFilters.FinYearId > 0 && reportFilters.FinYearDetailId > 0)
                {
                    Yearname = _dbContext.FinancialYears.Where(c => c.Id == reportFilters.FinYearId)
                                   .Select(c => c.Finyearname).FirstOrDefault();

                    var MonthDetails = _dbContext.FinancialYearDetails.Where(c => c.Id == reportFilters.FinYearDetailId && c.Finyearid == reportFilters.FinYearId)
                                   .Select(c => new { c.Id, c.Monthname, c.Enddate, c.Startdate, c.Monthno }).FirstOrDefault();

                    Monthname = MonthDetails.Monthname;

                    FromMonthnumber = MonthDetails.Monthno;
                    ToMonthnumber = MonthDetails.Monthno;
                    ToYearname = Yearname;
                    baseQuery = baseQuery.Where(FinancialYearPredicate);
                }
                else
                {
                    Yearname = reportFilters.FromDate.Value.Year.ToString();
                    Monthname = reportFilters.FromDate.Value.ToString("MMMM");
                    FromMonthnumber = reportFilters.FromDate.Value.Month;
                    ToYearname = reportFilters.ToDate.Value.Year.ToString();
                    ToMonthname = reportFilters.ToDate.Value.ToString("MMMM");
                    ToMonthnumber = reportFilters.ToDate.Value.Month;

                    var dateRange = finYearMonthDetail.Where(x =>
                                    // From year: months >= FromMonth (Nov–Dec 2025)
                                    (int.Parse(x.YearCode!) > int.Parse(Yearname) ||
                                    (int.Parse(x.YearCode!) == int.Parse(Yearname) && x.MonthNumber >= FromMonthnumber))
                                    &&
                                    // To year: months <= ToMonth (Jan 2026)
                                    (int.Parse(x.YearCode!) < int.Parse(ToYearname) ||
                                    (int.Parse(x.YearCode!) == int.Parse(ToYearname) && x.MonthNumber <= ToMonthnumber)))
                                    .Select(x => new
                                    {
                                        x.YearId,
                                        x.MonthId,

                                    }).ToList();

                    var finYearIds = dateRange.Select(x => x.YearId).Distinct().ToList();
                    var finYearDetailid = dateRange.Select(x => x.MonthId).Distinct().ToList();

                    baseQuery = baseQuery.Where(x => finYearIds.Contains(x.FinyearId) && finYearDetailid.Contains(x.FinyearDetailId));
                }


                var query = await (from bsd in _dbContext.BillingSlabDetails
                                   join bd in baseQuery on bsd.BillNo equals bd.BillNo
                                   join tc in _dbContext.Tariffcategories.Where(TariffPredicate)
                                   on bd.TariffCategoryId equals tc.TariffCategoryId

                                   //join bh in baseQuery on bsd.BillNo equals bh.BillNo into bhJoin
                                   //from bhg in bhJoin.DefaultIfEmpty()         // LEFT JOIN bills

                                   join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                   join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                   from par in parent.DefaultIfEmpty()         // LEFT JOIN office

                                   where tc.IsActive && bsd.RateSlabDetailId != null
                                   && bd.BillStatus == "Validated" && bsd.MaxUnit > 0
                                   && _adminIds.Contains(bd.AdminHierarchyId)
                                   //&& bhg.TotalConsumtionUnit >= bsd.MinUnit && bhg.TotalConsumtionUnit <= bsd.MaxUnit

                                   group new { bsd, bd } by new
                                   {
                                       ParentAdminHierarchyId = par.Adminhierarchyid,
                                       AdminHierarchyId = chi.Adminhierarchyid,
                                       ParentAdminHierarchy = par.Adminhierarchysyscode,
                                       AdminHierarchy = chi.Adminhierarchysyscode,
                                       tc.TariffCategoryId,
                                       tc.TariffCategoryShortDesc
                                       //bsd.MinUnit,
                                       //bsd.MaxUnit,
                                       //bsd.RateSlabDetailId
                                   }
                                   into g

                                   select new SlabWiseConsumptionSummaryReportViewModel
                                   {
                                       Year = Yearname,
                                       FromMonthText = Monthname,
                                       ToYear = ToYearname,
                                       ToMonthText = ToMonthname,
                                       FromMonth = FromMonthnumber,
                                       ToMonth = ToMonthnumber,

                                       ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                                       AdminHierarchy = g.Key.AdminHierarchy,
                                       ParentAdminHierarchyId = g.Key.ParentAdminHierarchyId,
                                       AdminHierarchyId = g.Key.AdminHierarchyId,
                                       TariffCategoryId = g.Key.TariffCategoryId,
                                       TariffCategory = g.Key.TariffCategoryShortDesc,

                                       slabdetailModel = g.GroupBy(x => new
                                       {
                                           x.bsd.MinUnit,
                                           x.bsd.MaxUnit,
                                           x.bsd.RateSlabDetailId
                                       }).Select(s => new SlabDetailModel
                                       {
                                           Minunit = Convert.ToInt32(s.Key.MinUnit),
                                           Maxunit = Convert.ToInt32(s.Key.MaxUnit),
                                           //RateSlabDetailId = s.Select(x => x.bsd.RateSlabDetailId).FirstOrDefault(),
                                           RateSlabDetailId = s.Key.RateSlabDetailId,
                                           SlabName = $"{s.Key.MinUnit}-{s.Key.MaxUnit}",

                                           NoOfBill = s.Where(x => x.bd != null
                                                      && x.bd.TotalConsumtionUnit >= s.Key.MinUnit
                                                      && x.bd.TotalConsumtionUnit <= s.Key.MaxUnit)
                                           .Select(x => x.bd.BillNo).Distinct().Count(),

                                           UnitBilled = s.Where(x => x.bd != null
                                                   && x.bd.TotalConsumtionUnit >= s.Key.MinUnit
                                                   && x.bd.TotalConsumtionUnit <= s.Key.MaxUnit)
                                                .Sum(x => (int?)x.bd.TotalConsumtionUnit) ?? 0,

                                           Amount = s.Where(x => x.bd != null
                                                    && x.bd.TotalConsumtionUnit >= s.Key.MinUnit
                                                    && x.bd.TotalConsumtionUnit <= s.Key.MaxUnit)
                                                .Sum(x => (decimal?)x.bd.TotalPayableAmount) ?? 0


                                       }).ToList(),

                                       //TotalBills = g.Select(x => x.bd.BillNo).Distinct().Count(x => x != null),
                                       //TotalUnits = g.Sum(x => (int?)x.bd.TotalConsumtionUnit) ?? 0,
                                       //TotalAmount = g.Sum(x => (decimal?)x.bd.TotalPayableAmount) ?? 0
                                   }).ToListAsync();

                
                SlabwiseConsumption = query;
                foreach (var salb in SlabwiseConsumption)
                {
                    salb.TotalBills = salb.slabdetailModel.Sum(x => x.NoOfBill);
                    salb.TotalUnits = salb.slabdetailModel.Sum(x => x.UnitBilled);
                    salb.TotalAmount = salb.slabdetailModel.Sum(x => x.Amount);
                }
            }
            //int total = results.Count();
            //results = _genericUtility.UsePagingSortingInData(results, reportFilters.PageNo, reportFilters.PageSize, reportFilters.OrderByColumn, reportFilters.OrderBy);
            //return (results, total);

            if (SlabwiseConsumption != null && SlabwiseConsumption.Count() > 0)
            {
                if (!string.IsNullOrEmpty(reportFilters.SearchColumn))
                {
                    SlabwiseConsumption = _genericUtility.FilterListData(SlabwiseConsumption, reportFilters.SearchColumn, reportFilters.SearchText.ToLower(), reportFilters.SearchDataType);
                }

                total = SlabwiseConsumption.Count();
                SlabwiseConsumption = _genericUtility.UsePagingSortingInData(SlabwiseConsumption, reportFilters.PageNo, iPagesize, reportFilters.OrderByColumn, reportFilters.OrderBy);

            }
            return (SlabwiseConsumption, total);
        }

        public async Task<(List<SlabWiseConsumptionDetailReportViewModel> list, int total)> SlabWiseConsumptionDetailedReport(SlabWiseConsumptionDetailSearchFilter slabWiseDetailSearchFilter)
        {
            var finYearMonthDetail = await GetYearsAndMonthDetails();
            int adminHierarchy = slabWiseDetailSearchFilter.AdminHierarchyId.Value;

            var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { adminHierarchy });

            var YearMonthRange = finYearMonthDetail.Where(x =>
                                (int.Parse(x.YearCode!) > slabWiseDetailSearchFilter.Year ||
                                (int.Parse(x.YearCode!) == slabWiseDetailSearchFilter.Year && x.MonthNumber >= slabWiseDetailSearchFilter.FromMonth))
                                &&
                                (int.Parse(x.YearCode!) < slabWiseDetailSearchFilter.ToYear ||
                                (int.Parse(x.YearCode!) == slabWiseDetailSearchFilter.ToYear && x.MonthNumber <= slabWiseDetailSearchFilter.ToMonth)))
                                .Select(x => new
                                {
                                    x.YearId,
                                    x.MonthId
                                }).ToList();

            var finYearIds = YearMonthRange.Select(x => x.YearId).Distinct().ToList();
            var finYearDetailid = YearMonthRange.Select(x => x.MonthId).Distinct().ToList();

            var query = await (from bh in _dbContext.BillingHeaders
                               join cm in _dbContext.Consumers on bh.ConsumerId equals cm.Consumerid
                               join tc in _dbContext.Tariffcategories on bh.TariffCategoryId equals tc.TariffCategoryId
                               join chi in _dbContext.Adminhierarchies on adminHierarchy equals chi.Adminhierarchyid
                               join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                               from par in parent.DefaultIfEmpty()
                               join bsd in _dbContext.BillingSlabDetails on bh.BillNo equals bsd.BillNo

                               where tc.IsActive && bsd.RateSlabDetailId == slabWiseDetailSearchFilter.RateSlabDetailId
                               && bh.TotalConsumtionUnit >= slabWiseDetailSearchFilter.Minunit
                               && bh.TotalConsumtionUnit <= slabWiseDetailSearchFilter.Maxunit
                               && (slabWiseDetailSearchFilter.FromMonth == 0 || finYearDetailid.Contains(bh.FinyearDetailId))
                               && (slabWiseDetailSearchFilter.Year == 0 || finYearIds.Contains(bh.FinyearId))
                               && _adminIds.Contains(bh.AdminHierarchyId)
                               && bh.BillStatus == "Validated"
                               orderby cm.Consumerid descending
                               select new SlabWiseConsumptionDetailReportViewModel
                               {
                                   Year = slabWiseDetailSearchFilter.Year,
                                   ToYear = slabWiseDetailSearchFilter.ToYear,
                                   BillNo = bh.BillNo,
                                   ParentAdminHierarchy = par.Adminhierarchysyscode,
                                   AdminHierarchy = chi.Adminhierarchysyscode,
                                   ConsumerId = cm.Consumerid,
                                   ConsumerNo = cm.ConsumerNo,
                                   ConsumerName = cm.Fullname,
                                   MeterNo = cm.Meterid,
                                   TariffCategory = tc.TariffCategoryShortDesc!,
                                   TotalAmount = bh.TotalPayableAmount,
                                   TotalConsumption = bh.TotalConsumtionUnit,
                                   SlabDetailId = bsd.SlabDetailId
                               }).ToListAsync();


            var SlabwiseConsumption = query;
            int total = 0;
            if (SlabwiseConsumption.Any())
            {
                if (!string.IsNullOrEmpty(slabWiseDetailSearchFilter.SearchColumn))
                {
                    SlabwiseConsumption = _genericUtility.FilterListData(SlabwiseConsumption, slabWiseDetailSearchFilter.SearchColumn, slabWiseDetailSearchFilter.SearchText.ToLower(), slabWiseDetailSearchFilter.SearchDataType);
                }

                total = SlabwiseConsumption.Count();
                SlabwiseConsumption = _genericUtility.UsePagingSortingInData(SlabwiseConsumption, slabWiseDetailSearchFilter.PageNo, slabWiseDetailSearchFilter.PageSize, slabWiseDetailSearchFilter.OrderByColumn, slabWiseDetailSearchFilter.OrderBy);

            }
            return (SlabwiseConsumption, total);
        }

    }
}
