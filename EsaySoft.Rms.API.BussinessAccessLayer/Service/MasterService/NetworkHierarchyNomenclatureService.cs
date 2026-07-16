using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class NetworkHierarchyNomenclatureService : INetworkHierarchyNomenclatureService
    {
        private INetworkHierarchyNomenclatureRepository _networkHierarchyNomenclatureRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly ILogger<FinancialYearService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public NetworkHierarchyNomenclatureService(INetworkHierarchyNomenclatureRepository networkHierarchyNomenclature, ISignedInUserService signedInUserService, ILogger<FinancialYearService> logger,
            IStringLocalizer<SharedResource> localizer)
        {
            _signedInUserService = signedInUserService;
            _logger = logger;
            _networkHierarchyNomenclatureRepository = networkHierarchyNomenclature;
            _localizer = localizer;
        }

        public async Task<IList<NetworkHierarcyNomenclatureViewModel>> GetAllNetworkHierarchyNomenclature(BaseSearchShortParams paramsObj)
        {
            return _networkHierarchyNomenclatureRepository.GetAllNetworkHierarchyNomenclature(paramsObj);
        }

        public async Task<NetworkHierarcyNomenclatureViewModel> GetNetworkHierarchyNomenclatureById(int NetworkAdminID)
        {
            return _networkHierarchyNomenclatureRepository.GetNetworkHierarchyNomenclatureById(NetworkAdminID);
        }

        public async Task<BaseViewModel> SaveNetworkHierarchyNomenclature(NetworkHierarcyNomenclatureViewModel NetworkHierarchyVM)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            NetworkHierarcyNomenclatureViewModel objNetworkHierarchyVM = new NetworkHierarcyNomenclatureViewModel();

            NetworkHierarchynomenclature networkHierarchyNomenclature = new();
            int networkHierarchyID = NetworkHierarchyVM.Networkhierarchyid;

            string networkCode = NetworkHierarchyVM.Networkhierarchysyscode.ToString();

            // Check if Billing Cycle SysCode already exists in the database
            int iCount = await _networkHierarchyNomenclatureRepository.CheckNetworkHierarchyCodeExistance(networkHierarchyID, networkCode);

            if (iCount > 0)
            {
                baseViewModel.Data = (int)NetworkHierarchyVM.Networkhierarchyid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.NetworkHierarchy.GetDescription());
                return baseViewModel;
            }
            else
            {
                //Get unchanged fields from database.
                objNetworkHierarchyVM = _networkHierarchyNomenclatureRepository.GetNetworkHierarchyNomenclatureById(networkHierarchyID);

                if (networkHierarchyID > 0 && networkCode != "HO")
                {
                    networkHierarchyNomenclature.Networkhierarchyid = NetworkHierarchyVM.Networkhierarchyid;
                    networkHierarchyNomenclature.Networkhierarchyaltid = Guid.NewGuid();
                    networkHierarchyNomenclature.Networkhierarchysyscode = NetworkHierarchyVM.Networkhierarchysyscode;
                    networkHierarchyNomenclature.Networkhierarchyshortdesc = NetworkHierarchyVM.Networkhierarchyshortdesc;
                    networkHierarchyNomenclature.Networkhierarchylongdesc = NetworkHierarchyVM.Networkhierarchylongdesc;
                    networkHierarchyNomenclature.Networkhierarchyparentid = NetworkHierarchyVM.Networkhierarchyparentid == 0 ? null : NetworkHierarchyVM.Networkhierarchyparentid;
                    networkHierarchyNomenclature.Serviceid = NetworkHierarchyVM.Serviceid == 0 ? 1 : NetworkHierarchyVM.Serviceid;
                    networkHierarchyNomenclature.Networkhierarchytype = NetworkHierarchyVM.Networkhierarchytype;
                    networkHierarchyNomenclature.Networkhierarchylookupid = NetworkHierarchyVM.Networkhierarchylookupid;
                    networkHierarchyNomenclature.IsActive = true;
                    networkHierarchyNomenclature.IsDeleted = false;
                    networkHierarchyNomenclature.CreatedOn = (DateTime)objNetworkHierarchyVM.CreatedOn;
                    networkHierarchyNomenclature.Createdby = objNetworkHierarchyVM.Createdby;
                    networkHierarchyNomenclature.Updatedby = _signedInUserService.CurrentUserName();
                    networkHierarchyNomenclature.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    _networkHierarchyNomenclatureRepository.Update(networkHierarchyNomenclature);
                }
                else
                {
                    networkHierarchyNomenclature.Networkhierarchyid = NetworkHierarchyVM.Networkhierarchyid;
                    networkHierarchyNomenclature.Networkhierarchyaltid = Guid.NewGuid();
                    networkHierarchyNomenclature.Networkhierarchysyscode = NetworkHierarchyVM.Networkhierarchysyscode;
                    networkHierarchyNomenclature.Networkhierarchyshortdesc = NetworkHierarchyVM.Networkhierarchyshortdesc;
                    networkHierarchyNomenclature.Networkhierarchylongdesc = NetworkHierarchyVM.Networkhierarchylongdesc;
                    networkHierarchyNomenclature.Networkhierarchyparentid = NetworkHierarchyVM.Networkhierarchyparentid;
                    networkHierarchyNomenclature.Serviceid = NetworkHierarchyVM.Serviceid;
                    networkHierarchyNomenclature.Networkhierarchytype = NetworkHierarchyVM.Networkhierarchytype;
                    networkHierarchyNomenclature.Networkhierarchylookupid = NetworkHierarchyVM.Networkhierarchylookupid;
                    networkHierarchyNomenclature.Createdby = _signedInUserService.CurrentUserName();
                    _networkHierarchyNomenclatureRepository.Add(networkHierarchyNomenclature);
                }
                await _networkHierarchyNomenclatureRepository.Save();
            }

            baseViewModel.Data = NetworkHierarchyVM.Networkhierarchyid;
            if (NetworkHierarchyVM.Networkhierarchyid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }


        public async Task<BaseViewModel> DeleteNetworkHierarchyNomenclature(int networkHierarchyID, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            NetworkHierarcyNomenclatureViewModel ObjNetworkNomenclature = new NetworkHierarcyNomenclatureViewModel();

            ObjNetworkNomenclature = _networkHierarchyNomenclatureRepository.GetNetworkHierarchyNomenclatureById(networkHierarchyID);

            if (ObjNetworkNomenclature.Networkhierarchysyscode != "HO")
            {
                NetworkHierarchynomenclature networkNomenclature = new();
                networkNomenclature.Networkhierarchyid = ObjNetworkNomenclature.Networkhierarchyid;
                networkNomenclature.Networkhierarchyaltid = ObjNetworkNomenclature.Networkhierarchyaltid;
                networkNomenclature.Networkhierarchysyscode = ObjNetworkNomenclature.Networkhierarchysyscode;
                networkNomenclature.Networkhierarchyshortdesc = ObjNetworkNomenclature.Networkhierarchyshortdesc;
                networkNomenclature.Networkhierarchylongdesc = ObjNetworkNomenclature.Networkhierarchylongdesc;
                networkNomenclature.Networkhierarchyparentid = ObjNetworkNomenclature.Networkhierarchyparentid;
                networkNomenclature.Serviceid = ObjNetworkNomenclature.Serviceid;
                networkNomenclature.Networkhierarchytype = ObjNetworkNomenclature.Networkhierarchytype;
                networkNomenclature.Networkhierarchylookupid = ObjNetworkNomenclature.Networkhierarchylookupid;
                networkNomenclature.Createdby = ObjNetworkNomenclature.Createdby;
                networkNomenclature.CreatedOn = (DateTime) ObjNetworkNomenclature.CreatedOn;
                networkNomenclature.Updatedby = _signedInUserService.CurrentUserName();
                networkNomenclature.IsActive = false;
                networkNomenclature.IsDeleted = true;

                _networkHierarchyNomenclatureRepository.Update(networkNomenclature);
            }

            await _networkHierarchyNomenclatureRepository.Save();

            baseViewModel.Data = ObjNetworkNomenclature.Networkhierarchyid;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<NetworkHierarcyNomenclatureViewModel>> GetNetworkHierarchyNomenclatureParentId()
        {
            return _networkHierarchyNomenclatureRepository.GetNetworkHierarchyNomenclatureParentId();
        }
    }
}
