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
    public class HierarchyNomenclatureRepository : Repository<Hierarchynomenclature>, IHierarchyNomenclatureRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public HierarchyNomenclatureRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public HierarchyNomenclatureViewModel GetHierarchyNomenclatureById(int hierarchyNomenclatureId)
        {
            var parentName = (from hn in _dbContext.Hierarchynomenclatures
                              where _dbContext.Hierarchynomenclatures
                              .Where(hn1 => hn1.Hierarchynomenclatureid == hierarchyNomenclatureId)
                              .Select(hn1 => hn1.Hierarchynomenclatureparentid)
                              .Contains(hn.Hierarchynomenclatureid)
                              select hn.Hierarchynomenclaturesyscode).FirstOrDefault();


            var hierarchyNomenclatureViewModels = (from hn in _dbContext.Hierarchynomenclatures
                                                   join hn1 in _dbContext.Hierarchynomenclatures
                                                   on hn.Hierarchynomenclatureid equals hn1.Hierarchynomenclatureparentid into hnGroup
                                                   from hn1 in hnGroup.DefaultIfEmpty()
                                                   join lk in _dbContext.Lookups on hn.Hierarchynomenclaturelookupid equals lk.Id
                                                   where hn.IsActive == true && hn.IsDeleted == false && hn.Hierarchynomenclatureid == hierarchyNomenclatureId
                                                   select new HierarchyNomenclatureViewModel()
                                                   {
                                                       Hierarchynomenclatureid = hn.Hierarchynomenclatureid,
                                                       Hierarchynomenclatureshortdesc = hn.Hierarchynomenclatureshortdesc,
                                                       Hierarchynomenclaturelongdesc = hn.Hierarchynomenclaturelongdesc,
                                                       Hierarchynomenclaturealtid = hn.Hierarchynomenclaturealtid,
                                                       Hierarchynomenclaturesyscode = hn.Hierarchynomenclaturesyscode,
                                                       Hierarchynomenclatureparentid = hn.Hierarchynomenclatureparentid,
                                                       Hierarchynomenclatureparentname = parentName,
                                                       Hierarchynomenclaturetype = lk.Syscode, //hn.Hierarchynomenclaturetype,
                                                       Hierarchynomenclaturelookupid = hn.Hierarchynomenclaturelookupid,
                                                       CreatedOn = hn.CreatedOn,
                                                       Createdby = hn.Createdby,
                                                       UpdatedOn = hn.UpdatedOn,
                                                       Updatedby = hn.Updatedby,
                                                       IsDeleted = hn.IsDeleted,
                                                       Serviceid = hn.Serviceid
                                                   }).FirstOrDefault();

            return hierarchyNomenclatureViewModels;
        }

        public IList<HierarchyNomenclatureViewModel> GetAllHierarchyNomenclature(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var hierarchyNomenclatureViewModels = (from hn in _dbContext.Hierarchynomenclatures
                                                       join hn1 in _dbContext.Hierarchynomenclatures
                                                       on hn.Hierarchynomenclatureparentid equals hn1.Hierarchynomenclatureid into hnGroup
                                                       from hn1 in hnGroup.DefaultIfEmpty()
                                                       join lk in _dbContext.Lookups on hn.Hierarchynomenclaturelookupid equals lk.Id
                                                       where hn.IsActive == true && hn.IsDeleted == false
                                                       orderby hn.Hierarchynomenclatureid descending
                                                       select new HierarchyNomenclatureViewModel()
                                                       {
                                                           Hierarchynomenclatureid = hn.Hierarchynomenclatureid,
                                                           Hierarchynomenclatureshortdesc = hn.Hierarchynomenclatureshortdesc,
                                                           Hierarchynomenclaturelongdesc = hn.Hierarchynomenclaturelongdesc,
                                                           Hierarchynomenclaturealtid = hn.Hierarchynomenclaturealtid,
                                                           Hierarchynomenclaturesyscode = hn.Hierarchynomenclaturesyscode,
                                                           Hierarchynomenclatureparentid = hn.Hierarchynomenclatureparentid,
                                                           Hierarchynomenclatureparentname = hn1.Hierarchynomenclaturesyscode,
                                                           Hierarchynomenclaturetype = lk.Syscode, //hn.Hierarchynomenclaturetype,
                                                           Hierarchynomenclaturelookupid = hn.Hierarchynomenclaturelookupid,
                                                           CreatedOn = hn.CreatedOn,
                                                           Createdby = hn.Createdby,
                                                           UpdatedOn = hn.UpdatedOn,
                                                           Updatedby = hn.Updatedby,
                                                           IsDeleted = hn.IsDeleted,
                                                           Serviceid = hn.Serviceid,
                                                           CreatedbyName = hn.Createdby,
                                                           UpdatedbyName = hn.Updatedby
                                                       }).ToList();

                if (hierarchyNomenclatureViewModels != null && hierarchyNomenclatureViewModels.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        hierarchyNomenclatureViewModels = _genericMethodUtility.FilterListData(hierarchyNomenclatureViewModels, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    totalnoRowCnt = hierarchyNomenclatureViewModels.Count;
                    hierarchyNomenclatureViewModels = _genericMethodUtility.UsePagingSortingInData(hierarchyNomenclatureViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    hierarchyNomenclatureViewModels.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
                }
                return hierarchyNomenclatureViewModels;
            }
            else
                return null;
        }

        public IList<HierarchyNomenclatureViewModel> GetHierarchyNomenclatureParentId()
        {
            var hierarchyNomenclatureParentIds = (from hn in _dbContext.Hierarchynomenclatures
                                                  where hn.IsActive == true && hn.IsDeleted == false
                                                   && !_dbContext.Hierarchynomenclatures
                                                  .Where(hn1 => hn1.IsActive && !hn1.IsDeleted && hn1.Hierarchynomenclatureparentid != null)
                                                  .Select(hn1 => hn1.Hierarchynomenclatureparentid)
                                                  .Contains(hn.Hierarchynomenclatureid)
                                                  select new HierarchyNomenclatureViewModel()
                                                  {
                                                      Hierarchynomenclaturesyscode = hn.Hierarchynomenclaturesyscode,
                                                      Hierarchynomenclatureid = hn.Hierarchynomenclatureid,
                                                      Hierarchynomenclatureparentid = hn.Hierarchynomenclatureparentid,
                                                      Hierarchynomenclaturetype = hn.Hierarchynomenclaturetype
                                                  }).ToList();
            return hierarchyNomenclatureParentIds;
        }

        public async Task<int> CheckHiererchySysCodeExistance(int hierarchyId, string hierarchyCode)
        {
            if (hierarchyId > 0)
            {
                return await _dbContext.Hierarchynomenclatures.Where(x => !x.IsDeleted && x.Hierarchynomenclaturesyscode == hierarchyCode && x.Hierarchynomenclatureid != hierarchyId).CountAsync();
            }
            else
            {
                return await _dbContext.Hierarchynomenclatures.Where(x => !x.IsDeleted && x.Hierarchynomenclaturesyscode == hierarchyCode).CountAsync();
            }
        }

        public IList<Lookup> BindTypeDropdownWithLookupCategory(string type)
        {
            return (from lk in _dbContext.Lookups
                    where lk.Lookupcategory == type &&
                          !(_dbContext.Hierarchynomenclatures
                              .Where(hn => hn.IsActive && !hn.IsDeleted)
                              .Select(hn => hn.Hierarchynomenclaturelookupid)
                              .Contains(lk.Id))
                    select new Lookup
                    {
                        Id = lk.Id,
                        Syscode = lk.Syscode,
                        Shortdescription = lk.Shortdescription,
                        Longdescription = lk.Longdescription,
                        Lookupcategory = lk.Lookupcategory,
                        Lookupvalue = lk.Lookupvalue
                    }).ToList();
        }

        public IList<HierarchyNomenclatureViewModel> GetAllChildByHierarchyId(int hierarchyNomenclatureId)
        {
            var hierarchyNomenclatureViewModels = (from hn in _dbContext.Hierarchynomenclatures
                                                   join hn1 in _dbContext.Hierarchynomenclatures
                                                   on hn.Hierarchynomenclatureparentid equals hn1.Hierarchynomenclatureid into hnGroup
                                                   from hn1 in hnGroup.DefaultIfEmpty()
                                                   where hn.IsActive == true && hn.IsDeleted == false
                                                   && hn.Hierarchynomenclatureparentid == hierarchyNomenclatureId
                                                   orderby hn.Hierarchynomenclatureid descending
                                                   select new HierarchyNomenclatureViewModel()
                                                   {
                                                       Hierarchynomenclatureid = hn.Hierarchynomenclatureid,
                                                       Hierarchynomenclatureshortdesc = hn.Hierarchynomenclatureshortdesc,
                                                       Hierarchynomenclaturelongdesc = hn.Hierarchynomenclaturelongdesc,
                                                       Hierarchynomenclaturealtid = hn.Hierarchynomenclaturealtid,
                                                       Hierarchynomenclaturesyscode = hn.Hierarchynomenclaturesyscode,
                                                       Hierarchynomenclatureparentid = hn.Hierarchynomenclatureparentid,
                                                       Hierarchynomenclatureparentname = hn1.Hierarchynomenclaturetype,
                                                       Hierarchynomenclaturetype = hn.Hierarchynomenclaturetype,
                                                       Hierarchynomenclaturelookupid = hn.Hierarchynomenclaturelookupid,
                                                       CreatedOn = hn.CreatedOn,
                                                       Createdby = hn.Createdby,
                                                       UpdatedOn = hn.UpdatedOn,
                                                       Updatedby = hn.Updatedby,
                                                       IsDeleted = hn.IsDeleted,
                                                       Serviceid = hn.Serviceid
                                                   }).ToList();
            if (hierarchyNomenclatureViewModels.Count != 0)
            {
                return hierarchyNomenclatureViewModels;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Method for getting Hierarchy Nomenclature Parent Name by Admin Hierarchy Id
        /// </summary>
        /// <param name="adminHierarchyId"></param>
        /// <returns></returns>
        public async Task<HierarchyNomenclatureViewModel> GetHierarchyNomenclatureParentName(int adminHierarchyId)
        {
            var _data = await (from ah in _dbContext.Adminhierarchies
                               join hn in _dbContext.Hierarchynomenclatures on ah.Hierarchynomenclatureid equals hn.Hierarchynomenclatureid
                               join phn in _dbContext.Hierarchynomenclatures on hn.Hierarchynomenclatureparentid equals phn.Hierarchynomenclatureid
                               where ah.Adminhierarchyid == adminHierarchyId && !ah.IsDeleted && ah.IsActive
                               select new HierarchyNomenclatureViewModel
                               {
                                   Hierarchynomenclatureid = hn.Hierarchynomenclatureid,
                                   Hierarchynomenclaturesyscode = hn.Hierarchynomenclaturesyscode,
                                   Hierarchynomenclatureshortdesc = hn.Hierarchynomenclatureshortdesc,
                                   Hierarchynomenclaturelongdesc = hn.Hierarchynomenclaturelongdesc,
                                   Hierarchynomenclatureparentid = hn.Hierarchynomenclatureparentid,
                                   HierarchyNomenclarureParentDesc = phn.Hierarchynomenclaturelongdesc,
                               }).FirstOrDefaultAsync();
            return _data;
        }

        public async Task<IList<HierarchyNomenclatureViewModel>> GetHierarchyNomenclatureData()
        {

            var hierarchyNomenclatureViewModel = await (from hn in _dbContext.Hierarchynomenclatures
                                                         join hn1 in _dbContext.Hierarchynomenclatures
                                                         on hn.Hierarchynomenclatureparentid equals hn1.Hierarchynomenclatureid into hnGroup
                                                         from hn1 in hnGroup.DefaultIfEmpty()
                                                         where hn.IsActive == true && hn.IsDeleted == false
                                                         orderby hn.Hierarchynomenclatureid descending
                                                         select new HierarchyNomenclatureViewModel()
                                                         {
                                                             Hierarchynomenclatureid = hn.Hierarchynomenclatureid,
                                                             Hierarchynomenclaturealtid = hn.Hierarchynomenclaturealtid,
                                                             Hierarchynomenclaturesyscode = hn.Hierarchynomenclaturesyscode,
                                                             Hierarchynomenclatureshortdesc = hn.Hierarchynomenclatureshortdesc,
                                                             Hierarchynomenclaturelongdesc = hn.Hierarchynomenclaturelongdesc,
                                                             Hierarchynomenclatureparentid = hn.Hierarchynomenclatureparentid,
                                                             Hierarchynomenclatureparentname = hn1.Hierarchynomenclaturetype,
                                                             Serviceid = hn.Serviceid,
                                                             Hierarchynomenclaturetype = hn.Hierarchynomenclaturetype,
                                                             Hierarchynomenclaturelookupid = hn.Hierarchynomenclaturelookupid,
                                                             CreatedOn = hn.CreatedOn,
                                                             Createdby = hn.Createdby,
                                                             UpdatedOn = hn.UpdatedOn,
                                                             Updatedby = hn.Updatedby,
                                                             IsDeleted = hn.IsDeleted,
                                                             IsActive = hn.IsActive,
                                                             CreatedbyName = hn.Createdby,
                                                             UpdatedbyName = hn.Updatedby
                                                         }).ToListAsync();


            return hierarchyNomenclatureViewModel;

        }
    }
}
