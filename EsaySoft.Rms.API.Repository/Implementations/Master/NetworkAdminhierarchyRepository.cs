using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class NetworkAdminhierarchyRepository : Repository<NetworkAdminhierarchy>, INetworkAdminhierarchyRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public NetworkAdminhierarchyRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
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
                listnetworkHierarchyViewModelObj.Add(obj);
            }

            return listnetworkHierarchyViewModelObj;
        }

        public IList<NetworkAdminhierarchyViewModel> GetAllNetworkHierarchyData()
        {
            List<NetworkAdminhierarchyViewModel> listnetworkHierarchyViewModelObj = new();
            var objdata = (from h in _dbContext.NetworkAdminhierarchies
                           join p in _dbContext.NetworkHierarchynomenclatures on h.NetworkHierarchyid equals p.Networkhierarchyid
                           join s in _dbContext.NetworkHierarchynomenclatures on h.NetworkHierarchyid equals s.Networkhierarchyparentid into lftgrp
                           from q1 in lftgrp.DefaultIfEmpty()
                           where h.IsActive == true && h.IsDeleted == false
                           select new NetworkAdminhierarchyViewModel()
                           {
                               NetworkAdminhierarchyid = h.NetworkAdminhierarchyid,
                               NetworkAdminhierarchyshortdesc = h.NetworkAdminhierarchyshortdesc,
                               NetworkAdminhierarchylongdesc = h.NetworkAdminhierarchylongdesc,
                               NetworkAdminhierarchysyscode = h.NetworkAdminhierarchysyscode,
                               NetworkAdminhierarchyparentid = h.NetworkAdminhierarchyparentid ?? 0,
                               NetworkAdminhierarchyorderno = h.NetworkAdminhierarchyorderno,
                               ChildHierarchyNomenclatureId = q1.Networkhierarchylookupid,
                               ChildNetworkHierarchyLongDesc = q1.Networkhierarchylongdesc,
                               
                           }
                           ).ToList();
            if (objdata != null)
            {
                listnetworkHierarchyViewModelObj = GetAllNetworkAdminHierarchyRecursive(0, objdata);
            }

            return listnetworkHierarchyViewModelObj;
        }

        private List<NetworkAdminhierarchyViewModel> GetAllNetworkAdminHierarchyRecursive(int ParentId, List<NetworkAdminhierarchyViewModel> lstObj)
        {
            var objdata = lstObj.Where(a => a.NetworkAdminhierarchyparentid == ParentId);

            List<NetworkAdminhierarchyViewModel> listnetworkadminHierarchyViewModel = new();
            if (objdata != null)
            {
                foreach (var h in objdata)
                {
                    NetworkAdminhierarchyViewModel netadminHierarchyViewModel = new NetworkAdminhierarchyViewModel();

                    netadminHierarchyViewModel.NetworkAdminhierarchyid = h.NetworkAdminhierarchyid;
                    netadminHierarchyViewModel.NetworkAdminhierarchyshortdesc = h.NetworkAdminhierarchyshortdesc;
                    netadminHierarchyViewModel.NetworkAdminhierarchylongdesc = h.NetworkAdminhierarchylongdesc;
                    netadminHierarchyViewModel.NetworkAdminhierarchysyscode = h.NetworkAdminhierarchysyscode;
                    netadminHierarchyViewModel.NetworkAdminhierarchyparentid = h.NetworkAdminhierarchyparentid ?? 0;
                    netadminHierarchyViewModel.NetworkAdminhierarchyorderno = h.NetworkAdminhierarchyorderno;
                    netadminHierarchyViewModel.ChildHierarchyNomenclatureId = h.ChildHierarchyNomenclatureId;
                    netadminHierarchyViewModel.ChildNetworkHierarchyLongDesc = h.ChildNetworkHierarchyLongDesc;
                    listnetworkadminHierarchyViewModel.Add(netadminHierarchyViewModel);
                }
            }

            return listnetworkadminHierarchyViewModel;
        }

    }
}
