using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConsumerChangeHistoryRepository : IRepository<ConsumerChangeHistory>
    {
        Task<(List<Consumer360ConsumerChangeViewModel>,int count)> GetConsumerChangeHistoryDetails(Consumer360SearchParam searchParam);
    }
}
