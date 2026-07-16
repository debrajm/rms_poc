using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class NetworkAdminhierarchyService : INetworkAdminhierarchyService
    {
        private readonly ILogger<NetworkAdminhierarchyService> _logger;
        private readonly INetworkAdminhierarchyRepository _networkAdminhierarchyRepository;
        public NetworkAdminhierarchyService(INetworkAdminhierarchyRepository networkAdminhierarchyRepository, ILogger<NetworkAdminhierarchyService> logger)
        {
            _networkAdminhierarchyRepository = networkAdminhierarchyRepository;
            _logger = logger;
        }

        public async Task<IList<NetworkAdminhierarchyViewModel>> GetAllNetworkHierarchyForConsumer(int netadmhieid)
        {
            return _networkAdminhierarchyRepository.GetAllNetworkHierarchyForConsumer(netadmhieid);
        }

        public async Task<IList<NetworkAdminhierarchyViewModel>> GetAllNetworkHierarchyData()
        {
            return _networkAdminhierarchyRepository.GetAllNetworkHierarchyData();
        }
    }
}
