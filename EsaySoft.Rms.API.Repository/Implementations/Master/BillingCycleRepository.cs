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
    public class BillingCycleRepository : Repository<Billingcycle>, IBillingCycleRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public BillingCycleRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public BillingCycleVM GetBillingCycleById(long billingCycleId)
        {
            var billingCycleViewModels = (from bc in _dbContext.Billingcycles

                                          where bc.Billingcycleid == billingCycleId
                                          select new BillingCycleVM()
                                          {
                                              Billingcycleid = bc.Billingcycleid,
                                              Billingcyclealtid = bc.Billingcyclealtid,
                                              Billingcyclesyscode = bc.Billingcyclesyscode,
                                              Billingcycleshortdesc = bc.Billingcycleshortdesc,
                                              Billingcyclelongdesc = bc.Billingcyclelongdesc,
                                              Billingcycleinterval = bc.Billingcycleinterval,
                                              Billingcycletimes = bc.Billingcycletimes,
                                              IsActive = bc.IsActive,
                                              CreatedOn = (DateTime)bc.CreatedOn,
                                              Createdby = bc.Createdby,
                                              UpdatedOn = (DateTime)bc.UpdatedOn,
                                              Updatedby = bc.Updatedby != null ? bc.Updatedby : null,
                                              IsDeleted = bc.IsDeleted
                                          }).FirstOrDefault();

            return billingCycleViewModels;
        }

        public async Task<IList<BillingCycleVM>> GetAllBillingCycles(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var billingCycleViewModels = await (from bc in _dbContext.Billingcycles
                                                    where bc.IsActive == true && bc.IsDeleted == false
                                                    orderby bc.Billingcycleid descending
                                                    select new BillingCycleVM()
                                                    {
                                                        Billingcycleid = bc.Billingcycleid,
                                                        Billingcyclealtid = bc.Billingcyclealtid,
                                                        Billingcyclesyscode = bc.Billingcyclesyscode,
                                                        Billingcycleshortdesc = bc.Billingcycleshortdesc,
                                                        Billingcyclelongdesc = bc.Billingcyclelongdesc,
                                                        Billingcycleinterval = bc.Billingcycleinterval,
                                                        Billingcycletimes = bc.Billingcycletimes,
                                                        IsActive = bc.IsActive,
                                                        CreatedOn = (DateTime)bc.CreatedOn,
                                                        Createdby = bc.Createdby,
                                                        UpdatedOn = (DateTime)bc.UpdatedOn,
                                                        Updatedby = bc.Updatedby != null ? bc.Updatedby : null,
                                                        IsDeleted = bc.IsDeleted,
                                                        CreatedbyName = bc.Createdby,
                                                        UpdatedbyName = bc.Updatedby
                                                    }).ToListAsync();

                if (billingCycleViewModels != null && billingCycleViewModels.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        billingCycleViewModels = _genericUtility.FilterListData(billingCycleViewModels, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    totalnoRowCnt = billingCycleViewModels.Count;
                    billingCycleViewModels = _genericUtility.UsePagingSortingInData(billingCycleViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    billingCycleViewModels.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
                }
                return billingCycleViewModels;

            }
            else
                return null;
        }

        public async Task<int> CheckBillingCycleSysCodeExistance(long billingCycleId, string billingCode)
        {
            if (billingCycleId > 0)
            {
                return await _dbContext.Billingcycles.Where(s => s.Billingcyclesyscode == billingCode && s.Billingcycleid != billingCycleId && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
            else
            {
                return await _dbContext.Billingcycles.Where(s => s.Billingcyclesyscode == billingCode && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }

        }

        public async Task<int?> GetIdByCodeAsync(string code)
        {
            code = code.Trim().ToLower();
            return await _dbContext.Billingcycles
                .Where(ah =>
                    ah.IsActive &&
                    !ah.IsDeleted &&
                    ah.Billingcyclesyscode != null &&
                    ah.Billingcyclesyscode.ToLower() == code)
                .Select(ah => (int?)ah.Billingcycleid)
                .FirstOrDefaultAsync();
        }
    }
}
