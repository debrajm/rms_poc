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
    public class NetworkhierarchyRepository : Repository<NetworkAdminhierarchy>, INetworkhierarchyRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly ILogger _logger;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public NetworkhierarchyRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public IList<NetworkAdminhierarchyViewModel> GetAllNetworkHierarchyForConsumer(int networkadmhieid)
        {
            List<NetworkAdminhierarchyViewModel> listnetworkHierarchyViewModelObj = new();
            var objdata = (from h in _dbContext.NetworkAdminhierarchies
                           join p in _dbContext.NetworkHierarchynomenclatures on h.NetworkHierarchyid equals p.Networkhierarchyid
                           join s in _dbContext.NetworkHierarchynomenclatures on h.NetworkHierarchyid equals s.Networkhierarchyparentid into lftgrp
                           from q1 in lftgrp.DefaultIfEmpty()
                           where h.IsActive == true && h.IsDeleted == false && h.NetworkAdminhierarchyid == networkadmhieid
                           select new NetworkAdminhierarchyViewModel()
                           {
                               NetworkAdminhierarchyid = h.NetworkAdminhierarchyid,
                               NetworkAdminhierarchyshortdesc = h.NetworkAdminhierarchyshortdesc,
                               NetworkAdminhierarchylongdesc = h.NetworkAdminhierarchylongdesc,
                               NetworkAdminhierarchysyscode = h.NetworkAdminhierarchysyscode,
                               NetworkAdminhierarchyparentid = h.NetworkAdminhierarchyparentid ?? 0,
                               NetworkAdminhierarchyorderno = h.NetworkAdminhierarchyorderno
                           }
                           ).FirstOrDefault();
            if (objdata != null)
            {
                NetworkAdminhierarchyViewModel obj = new NetworkAdminhierarchyViewModel();
                obj.NetworkAdminhierarchyid = objdata.NetworkAdminhierarchyid;
                obj.NetworkAdminhierarchysyscode = objdata.NetworkAdminhierarchysyscode;
                obj.NetworkAdminhierarchyshortdesc = objdata.NetworkAdminhierarchyshortdesc;
                obj.NetworkAdminhierarchyparentid = objdata.NetworkAdminhierarchyparentid;
                obj.networkHierarchyParentIds = new List<NetworkAdminhierarchyViewModel>();
                obj.networkHierarchyParentIds = GetAllNetworkHierarchyForConsumer(objdata.NetworkAdminhierarchyparentid ?? 0).ToList();
                listnetworkHierarchyViewModelObj.Add(obj);
            }

            return listnetworkHierarchyViewModelObj;

        }

        public IList<NetworkAdminhierarchyViewModel> GetAllNetworkHierarchyData()
        {
            List<NetworkAdminhierarchyViewModel> listnetworkHierarchyViewModelObj = new();
            var objdata = (from h in _dbContext.NetworkAdminhierarchies
                           join p in _dbContext.NetworkHierarchynomenclatures on h.NetworkHierarchyid equals p.Networkhierarchyid
                           join s in _dbContext.NetworkHierarchynomenclatures on h.NetworkHierarchyid equals s.Networkhierarchyparentid
                           into lftgrp
                           from q1 in lftgrp.DefaultIfEmpty()
                           where h.IsActive == true && h.IsDeleted == false && p.IsActive == true && p.IsDeleted == false
                           select new NetworkAdminhierarchyViewModel()
                           {
                               NetworkAdminhierarchyid = h.NetworkAdminhierarchyid,
                               NetworkAdminhierarchyaltid = h.NetworkAdminhierarchyaltid,
                               NetworkAdminhierarchyshortdesc = h.NetworkAdminhierarchyshortdesc,
                               NetworkAdminhierarchylongdesc = h.NetworkAdminhierarchylongdesc,
                               NetworkAdminhierarchysyscode = h.NetworkAdminhierarchysyscode,
                               NetworkAdminhierarchyparentid = h.NetworkAdminhierarchyparentid ?? 0,
                               NetworkAdminhierarchyorderno = h.NetworkAdminhierarchyorderno,

                               NetworkHierarchyid = h.NetworkHierarchyid,
                               NetworkHierarchysyscode = p.Networkhierarchysyscode,
                               NetworkHierarchyshortdesc = p.Networkhierarchyshortdesc,
                               NetworkHierarchylongdesc = p.Networkhierarchylongdesc,

                               NetworkHierarchyChildId = q1.Networkhierarchyid,
                               NetworkHierarchyChildlongdesc = q1.Networkhierarchylongdesc,

                               Createddate = h.CreatedOn,
                               Createdby = h.Createdby,
                               Updateddate = h.UpdatedOn,
                               Updatedby = h.Updatedby,
                               Isdeleted = h.IsDeleted,
                               Serviceid = h.Serviceid,
                               NetworkHierarchylookupid = p.Networkhierarchylookupid

                           }).ToList();
            if (objdata != null)
            {
                listnetworkHierarchyViewModelObj = GetAllNetworkAdminHierarchyRecursive(0, objdata);
            }

            return listnetworkHierarchyViewModelObj;

        }

        public List<NetworkAdminhierarchyViewModel> GetAllNetworkAdminHierarchyRecursive(int ParentId, List<NetworkAdminhierarchyViewModel> lstObj)
        {
            var objdata = lstObj.Where(a => a.NetworkAdminhierarchyparentid == ParentId);

            List<NetworkAdminhierarchyViewModel> listnetworkadminHierarchyViewModel = new();
            if (objdata != null)
            {
                foreach (var h in objdata)
                {
                    NetworkAdminhierarchyViewModel netadminHierarchyViewModel = new NetworkAdminhierarchyViewModel();

                    netadminHierarchyViewModel.NetworkAdminhierarchyid = h.NetworkAdminhierarchyid;
                    netadminHierarchyViewModel.NetworkAdminhierarchyaltid = h.NetworkAdminhierarchyaltid;
                    netadminHierarchyViewModel.NetworkAdminhierarchyshortdesc = h.NetworkAdminhierarchyshortdesc;
                    netadminHierarchyViewModel.NetworkAdminhierarchylongdesc = h.NetworkAdminhierarchylongdesc;
                    netadminHierarchyViewModel.NetworkAdminhierarchysyscode = h.NetworkAdminhierarchysyscode;
                    netadminHierarchyViewModel.NetworkAdminhierarchyparentid = h.NetworkAdminhierarchyparentid ?? 0;
                    netadminHierarchyViewModel.NetworkAdminhierarchyorderno = h.NetworkAdminhierarchyorderno;

                    netadminHierarchyViewModel.NetworkHierarchyid = h.NetworkAdminhierarchyparentid;

                    netadminHierarchyViewModel.NetworkHierarchylookupid = h.NetworkHierarchylookupid;
                    netadminHierarchyViewModel.NetworkHierarchysyscode = h.NetworkHierarchysyscode;
                    netadminHierarchyViewModel.NetworkHierarchyshortdesc = h.NetworkHierarchyshortdesc;
                    netadminHierarchyViewModel.NetworkHierarchylongdesc = h.NetworkHierarchylongdesc;

                    netadminHierarchyViewModel.NetworkHierarchyChildId = h.NetworkHierarchyChildId;
                    netadminHierarchyViewModel.NetworkHierarchyChildlongdesc = h.NetworkHierarchyChildlongdesc;

                    netadminHierarchyViewModel.Createddate = h.Createddate;
                    netadminHierarchyViewModel.Createdby = h.Createdby;
                    netadminHierarchyViewModel.Updateddate = h.Updateddate;
                    netadminHierarchyViewModel.Updatedby = h.Updatedby;
                    netadminHierarchyViewModel.Isdeleted = h.Isdeleted;
                    netadminHierarchyViewModel.Serviceid = h.Serviceid;

                    netadminHierarchyViewModel.networkHierarchyChilds = GetAllNetworkAdminHierarchyRecursive(h.NetworkAdminhierarchyid, lstObj);


                    listnetworkadminHierarchyViewModel.Add(netadminHierarchyViewModel);
                }
            }

            return listnetworkadminHierarchyViewModel;
        }

        public async Task<int> CheckNetworkHierarchyCodeExistance(int NetworkhierarchyID, string HierarchySysCode)
        {
            if (NetworkhierarchyID > 0)
            {
                return await _dbContext.NetworkAdminhierarchies.Where(s => s.NetworkAdminhierarchysyscode == HierarchySysCode && s.NetworkAdminhierarchyid != NetworkhierarchyID && s.IsActive == true && s.IsDeleted == false).CountAsync();

            }
            else
            {
                return await _dbContext.NetworkAdminhierarchies.Where(s => s.NetworkAdminhierarchysyscode == HierarchySysCode && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }

        }

        public NetworkAdminhierarchyViewModel GetNetworkHierarchyById(int NetworkhierarchyId)
        {
            var objdata = (from h in _dbContext.NetworkAdminhierarchies
                           join p in _dbContext.NetworkHierarchynomenclatures on h.NetworkHierarchyid equals p.Networkhierarchyid
                           where h.IsActive == true && h.IsDeleted == false && h.NetworkAdminhierarchyid == NetworkhierarchyId
                           select new NetworkAdminhierarchyViewModel()
                           {
                               NetworkAdminhierarchyid = h.NetworkAdminhierarchyid,
                               NetworkAdminhierarchyaltid = h.NetworkAdminhierarchyaltid,
                               NetworkAdminhierarchysyscode = h.NetworkAdminhierarchysyscode,
                               NetworkAdminhierarchyshortdesc = h.NetworkAdminhierarchyshortdesc,
                               NetworkAdminhierarchylongdesc = h.NetworkAdminhierarchylongdesc,
                               NetworkAdminhierarchyparentid = h.NetworkAdminhierarchyparentid ?? 0,
                               NetworkAdminhierarchyorderno = h.NetworkAdminhierarchyorderno,
                               NetworkHierarchyid = h.NetworkHierarchyid,
                               NetworkAdminhierarchyremark = h.NetworkAdminhierarchyremark,
                               Createddate = h.CreatedOn,
                               Createdby = h.Createdby,
                               Updateddate = h.UpdatedOn,
                               Updatedby = h.Updatedby,
                               Isdeleted = h.IsDeleted,
                               Serviceid = h.Serviceid,
                               NetworkHierarchysyscode = p.Networkhierarchysyscode

                           }).FirstOrDefault();

            return objdata;
        }

        public async Task<int?> GetIdByCodeAsync(string code)
        {
            code = code.Trim().ToLower();
            return await _dbContext.NetworkAdminhierarchies
                .Where(ah =>
                    ah.IsActive &&
                    !ah.IsDeleted &&
                    ah.NetworkAdminhierarchysyscode != null &&
                    ah.NetworkAdminhierarchysyscode.ToLower() == code)
                .Select(ah => (int?)ah.NetworkAdminhierarchyid)
                .FirstOrDefaultAsync();
        }

        public async Task<List<NetworkAdminhierarchy>> GetAllNetworkHierarchyList()
        {

            var objdata = await (from h in _dbContext.NetworkAdminhierarchies

                                 where h.IsActive == true && h.IsDeleted == false
                                 select new NetworkAdminhierarchy()
                                 {
                                     NetworkAdminhierarchyid = h.NetworkAdminhierarchyid,
                                     NetworkAdminhierarchyaltid = h.NetworkAdminhierarchyaltid,
                                     NetworkAdminhierarchyshortdesc = h.NetworkAdminhierarchyshortdesc,
                                     NetworkAdminhierarchylongdesc = h.NetworkAdminhierarchylongdesc,
                                     NetworkAdminhierarchysyscode = h.NetworkAdminhierarchysyscode,
                                     NetworkAdminhierarchyparentid = h.NetworkAdminhierarchyparentid ?? 0,
                                     NetworkAdminhierarchyorderno = h.NetworkAdminhierarchyorderno,
                                     NetworkHierarchyid = h.NetworkHierarchyid,
                                     CreatedOn = h.CreatedOn,
                                     Createdby = h.Createdby,
                                     UpdatedOn = h.UpdatedOn,
                                     Updatedby = h.Updatedby,
                                     IsActive = h.IsActive,
                                     IsDeleted = h.IsDeleted,
                                     Serviceid = h.Serviceid                                     

                                 }).ToListAsync();


            return objdata;

        }
    }
}
