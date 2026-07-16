using System.Linq.Expressions;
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

namespace EsaySoft.Rms.API.Repository.Implementations.Reports
{
    public class BillingReportRepository : IBillingReportRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericUtility;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;

        public BillingReportRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService, IAdminHierarchyRepository adminHierarchyRepository)
        {
            _dbContext = dbContext;
            _genericUtility = geneticDataProcessService;
            _adminHierarchyRepository = adminHierarchyRepository;
        }

        public async Task<(List<BillCancellationReportViewModel> list, int total)> BillCancellationSummaryReport(SummaryReportDateParam request,
        Expression<Func<Tariffcategory, bool>> tariffCategory)
        {
            List<BillCancellationReportViewModel> results = [];
            foreach (var item in request.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                var query = await (from ttb in _dbContext.BillingHeaders.Where(x => x.FinyearDetailId == request.FinYearDetailId)
                                   join c in _dbContext.Consumers on ttb.ConsumerId equals c.Consumerid
                                   join tc in _dbContext.Tariffcategories.Where(tariffCategory) on ttb.TariffCategoryId equals tc.TariffCategoryId
                                   join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                   join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                   from par in parent.DefaultIfEmpty()
                                   join fy in _dbContext.FinancialYears on ttb.FinyearId equals fy.Id
                                   join fyd in _dbContext.FinancialYearDetails on ttb.FinyearDetailId equals fyd.Id
                                   where c.IsActive && !c.IsDeleted
                                   && tc.IsActive && !tc.IsDeleted
                                   && ttb.BillStatus.ToLower() == BillStatus.Cancelled.ToString().ToLower()
                                   && _adminIds.Contains(ttb.AdminHierarchyId)
                                   group ttb by new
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
                                   select new BillCancellationReportViewModel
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
                                       TotalBillCancelled = g.Select(x => x.BillNo).Distinct().Count()
                                   }).ToListAsync();
                results.AddRange(query);
            }
            int total = results.Count();
            results = _genericUtility.UsePagingSortingInData(results, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            return (results, total);
        }

        public async Task<(List<BillCancellationReportViewModel> list, int total)> BillCancellationSummaryCustomizedReport(SummaryReportDateParam request, Expression<Func<Tariffcategory, bool>> tariffCategory,
        List<DateRange> dateRange)
        {
            List<BillCancellationReportViewModel> results = [];
            foreach (var item in request.AdminHierarchyIds!)
            {
                var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { item });

                foreach (var range in dateRange)
                {
                    var query = await (from ttb in _dbContext.BillingHeaders.Where(x => x.BillDate >= range.Start && x.BillDate <= range.End)
                                       join c in _dbContext.Consumers on ttb.ConsumerId equals c.Consumerid
                                       join tc in _dbContext.Tariffcategories.Where(tariffCategory) on ttb.TariffCategoryId equals tc.TariffCategoryId
                                       join chi in _dbContext.Adminhierarchies on item equals chi.Adminhierarchyid
                                       join par in _dbContext.Adminhierarchies on chi.Adminhierarchyparentid equals par.Adminhierarchyid into parent
                                       from par in parent.DefaultIfEmpty()

                                       where c.IsActive && !c.IsDeleted
                                       && tc.IsActive && !tc.IsDeleted
                                       && ttb.BillStatus.ToLower() == BillStatus.Cancelled.ToString().ToLower()
                                       && _adminIds.Contains(ttb.AdminHierarchyId)
                                       group ttb by new
                                       {
                                           ParentAdminHierarchyId = par.Adminhierarchyid,
                                           AdminHierarchyId = chi.Adminhierarchyid,
                                           ParentAdminHierarchy = par.Adminhierarchysyscode,
                                           AdminHierarchy = chi.Adminhierarchysyscode,
                                           tc.TariffCategoryShortDesc,
                                           tc.TariffCategoryId
                                       } into g
                                       select new BillCancellationReportViewModel
                                       {
                                           FromDate = range.StartDisplay,
                                           ToDate = range.End,
                                           ParentAdminHierarchyId = g.Key.ParentAdminHierarchyId,
                                           AdminHierarchyId = g.Key.AdminHierarchyId,
                                           ParentAdminHierarchy = g.Key.ParentAdminHierarchy,
                                           AdminHierarchy = g.Key.AdminHierarchy,
                                           TariffCategoryId = g.Key.TariffCategoryId,
                                           TariffCategory = g.Key.TariffCategoryShortDesc,
                                           TotalBillCancelled = g.Select(x => x.BillNo).Distinct().Count()
                                       }).ToListAsync();
                    results.AddRange(query);
                }
            }

            int total = results.Count();
            results = _genericUtility.UsePagingSortingInData(results, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            return (results, total);
        }

        public async Task<(List<BillCancellationDetailReportViewModel> list, int total)> BillCancellationDetailedReport(DetailReportDateParam request, Expression<Func<BillingHeader, bool>> fromandToDatePredicate)
        {
            var _adminIds = await _adminHierarchyRepository.GetLowestNodeIdsForParentsAsync(new List<int> { request.AdminHierarchyId });

            var query = (from ttb in _dbContext.BillingHeaders.Where(fromandToDatePredicate)
                         join c in _dbContext.Consumers on ttb.ConsumerId equals c.Consumerid
                         join p in _dbContext.Persons on c.PersonId equals p.PersonId
                         join csi in _dbContext.ConsumerSupplyInfos on c.Consumerid equals csi.ConsumerId
                         join cts in _dbContext.Consumertariffcategorysupplytypes on c.Consumerid equals cts.Consumerid
                         where c.IsActive && !c.IsDeleted
                         && ttb.BillStatus.ToLower() == BillStatus.Cancelled.ToString().ToLower()
                         && _adminIds.Contains(ttb.AdminHierarchyId)
                         && cts.Tariffcategoryid == request.TariffCategoryId
                         select new BillCancellationDetailReportViewModel
                         {
                             ConsumerNo = c.ConsumerNo,
                             ConsumerName = c.Fullname,
                             Address = p.FullAddress,
                             MeterId = c.Meterid,
                             BillCancellationDate = ttb.BillCancellationDate,
                             BillDate = ttb.BillDate,
                             FinalReading = c.Initialmeterunits,
                             UnitConsumed = ttb.TotalConsumtionUnit,
                             BillAmount = ttb.TotalBillAmount,
                             CancelReason = ttb.CancelReason
                         });
            int total = await query.CountAsync();
            query = _genericUtility.UsePagingSortingInData(query, request.PageNo, request.PageSize, request.OrderByColumn, request.OrderBy);
            var results = await query.ToListAsync();

            return (results, total);
        }
    }
}
