using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class RebateMasterRepository : Repository<RebateMaster>, IRebateMasterRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public RebateMasterRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<RebateMasterViewModel> GetRebateMasterId(long id)
        {
            if (id > 0)
            {
                var rebatemaster = await (from r in _dbContext.RebateMasters
                                          join u in _dbContext.Utilities on r.Utilityid equals u.Utilityid
                                          where r.IsDeleted == false && r.IsActive == true
                                          && r.RebateMasterId == id
                                          select new RebateMasterViewModel()
                                          {
                                              RebateMasterId = r.RebateMasterId,
                                              RebateMasterAltId = r.RebateMasterAltId,
                                              RebateMasterSysCode = r.RebateMasterSysCode,
                                              RebateMasterShortDesc = r.RebateMasterShortDesc,
                                              RebateMasterLongDesc = r.RebateMasterLongDesc,
                                              RebateType = r.RebateType,
                                              RebateBasedOn = r.RebateBasedOn,
                                              RebateValueType = r.RebateValueType,
                                              RebateCalculationType = r.RebateCalculationType,
                                              PaymentMethodType = r.PaymentMethodType,
                                              RebateValue = r.RebateValue,
                                              RebateConditionValue = r.RebateConditionValue,
                                              Serviceid = r.Serviceid,
                                              Utilityid = r.Utilityid,
                                              UtilityDesc = u.Utilitysyscode.ToUpper()
                                          }).FirstOrDefaultAsync();

                if (rebatemaster != null)
                {
                    var rebatemasterDetail = (from rdetail in _dbContext.RebateSlabs
                                              where rdetail.RebateId == id && rdetail.IsDeleted == false
                                              && rdetail.IsActive == true
                                              select new RebateSlabViewModel()
                                              {
                                                  RebateSlabId = rdetail.RebateSlabId,
                                                  RebateId = rdetail.RebateId,
                                                  SlabCode = rdetail.SlabCode,
                                                  SlabName = rdetail.SlabName,
                                                  SlabFrom = rdetail.SlabFrom,
                                                  SlabUpTo = rdetail.SlabUpTo,
                                                  SlabValue = rdetail.SlabValue,
                                                  SlabCalculationType = rdetail.SlabCalculationType,
                                              }).ToList();

                    if (rebatemasterDetail != null)
                    {
                        rebatemaster.RebateSlabDetailViewModel = new List<RebateSlabViewModel>();
                        rebatemaster.RebateSlabDetailViewModel.AddRange(rebatemasterDetail);
                    }
                }
                return rebatemaster;
            }
            else
                return null;
        }

        public async Task<IList<RebateMasterViewModel>> GetAllRebateMaster(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                List<RebateMasterViewModel> lstrebatemaster = await (from r in _dbContext.RebateMasters
                                                                     join u in _dbContext.Utilities on r.Utilityid equals u.Utilityid
                                                                     join lk1 in _dbContext.Lookups on r.RebateType equals lk1.Id
                                                                     join lk2 in _dbContext.Lookups on r.RebateBasedOn equals lk2.Id
                                                                     join lk3 in _dbContext.Lookups on r.RebateValueType equals lk3.Id
                                                                     join lk4 in _dbContext.Lookups on r.RebateCalculationType equals lk4.Id
                                                                     join lk5 in _dbContext.Lookups on r.PaymentMethodType equals lk5.Id into lk5Group
                                                                     from lk5 in lk5Group.DefaultIfEmpty() // Left join
                                                                     where r.IsDeleted == false && r.IsActive == true
                                                                     orderby r.RebateMasterId descending
                                                                     select new RebateMasterViewModel()
                                                                     {
                                                                         RebateMasterId = r.RebateMasterId,
                                                                         RebateMasterAltId = r.RebateMasterAltId,
                                                                         RebateMasterSysCode = r.RebateMasterSysCode,
                                                                         RebateMasterShortDesc = r.RebateMasterShortDesc,
                                                                         RebateMasterLongDesc = r.RebateMasterLongDesc,
                                                                         RebateType = r.RebateType,
                                                                         RebateTypeDesc = lk1.Longdescription,
                                                                         RebateBasedOn = r.RebateBasedOn,
                                                                         RebateBasedOnDesc = lk2.Longdescription,
                                                                         RebateValueType = r.RebateValueType,
                                                                         RebateValueTypeDesc = lk3.Longdescription,
                                                                         RebateCalculationType = r.RebateCalculationType,
                                                                         RebateCalculationTypeDesc = lk4.Longdescription,
                                                                         PaymentMethodType = r.PaymentMethodType,
                                                                         PaymentMethodTypeDesc = lk5 != null ? lk5.Longdescription : null, // Handle null case
                                                                         RebateValue = r.RebateValue,
                                                                         Serviceid = r.Serviceid,
                                                                         Utilityid = r.Utilityid,
                                                                         UtilityDesc = u.Utilitysyscode.ToUpper()
                                                                     }).ToListAsync();

                if (lstrebatemaster != null && lstrebatemaster.Count > 0)
                {

                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        lstrebatemaster = _genericMethodUtility.FilterListData(lstrebatemaster, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }

                    int totPage = lstrebatemaster.Count();

                    lstrebatemaster = _genericMethodUtility.UsePagingSortingInData(lstrebatemaster, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    lstrebatemaster.ForEach(t => { t.TotalRowNo = totPage; });

                    foreach (RebateMasterViewModel item in lstrebatemaster)
                    {
                        var rebatedetail = (from rdetail in _dbContext.RebateSlabs
                                            where rdetail.IsDeleted == false
                                            && rdetail.IsActive == true && rdetail.RebateId == item.RebateMasterId
                                            select new RebateSlabViewModel()
                                            {
                                                RebateSlabId = rdetail.RebateSlabId,
                                                RebateId = rdetail.RebateId,
                                                SlabCode = rdetail.SlabCode,
                                                SlabName = rdetail.SlabName,
                                                SlabFrom = rdetail.SlabFrom,
                                                SlabUpTo = rdetail.SlabUpTo,
                                                SlabValue = rdetail.SlabValue,
                                                SlabCalculationType = rdetail.SlabCalculationType
                                            }).ToList();
                        if (rebatedetail != null && rebatedetail.Count > 0)
                        {
                            item.RebateSlabDetailViewModel = new List<RebateSlabViewModel>();
                            item.RebateSlabDetailViewModel.AddRange(rebatedetail);
                        }
                    }
                }
                return lstrebatemaster;
            }
            else
                return null;
        }

        public async Task<IList<RebateMasterViewModel>> GetRebateByBasedOnId(int basedOnId)
        {
            List<RebateMasterViewModel> lstrebatemaster = await (from r in _dbContext.RebateMasters
                                                                 where r.IsDeleted == false && r.IsActive == true
                                                                    && r.RebateBasedOn == basedOnId
                                                                 orderby r.RebateMasterId
                                                                 select new RebateMasterViewModel()
                                                                 {
                                                                     RebateMasterId = r.RebateMasterId,
                                                                     RebateMasterAltId = r.RebateMasterAltId,
                                                                     RebateMasterSysCode = r.RebateMasterSysCode,
                                                                     RebateMasterShortDesc = r.RebateMasterShortDesc,
                                                                     RebateMasterLongDesc = r.RebateMasterLongDesc,
                                                                     RebateType = r.RebateType,
                                                                     RebateBasedOn = r.RebateBasedOn,
                                                                     RebateValueType = r.RebateValueType,
                                                                     RebateCalculationType = r.RebateCalculationType,
                                                                     PaymentMethodType = r.PaymentMethodType,
                                                                     RebateValue = r.RebateValue

                                                                 }).ToListAsync();
            return lstrebatemaster;
        }

        public async Task<int> CheckRebateMasterCodeExistance(long lngRebateMasterId, string RebateSysCode)
        {
            if (lngRebateMasterId > 0)
            {
                return await _dbContext.RebateMasters.Where(s => s.RebateMasterSysCode == RebateSysCode && s.RebateMasterId != lngRebateMasterId && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
            else
            {
                return await _dbContext.RebateMasters.Where(s => s.RebateMasterSysCode == RebateSysCode && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
        }

        public async Task<int> CheckRebateSlabCodeExistance(long lngRebateMasterId, string RebateSlabCode)
        {
            int count = 0;
            if (lngRebateMasterId > 0)
            {
                count = await _dbContext.RebateSlabs.Where(s => s.SlabCode == RebateSlabCode && s.RebateId == lngRebateMasterId && s.IsActive == true && s.IsDeleted == false).CountAsync();

            }
            return count;
        }

        public async Task<RebateSlabViewModel> GetRebateSlabBySlabId(long RebateSlabId, long RebateMasterId)
        {
            var rebateSlab = await (from rs in _dbContext.RebateSlabs
                                    where rs.IsDeleted == false && rs.IsActive == true
                                    && rs.RebateSlabId == RebateSlabId && rs.RebateId == RebateMasterId
                                    select new RebateSlabViewModel()
                                    {
                                        RebateSlabId = rs.RebateSlabId,
                                        RebateId = rs.RebateId,
                                        SlabCode = rs.SlabCode,
                                        SlabName = rs.SlabName,
                                        SlabValue = rs.SlabValue,
                                        SlabFrom = rs.SlabFrom,
                                        SlabUpTo = rs.SlabUpTo,
                                        SlabCalculationType = rs.SlabCalculationType
                                    }).FirstOrDefaultAsync();
            return rebateSlab;
        }

        public async Task<bool> IsUsedForBilling(long rebateId)
        {
            bool isBillingDetail = await _dbContext.BillingDetails.AnyAsync(x => x.ComponentRebateId == rebateId);
            bool isBillingRebateDetail = await _dbContext.BillingRebateDetails.AnyAsync(x => x.RebateId == rebateId);
            return isBillingDetail || isBillingRebateDetail;
        }

        public async Task<RebateMaster?> GetRebateByIdWithSlabs(long id)
        {
            return await _dbContext.RebateMasters
                .Include(rm => rm.RebateSlabs.Where(rs => rs.IsActive && !rs.IsDeleted))
                .FirstOrDefaultAsync(rm => rm.RebateMasterId == id && rm.IsActive && !rm.IsDeleted);
        }
    }
}
