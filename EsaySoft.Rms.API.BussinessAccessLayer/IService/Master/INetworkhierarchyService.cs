using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface INetworkhierarchyService
    {
        Task<IList<NetworkAdminhierarchyViewModel>> GetAllNetworkHierarchyForConsumer(int netadmhieid);

        Task<IList<NetworkAdminhierarchyViewModel>> GetAllNetworkHierarchyData();

        Task<BaseViewModel> SaveNetworkHierarchy(NetworkAdminhierarchyViewModel NetworkHierarchyVM);
        Task<BaseViewModel> DeleteNetworkHierarchy(int hierarchyId, int loggedInUser);
        Task<NetworkAdminhierarchyViewModel> GetNetworkHierarchyById(int networkhierarchyId);
        Task<(bool Success, string Message)> UploadNetworkConfigurationFromCSV(IFormFile file);
    }
}
