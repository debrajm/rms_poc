using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class NetworkHierarchyNomenclatureRepository : Repository<NetworkHierarchynomenclature>, INetworkHierarchyNomenclatureRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public NetworkHierarchyNomenclatureRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public IList<NetworkHierarcyNomenclatureViewModel> GetAllNetworkHierarchyNomenclature(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var networkNomenclatureViewModels = (from hn in _dbContext.NetworkHierarchynomenclatures
                                                     join hn1 in _dbContext.NetworkHierarchynomenclatures
                                                     on hn.Networkhierarchyparentid equals hn1.Networkhierarchyid into hnGroup
                                                     from hn1 in hnGroup.DefaultIfEmpty()
                                                     where hn.IsActive == true && hn.IsDeleted == false
                                                     orderby hn.Networkhierarchyid descending
                                                     select new NetworkHierarcyNomenclatureViewModel()
                                                     {
                                                         Networkhierarchyid = hn.Networkhierarchyid,
                                                         Networkhierarchyaltid = hn.Networkhierarchyaltid,
                                                         Networkhierarchysyscode = hn.Networkhierarchysyscode,
                                                         Networkhierarchyshortdesc = hn.Networkhierarchyshortdesc,
                                                         Networkhierarchylongdesc = hn.Networkhierarchylongdesc,
                                                         Networkhierarchyparentid = hn.Networkhierarchyparentid,
                                                         NetworkHierarchyParentName = hn1.Networkhierarchytype,
                                                         Serviceid = hn.Serviceid,
                                                         Networkhierarchytype = hn.Networkhierarchytype,
                                                         Networkhierarchylookupid = hn.Networkhierarchylookupid,
                                                         CreatedOn = hn.CreatedOn,
                                                         Createdby = hn.Createdby,
                                                         UpdatedOn = hn.UpdatedOn,
                                                         Updatedby = hn.Updatedby,
                                                         IsDeleted = hn.IsDeleted,
                                                         IsActive = hn.IsActive,
                                                         CreatedbyName = hn.Createdby,
                                                         UpdatedbyName = hn.Updatedby
                                                     }).ToList();

                if (networkNomenclatureViewModels != null && networkNomenclatureViewModels.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        networkNomenclatureViewModels = _genericMethodUtility.FilterListData(networkNomenclatureViewModels, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    totalnoRowCnt = networkNomenclatureViewModels.Count;
                    networkNomenclatureViewModels = _genericMethodUtility.UsePagingSortingInData(networkNomenclatureViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    networkNomenclatureViewModels.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
                }
                return networkNomenclatureViewModels;
            }
            else
                return null;
        }

        public NetworkHierarcyNomenclatureViewModel GetNetworkHierarchyNomenclatureById(int NetworkhierarchyNomenclatureId)
        {
            var networkNomenclatureViewModels = (from hn in _dbContext.NetworkHierarchynomenclatures
                                                 join hn1 in _dbContext.NetworkHierarchynomenclatures
                                                 on hn.Networkhierarchyid equals hn1.Networkhierarchyparentid into hnGroup
                                                 from hn1 in hnGroup.DefaultIfEmpty()
                                                 where hn.IsActive == true && hn.IsDeleted == false && hn.Networkhierarchyid == NetworkhierarchyNomenclatureId

                                                 select new NetworkHierarcyNomenclatureViewModel()
                                                 {
                                                     Networkhierarchyid = hn.Networkhierarchyid,
                                                     Networkhierarchyaltid = hn.Networkhierarchyaltid,
                                                     Networkhierarchysyscode = hn.Networkhierarchysyscode,
                                                     Networkhierarchyshortdesc = hn.Networkhierarchyshortdesc,
                                                     Networkhierarchylongdesc = hn.Networkhierarchylongdesc,
                                                     Networkhierarchyparentid = hn.Networkhierarchyparentid,
                                                     NetworkHierarchyParentName = hn1.Networkhierarchytype,
                                                     Serviceid = hn.Serviceid,
                                                     Networkhierarchytype = hn.Networkhierarchytype,
                                                     Networkhierarchylookupid = hn.Networkhierarchylookupid,
                                                     CreatedOn = hn.CreatedOn,
                                                     Createdby = hn.Createdby,
                                                     UpdatedOn = hn.UpdatedOn,
                                                     Updatedby = hn.Updatedby,
                                                     IsDeleted = hn.IsDeleted,
                                                     IsActive = hn.IsActive
                                                 }).FirstOrDefault();

            return networkNomenclatureViewModels;
        }

        public async Task<int> CheckNetworkHierarchyCodeExistance(int NetworkhierarchyID, string HierarchySysCode)
        {
            if (NetworkhierarchyID > 0)
            {
                return await _dbContext.NetworkHierarchynomenclatures.Where(s => s.Networkhierarchysyscode == HierarchySysCode && s.Networkhierarchyid != NetworkhierarchyID && s.IsActive == true && s.IsDeleted == false).CountAsync();

            }
            else
            {
                return await _dbContext.NetworkHierarchynomenclatures.Where(s => s.Networkhierarchysyscode == HierarchySysCode && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
        }

        public IList<NetworkHierarcyNomenclatureViewModel> GetNetworkHierarchyNomenclatureParentId()
        {
            var networkHierarchyNomenclatureParentIds = (
                                                  from hn in _dbContext.NetworkHierarchynomenclatures
                                                  where hn.IsActive == true && hn.IsDeleted == false
                                                   && !_dbContext.NetworkHierarchynomenclatures
                                                  .Where(hn1 => hn1.Networkhierarchyparentid != null && hn1.IsActive == true && hn1.IsDeleted == false)
                                                  .Select(hn1 => hn1.Networkhierarchyparentid)
                                                  .Contains(hn.Networkhierarchyid
                                                  )
                                                  select new NetworkHierarcyNomenclatureViewModel()
                                                  {
                                                      Networkhierarchysyscode = hn.Networkhierarchysyscode,
                                                      Networkhierarchyid = hn.Networkhierarchyid,
                                                      Networkhierarchyparentid = hn.Networkhierarchyparentid,
                                                      NetworkHierarchyParentName = hn.Networkhierarchytype,
                                                      Serviceid = hn.Serviceid,
                                                      Networkhierarchyshortdesc = hn.Networkhierarchyshortdesc,
                                                      Networkhierarchylongdesc = hn.Networkhierarchylongdesc,
                                                      Networkhierarchytype = hn.Networkhierarchytype
                                                  }).ToList();
            return networkHierarchyNomenclatureParentIds;
        }

        public IList<NetworkHierarcyNomenclatureViewModel> GetNetworkHierarchyNomenclatureData()
        {

            var networkHierarchyNomenclatureViewModel = (from hn in _dbContext.NetworkHierarchynomenclatures
                                                          join hn1 in _dbContext.NetworkHierarchynomenclatures
                                                          on hn.Networkhierarchyparentid equals hn1.Networkhierarchyid into hnGroup
                                                          from hn1 in hnGroup.DefaultIfEmpty()
                                                          where hn.IsActive == true && hn.IsDeleted == false
                                                          orderby hn.Networkhierarchyid descending
                                                          select new NetworkHierarcyNomenclatureViewModel()
                                                          {
                                                              Networkhierarchyid = hn.Networkhierarchyid,
                                                              Networkhierarchyaltid = hn.Networkhierarchyaltid,
                                                              Networkhierarchysyscode = hn.Networkhierarchysyscode,
                                                              Networkhierarchyshortdesc = hn.Networkhierarchyshortdesc,
                                                              Networkhierarchylongdesc = hn.Networkhierarchylongdesc,
                                                              Networkhierarchyparentid = hn.Networkhierarchyparentid,
                                                              NetworkHierarchyParentName = hn1.Networkhierarchytype,
                                                              Serviceid = hn.Serviceid,
                                                              Networkhierarchytype = hn.Networkhierarchytype,
                                                              Networkhierarchylookupid = hn.Networkhierarchylookupid,
                                                              CreatedOn = hn.CreatedOn,
                                                              Createdby = hn.Createdby,
                                                              UpdatedOn = hn.UpdatedOn,
                                                              Updatedby = hn.Updatedby,
                                                              IsDeleted = hn.IsDeleted,
                                                              IsActive = hn.IsActive,
                                                              CreatedbyName = hn.Createdby,
                                                              UpdatedbyName = hn.Updatedby
                                                          }).ToList();


            return networkHierarchyNomenclatureViewModel;

        }

    }
}