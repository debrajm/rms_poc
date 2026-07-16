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
    public class BillingGroupMappingRepository : Repository<BillingGroupMapping>, IBillingGroupMappingRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public BillingGroupMappingRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public async Task<IList<BillingGroupMappingViewModel>> GetAllBillingGroupMapping(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var billingMappingGroupViewModels = await (from bgm in _dbContext.BillingGroupMappings
                                                           join bg in _dbContext.Billinggroups on bgm.Billinggroupid equals bg.Billinggroupid
                                                           join ah in _dbContext.Adminhierarchies on bgm.Adminhierarchyid equals ah.Adminhierarchyid
                                                           join hn in _dbContext.Hierarchynomenclatures on ah.Hierarchynomenclatureid equals hn.Hierarchynomenclatureid
                                                           join ah1 in _dbContext.Adminhierarchies on bgm.ParentAdminhierarchyid equals ah1.Adminhierarchyid
                                                           join hn1 in _dbContext.Hierarchynomenclatures on ah1.Hierarchynomenclatureid equals hn1.Hierarchynomenclatureid
                                                           join ah2 in _dbContext.Adminhierarchies on ah1.Adminhierarchyparentid equals ah2.Adminhierarchyid
                                                           join hn2 in _dbContext.Hierarchynomenclatures on ah2.Hierarchynomenclatureid equals hn2.Hierarchynomenclatureid
                                                           join st in _dbContext.Supplytypes on bgm.Supplytypeid equals st.Supplytypeid into bgMapGroup
                                                           from st in bgMapGroup.DefaultIfEmpty()
                                                           where bgm.IsActive == true && bgm.IsDeleted == false
                                                           orderby bgm.Billinggroupmappingid descending
                                                           select new BillingGroupMappingViewModel()
                                                           {
                                                               Billinggroupmappingid = bgm.Billinggroupmappingid,
                                                               Billinggroupid = bg.Billinggroupid,
                                                               BillinggroupType = bg.Billinggroupsyscode,
                                                               Adminhierarchyid = bgm.Adminhierarchyid,
                                                               AdminHierarchyType = ah.Adminhierarchysyscode,
                                                               ParentAdminhierarchyid = bgm.ParentAdminhierarchyid,
                                                               ParentAdminHierarchyType = ah1.Adminhierarchysyscode,
                                                               Supplytypeid = bgm.Supplytypeid,
                                                               Supplytypesyscode = st != null ? st.Supplytypesyscode : "",
                                                               TopParentAdminHierarchyId = ah2.Adminhierarchyid,
                                                               TopParentAdminHierarchyType = hn2 != null ? ah2.Adminhierarchysyscode : "",
                                                               AdminHierarchyCaption = hn.Hierarchynomenclaturelongdesc,
                                                               ParentAdminHierarchyCaption = hn1.Hierarchynomenclaturelongdesc,
                                                               TopParentAdminHierarchyCaption = hn2.Hierarchynomenclaturelongdesc
                                                           }).ToListAsync();

                if (billingMappingGroupViewModels != null && billingMappingGroupViewModels.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        billingMappingGroupViewModels = _genericUtility.FilterListData(billingMappingGroupViewModels, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }

                    int totPage = billingMappingGroupViewModels.Count();

                    billingMappingGroupViewModels = _genericUtility.UsePagingSortingInData(billingMappingGroupViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    billingMappingGroupViewModels.ForEach(t => { t.TotalRowNo = totPage; });
                }
                return billingMappingGroupViewModels;
            }
            else
                return null;
        }

        public async Task<BillingGroupMappingViewModel> GetBillingGroupById(int id)
        {
            var billingMappingGroupViewModels = (from bgm in _dbContext.BillingGroupMappings
                                                 join bg in _dbContext.Billinggroups on bgm.Billinggroupid equals bg.Billinggroupid
                                                 join ah in _dbContext.Adminhierarchies on bgm.Adminhierarchyid equals ah.Adminhierarchyid
                                                 join hn in _dbContext.Hierarchynomenclatures on ah.Hierarchynomenclatureid equals hn.Hierarchynomenclatureid
                                                 join ah1 in _dbContext.Adminhierarchies on bgm.ParentAdminhierarchyid equals ah1.Adminhierarchyid
                                                 join hn1 in _dbContext.Hierarchynomenclatures on ah1.Hierarchynomenclatureid equals hn1.Hierarchynomenclatureid
                                                 join ah2 in _dbContext.Adminhierarchies on ah1.Adminhierarchyparentid equals ah2.Adminhierarchyid
                                                 join hn2 in _dbContext.Hierarchynomenclatures on ah2.Hierarchynomenclatureid equals hn2.Hierarchynomenclatureid
                                                 join st in _dbContext.Supplytypes on bgm.Supplytypeid equals st.Supplytypeid into bgMapGroup
                                                 from st in bgMapGroup.DefaultIfEmpty()
                                                 where bgm.Billinggroupmappingid == id && bgm.IsActive == true && bgm.IsDeleted == false
                                                 orderby bgm.Billinggroupmappingid
                                                 select new BillingGroupMappingViewModel()
                                                 {
                                                     Billinggroupmappingid = bgm.Billinggroupmappingid,
                                                     Billinggroupid = bg.Billinggroupid,
                                                     BillinggroupType = bg.Billinggroupsyscode,
                                                     Adminhierarchyid = bgm.Adminhierarchyid,
                                                     AdminHierarchyType = ah.Adminhierarchysyscode,
                                                     ParentAdminhierarchyid = bgm.ParentAdminhierarchyid,
                                                     ParentAdminHierarchyType = ah1.Adminhierarchysyscode,
                                                     Supplytypeid = bgm.Supplytypeid,
                                                     Supplytypesyscode = st != null ? st.Supplytypesyscode : "",
                                                     TopParentAdminHierarchyId = ah2.Adminhierarchyid,
                                                     TopParentAdminHierarchyType = hn2 != null ? ah2.Adminhierarchysyscode : "",
                                                     AdminHierarchyCaption = hn.Hierarchynomenclaturelongdesc,
                                                     ParentAdminHierarchyCaption = hn1.Hierarchynomenclaturelongdesc,
                                                     TopParentAdminHierarchyCaption = hn2.Hierarchynomenclaturelongdesc
                                                 }).FirstOrDefault();

            return billingMappingGroupViewModels;
        }

        public async Task<int> CheckBillingGroupMappingExists(long billingGroupId, int adminHierarchyID, int parentAdminID, int billGroupMappingId, int? supplytypeid)
        {
            int count = 0;
            if (billingGroupId > 0)
            {
                count = await _dbContext.BillingGroupMappings.Where(s => s.Billinggroupid == billingGroupId && s.Adminhierarchyid == adminHierarchyID
                               && s.ParentAdminhierarchyid == parentAdminID && s.Supplytypeid == supplytypeid && s.Billinggroupmappingid != billGroupMappingId && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
            return count;
        }

        /// <summary>
        /// Method for getting billing group mapping by admin hierarchy id
        /// </summary>
        /// <param name="adminHierarchyId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<IList<BillingGroupMappingViewModel>> GetBillingGroupMappingByAdminHierarchyId(int adminHierarchyId)
        {
            var data = await (from bgm in _dbContext.BillingGroupMappings
                              join bg in _dbContext.Billinggroups on bgm.Billinggroupid equals bg.Billinggroupid
                              where bgm.Adminhierarchyid == adminHierarchyId && bgm.IsActive == true && bgm.IsDeleted == false
                              group new { bgm, bg } by bg.Billinggroupid into grp
                              select new BillingGroupMappingViewModel()
                              {
                                  Billinggroupid = grp.Key,
                                  BillinggroupType = grp.Select(x => x.bg.Billinggroupsyscode).FirstOrDefault(),
                                  BillGroupDesciption = grp.Select(x => x.bg.Billinggrouplongdesc).FirstOrDefault(),
                                  Adminhierarchyid = grp.Select(x => x.bgm.Adminhierarchyid).FirstOrDefault(),
                                  ParentAdminhierarchyid = grp.Select(x => x.bgm.ParentAdminhierarchyid).FirstOrDefault(),
                                  Supplytypeid = grp.Select(x => x.bgm.Supplytypeid).FirstOrDefault()
                              }).ToListAsync();
            return data;
        }
        public async Task<List<BillingGroupMappingInfoViewModel>> GetBillingGroupMappingByBillingGroupId(int billingGroupId)
        {
            var data = await (from bgm in _dbContext.BillingGroupMappings.AsNoTracking()
                              join bg in _dbContext.Billinggroups.AsNoTracking() 
                                   on bgm.Billinggroupid equals bg.Billinggroupid
                              join ah in _dbContext.Adminhierarchies.AsNoTracking() 
                                   on bgm.Adminhierarchyid equals ah.Adminhierarchyid
                              join st in _dbContext.Supplytypes.AsNoTracking() 
                                   on bgm.Supplytypeid equals st.Supplytypeid into stJoin
                              from st in stJoin.DefaultIfEmpty() // LEFT JOIN
                              where bgm.Billinggroupid == billingGroupId 
                                    && bgm.IsActive == true 
                                    && bgm.IsDeleted == false
                              select new BillingGroupMappingInfoViewModel
                              {
                                  Billinggroupid = bg.Billinggroupid,
                                  BillinggroupSyscode = bg.Billinggroupsyscode,
                                  Adminhierarchyid = bgm.Adminhierarchyid,
                                  AdminHierarchySyscode = ah.Adminhierarchysyscode,
                                  Supplytypeid = bgm.Supplytypeid,
                                  Supplytypesyscode = st != null ? st.Supplytypesyscode : ""
                              }).ToListAsync();

            return data;
        }
    }
}
