using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class BillingGroupRepository : Repository<Billinggroup>, IBillingGroupRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public BillingGroupRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public async Task<List<BillingGroupViewModel>> GetAllBillingGroup(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;

            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var billingGroupVM = await (from s in _dbContext.Billinggroups
                                            where s.IsDeleted == false && s.IsActive == true
                                            orderby s.Billinggroupid descending
                                            select new BillingGroupViewModel()
                                            {
                                                Billinggroupid = s.Billinggroupid,
                                                Billinggroupaltid = s.Billinggroupaltid,
                                                Billinggroupsyscode = s.Billinggroupsyscode,
                                                Billinggroupshortdesc = s.Billinggroupshortdesc,
                                                Billinggrouplongdesc = s.Billinggrouplongdesc,
                                                IsActive = s.IsActive,
                                                CreatedOn = s.CreatedOn,
                                                Createdby = s.Createdby,
                                                UpdatedOn = s.UpdatedOn,
                                                Updatedby = s.Updatedby,
                                                IsDeleted = s.IsDeleted,
                                                CreatedbyName = s.Createdby,
                                                UpdatedbyName = s.Updatedby
                                            }).ToListAsync();

                if (billingGroupVM != null && billingGroupVM.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        billingGroupVM = _genericUtility.FilterListData(billingGroupVM, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    totalnoRowCnt = billingGroupVM.Count;
                    billingGroupVM = _genericUtility.UsePagingSortingInData(billingGroupVM, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    billingGroupVM.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
                }
                return billingGroupVM;
            }
            else
                return null;
        }

        public async Task<BillingGroupViewModel> GetBillingGroupById(int id)
        {
            return await _dbContext.Billinggroups.Where(x => !x.IsDeleted).AsNoTracking().Select(s => new BillingGroupViewModel
            {
                Billinggroupid = s.Billinggroupid,
                Billinggroupaltid = s.Billinggroupaltid,
                Billinggroupsyscode = s.Billinggroupsyscode,
                Billinggroupshortdesc = s.Billinggroupshortdesc,
                Billinggrouplongdesc = s.Billinggrouplongdesc,
                IsActive = s.IsActive,
                CreatedOn = s.CreatedOn,
                Createdby = s.Createdby,
                UpdatedOn = s.UpdatedOn,
                Updatedby = s.Updatedby,
                IsDeleted = s.IsDeleted,
                Serviceid = s.Serviceid
            }).FirstOrDefaultAsync(x => x.Billinggroupid == id);
        }

        public async Task<long?> GetBillingGroupId(string billingGrpName)
        {
            if (string.IsNullOrWhiteSpace(billingGrpName))
                return null;

            var normalizedName = billingGrpName.Trim().ToLower();

            return await _dbContext.Billinggroups
                .Where(x =>
                    !x.IsDeleted &&
                    x.Billinggroupsyscode != null &&
                    x.Billinggroupsyscode.ToLower() == normalizedName)
                .Select(x => (long?)x.Billinggroupid)
                .FirstOrDefaultAsync();
        }

        public async Task<List<BillingCycleViewModel>> GetAllBillingCycle()
        {
            return await _dbContext.Billingcycles.Where(x => !x.IsDeleted).OrderBy(x => x.Billingcycleid).AsNoTracking().Select(s => new BillingCycleViewModel
            {
                Billingcyclealtid = s.Billingcyclealtid,
                Billingcycleid = s.Billingcycleid,
                Billingcyclesyscode = s.Billingcyclesyscode,
                Billingcycleshortdesc = s.Billingcycleshortdesc,
                Billingcyclelongdesc = s.Billingcyclelongdesc,
                Isactive = s.IsActive

            }).ToListAsync();
        }

        public async Task<int> CheckExistingGroupCode(string billingGrpCode, long id)
        {
            if (id > 0)
            {
                return await _dbContext.Billinggroups.Where(x => x.Billinggroupsyscode.ToLower() == billingGrpCode.ToLower() && x.Billinggroupid != id && x.IsActive == true && x.IsDeleted == false).CountAsync();
            }
            else
            {
                return await _dbContext.Billinggroups.Where(x => x.Billinggroupsyscode.ToLower() == billingGrpCode.ToLower() && x.IsActive == true && x.IsDeleted == false).CountAsync();
            }
        }

        public async Task<int> BillingGroupCountInGroupMapping(long billingGroupid)
        {
            if (billingGroupid > 0)
            {
                return await _dbContext.BillingGroupMappings.Where(x => x.Billinggroupid == billingGroupid && x.IsActive == true && x.IsDeleted == false).CountAsync();
            }
            return 0;
        }

        public async Task<List<AllConsumerBillViewModel>> GetAllConsumerBillByBillGroupId(long billGroupId)
        {
            var obj = await (from bh in _dbContext.BillingHeaders
                             where bh.BillingGroupId == billGroupId && bh.IsCancel == false
                             orderby bh.BillNo
                             select new AllConsumerBillViewModel
                             {
                                 Billno = bh.BillNo ?? 0
                             }
                             ).ToListAsync();
            return obj;

        }

    }
}
