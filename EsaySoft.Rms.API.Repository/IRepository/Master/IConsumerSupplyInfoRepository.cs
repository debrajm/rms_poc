using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConsumerSupplyInfoRepository : IRepository<ConsumerSupplyInfo>
    {
        Task<ConsumerSupplyInfo?> GetById(long consumerSupplyInfoId);
        Task<ConsumerSupplyInfo?> GetByConsumerId(long consumerId);
        Task<ConsumerTariffDataViewModel> GetConsumerTariffInfoByConsumerNo(string consumerNo);
        Task<(List<Consumer360ConsumerSupplyViewModel>,int)> GetConsumer360TariffDetails(Consumer360SearchParam  consumer360SearchParam);
    }
}
