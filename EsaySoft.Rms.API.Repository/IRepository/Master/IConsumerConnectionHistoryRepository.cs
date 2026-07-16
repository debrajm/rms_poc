using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConsumerConnectionHistoryRepository : IRepository<ConsumerConnectionHistory>
    {
        Task<ConsumerConnectionHistory> GetLatestConsumerConnectionStatus(long consumerInfoId);

        Task<(List<Consumer360ConnectionHistoryViewModel>, int count)> GetConsumerConnectionHistoryDetails(Consumer360SearchParam searchParam);
    }
}
