using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface INetworkAdminhierarchyService
    {
        Task<IList<NetworkAdminhierarchyViewModel>> GetAllNetworkHierarchyForConsumer(int netadmhieid);

        Task<IList<NetworkAdminhierarchyViewModel>> GetAllNetworkHierarchyData();

    }
}
