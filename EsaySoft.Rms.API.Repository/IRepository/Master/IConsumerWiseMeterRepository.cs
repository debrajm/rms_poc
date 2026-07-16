using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConsumerWiseMeterRepository : IRepository<ConsumerWiseMeter>
    {
        Task<ConsumerWiseMeter?> GetById(long consumerWiseMeterId);
        Task<ConsumerMeterDataInfoViewModel> GetConsumerMeterInfoByConsumerNo(string consumerNo);
    }
}
