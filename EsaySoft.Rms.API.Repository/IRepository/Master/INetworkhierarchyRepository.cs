using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface INetworkhierarchyRepository : IRepository<NetworkAdminhierarchy>
    {
        IList<NetworkAdminhierarchyViewModel> GetAllNetworkHierarchyForConsumer(int networkadmhieid);

        IList<NetworkAdminhierarchyViewModel> GetAllNetworkHierarchyData();
        Task<int> CheckNetworkHierarchyCodeExistance(int networkadmhieid, string hierarchyCode);
        NetworkAdminhierarchyViewModel GetNetworkHierarchyById(int networkadmhieid);
        Task<int?> GetIdByCodeAsync(string code);
        Task<List<NetworkAdminhierarchy>> GetAllNetworkHierarchyList();

    }
}
