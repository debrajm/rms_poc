using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class FinancialYearRepository : Repository<FinancialYear>, IFinancialYearRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public FinancialYearRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public FinancialYearViewModel GetFinancialYearById(long financialYearid)
        {
            if (financialYearid > 0)
            {
                var financialYr = (from fy in _dbContext.FinancialYears
                                   where fy.IsDeleted == false && fy.IsActive == true
                                   && fy.Id == financialYearid
                                   select new FinancialYearViewModel()
                                   {
                                       Id = fy.Id,
                                       Companyid = fy.Companyid,
                                       Serviceid = fy.Serviceid,
                                       Isactive = fy.IsActive,
                                       Finyearcode = fy.Finyearcode,
                                       Createddate = fy.CreatedOn,
                                       Createdby = fy.Createdby,
                                       Updateddate = fy.UpdatedOn,
                                       Updatedby = fy.Updatedby,
                                       Isdelete = fy.IsDeleted,
                                       Finyearname = fy.Finyearname,
                                       Startdate = fy.Startdate,
                                       Enddate = fy.Enddate
                                   }).FirstOrDefault();

                if (financialYr != null)
                {
                    var financialYrDetail = (from fyd in _dbContext.FinancialYearDetails
                                             where fyd.Finyearid == financialYearid && fyd.IsDeleted == false
                                             && fyd.IsActive == true
                                             select new FinancialYearDetailViewModel()
                                             {
                                                 Id = fyd.Id,
                                                 Finyearid = fyd.Finyearid,
                                                 Monthname = fyd.Monthname,
                                                 Monthcode = fyd.Monthcode,
                                                 Startdate = fyd.Startdate,
                                                 Enddate = fyd.Enddate,
                                                 Monthno = fyd.Monthno
                                             }).ToList();

                    if (financialYrDetail != null)
                    {
                        financialYr.financialYearDetailVM = new List<FinancialYearDetailViewModel>();
                        financialYr.financialYearDetailVM.AddRange(financialYrDetail);
                    }
                }
                return financialYr;
            }
            else
                return null;
        }

        public IList<FinancialYearViewModel> GetAllFinancialYear(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                List<FinancialYearViewModel> lstfinancialYrDetail = (from fy in _dbContext.FinancialYears
                                                                     where fy.IsDeleted == false && fy.IsActive == true
                                                                     orderby fy.Id descending
                                                                     select new FinancialYearViewModel()
                                                                     {
                                                                         Id = fy.Id,
                                                                         Companyid = fy.Companyid,
                                                                         Isactive = fy.IsActive,
                                                                         Finyearcode = fy.Finyearcode,
                                                                         Finyearname = fy.Finyearname,
                                                                         Createddate = fy.CreatedOn,
                                                                         Createdby = fy.Createdby,
                                                                         Updateddate = fy.UpdatedOn,
                                                                         Updatedby = fy.Updatedby,
                                                                         Isdelete = fy.IsDeleted,
                                                                         Serviceid = fy.Serviceid,
                                                                         Startdate = fy.Startdate,
                                                                         Enddate = fy.Enddate
                                                                     }).ToList();

                var finyrDetail = lstfinancialYrDetail.OrderBy(o => o.Id).ToList();
                if (finyrDetail.Count > 0)
                {

                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        finyrDetail = _genericMethodUtility.FilterListData(finyrDetail, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }

                    int totPage = finyrDetail.Count();

                    finyrDetail = _genericMethodUtility.UsePagingSortingInData(finyrDetail, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    finyrDetail.ForEach(t => { t.TotalRowNo = totPage; });

                    foreach (FinancialYearViewModel item in finyrDetail)
                    {
                        var financialYrDetail = (from fyd in _dbContext.FinancialYearDetails
                                                 where fyd.Finyearid == item.Id && fyd.IsDeleted == false
                                                 orderby fyd.Id
                                                 select new FinancialYearDetailViewModel()
                                                 {
                                                     Id = fyd.Id,
                                                     Finyearid = fyd.Finyearid,
                                                     Monthname = fyd.Monthname,
                                                     Monthcode = fyd.Monthcode,
                                                     Startdate = fyd.Startdate,
                                                     Enddate = fyd.Enddate,
                                                     Monthno = fyd.Monthno
                                                 }).ToList();

                        if (financialYrDetail != null && financialYrDetail.Count > 0)
                        {
                            item.financialYearDetailVM = new List<FinancialYearDetailViewModel>();
                            item.financialYearDetailVM.AddRange(financialYrDetail);
                        }
                    }
                }
                return finyrDetail;
            }
            else
                return null;
        }

        public async Task<FinancialYear> GetById(int finyearId)
        {
            return await _dbContext.FinancialYears.Where(s => s.IsActive == true && s.IsDeleted == false && s.Id == finyearId)
                                            .FirstOrDefaultAsync();
        }

        public IList<FinancialYearViewModel> GetAllFinancialYearByBillingGroup(long billinggroupid)
        {
            List<FinancialYearViewModel> lstfinancialYrDetail = (from fy in _dbContext.FinancialYears
                                                                 join t in _dbContext.BillingHeaders on fy.Id equals t.FinyearId
                                                                 where t.BillingGroupId == billinggroupid && t.IsCancel == false && fy.IsDeleted == false && fy.IsActive == true
                                                                 orderby fy.Id descending
                                                                 select new FinancialYearViewModel()
                                                                 {
                                                                     Id = fy.Id,
                                                                     Companyid = fy.Companyid,
                                                                     Isactive = fy.IsActive,
                                                                     Finyearcode = fy.Finyearcode,
                                                                     Finyearname = fy.Finyearname,
                                                                     Createddate = fy.CreatedOn,
                                                                     Createdby = fy.Createdby,
                                                                     Updateddate = fy.UpdatedOn,
                                                                     Updatedby = fy.Updatedby,
                                                                     Isdelete = fy.IsDeleted,
                                                                     Serviceid = fy.Serviceid,
                                                                     Startdate = fy.Startdate,
                                                                     Enddate = fy.Enddate
                                                                 }).Distinct().ToList();

            var finyrDetail = lstfinancialYrDetail.OrderBy(o => o.Id).ToList();
            if (finyrDetail.Count > 0)
            {
                foreach (FinancialYearViewModel item in finyrDetail)
                {
                    var financialYrDetail = (from fyd in _dbContext.FinancialYearDetails
                                             where fyd.Finyearid == item.Id && fyd.IsDeleted == false
                                             orderby fyd.Id
                                             select new FinancialYearDetailViewModel()
                                             {
                                                 Id = fyd.Id,
                                                 Finyearid = fyd.Finyearid,
                                                 Monthname = fyd.Monthname,
                                                 Monthcode = fyd.Monthcode,
                                                 Startdate = fyd.Startdate,
                                                 Enddate = fyd.Enddate,
                                                 Monthno = fyd.Monthno
                                             }).ToList();

                    if (financialYrDetail != null && financialYrDetail.Count > 0)
                    {
                        item.financialYearDetailVM = new List<FinancialYearDetailViewModel>();
                        item.financialYearDetailVM.AddRange(financialYrDetail);
                    }
                }
            }
            return finyrDetail;
        }

        public async Task<FinancialYearDetailViewModel?> GetFinancialYearDetailById(int financialYearDetailId)
        {
            var financialYrDetail = await (from fyd in _dbContext.FinancialYearDetails
                                           where fyd.IsDeleted == false && fyd.IsActive == true
                                           && fyd.Id == financialYearDetailId
                                           select new FinancialYearDetailViewModel()
                                           {
                                               Id = fyd.Id,
                                               Finyearid = fyd.Finyearid,
                                               Monthname = fyd.Monthname,
                                               Monthcode = fyd.Monthcode,
                                               Startdate = fyd.Startdate,
                                               Enddate = fyd.Enddate,
                                               Monthno = fyd.Monthno
                                           }).FirstOrDefaultAsync();
            return financialYrDetail;
        }

        public async Task<IList<FinancialYearDetail>> GetFinancialYearDetails()
        {
            return await _dbContext.FinancialYearDetails.OrderBy(s => s.Startdate).ToListAsync();
        }

        /// <summary>
        /// Method for update financial year month status
        /// </summary>
        /// <param name="finyearMonthId"></param>
        /// <param name="isProcessed"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> UpdateFinyearMonthStatus(List<int> finyearMonthIds, bool isProcessed)
        {
           if (finyearMonthIds != null && finyearMonthIds.Count > 0)
            {
                var _months = await _dbContext.FinancialYearDetails.Where(f => finyearMonthIds.Contains(f.Id)).ToListAsync();
                if (_months != null && _months.Count > 0)
                {
                    foreach (var month in _months)
                    {
                        month.IsProcessed = isProcessed;
                        _dbContext.FinancialYearDetails.Update(month);
                    }
                    await _dbContext.SaveChangesAsync();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Method for update financial year status
        /// </summary>
        /// <param name="serviceDate"></param>
        /// <param name="isProcessed"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> UpdateFinyearStatus(DateTime serviceDate, bool isProcessed)
        {
            var _months = await _dbContext.FinancialYearDetails.Where(f => f.Startdate >= serviceDate).ToListAsync();
            if (_months != null && _months.Count > 0)
            {
                foreach (var month in _months)
                {
                    month.IsProcessed = isProcessed;
                    _dbContext.FinancialYearDetails.Update(month);
                }
                await _dbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Method for return last month details
        /// </summary>
        /// <param name="finyeardetailId"></param>
        /// <param name="lastMonthCount"></param>
        /// <returns></returns>
        public async Task<List<FinancialYearDetail>> GetLastMonthDetails(int finyeardetailId, int lastMonthCount)
        {
            var _monthStartDate = await _dbContext.FinancialYearDetails
                                        .Where(f => f.Id == finyeardetailId && f.IsActive == true && f.IsDeleted == false)
                                        .Select(f => f.Startdate)
                                        .FirstOrDefaultAsync();

            var lastMonths = await _dbContext.FinancialYearDetails
                                    .Where(f => f.Startdate <= _monthStartDate && f.IsActive == true && f.IsDeleted == false)
                                    .OrderByDescending(f => f.Startdate)
                                    .Take(lastMonthCount)
                                    .ToListAsync();
            return lastMonths;
        }

        /// <summary>
        /// Get financial year info by year id and month id
        /// </summary>
        /// <param name="yearId"></param>
        /// <param name="monthId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<FinancialYearDetailViewModel?> GetFinancialYearinfo(int yearId, int monthId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.FinancialYearDetails
                        .Where(f => f.Finyearid == yearId && f.Id == monthId)
                        .Join(_dbContext.FinancialYears,
                              a => a.Finyearid,
                              b => b.Id,
                              (a, b) => new FinancialYearDetailViewModel
                              {
                                  Monthname = a.Monthname,
                                  Startdate = a.Startdate,
                                  Enddate = a.Enddate,
                                  Finyearname = b.Finyearname
                              })
                        .AsNoTracking()
                        .FirstOrDefaultAsync(cancellationToken);
        }

        /// <summary>
        /// Method for get current financial year info
        /// </summary>
        /// <returns></returns>
        public async Task<FinancialYear> GetFinyearInfoByDate(DateTime date)
        {
            var _currentDate = date;
            return await _dbContext.FinancialYears
                        .Where(f => f.Startdate <= _currentDate && f.Enddate >= _currentDate && f.IsActive == true && f.IsDeleted == false)
                        .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Method for get current financial year month info
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<FinancialYearDetail> GetFinyearDetailByDate(DateTime date)
        {
            var _currentDate = date;
            return await _dbContext.FinancialYearDetails
                            .Where(f => f.Startdate <= _currentDate && f.Enddate >= _currentDate && f.IsActive == true && f.IsDeleted == false)
                            .FirstOrDefaultAsync();
        }
    }
}