using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface INetworkAdminhierarchyRepository : IRepository<NetworkAdminhierarchy>
    {
        IList<NetworkAdminhierarchyViewModel> GetAllNetworkHierarchyForConsumer(int networkadmhieid);

        IList<NetworkAdminhierarchyViewModel> GetAllNetworkHierarchyData();
    }
}
