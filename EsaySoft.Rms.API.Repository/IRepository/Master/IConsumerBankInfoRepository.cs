using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConsumerBankInfoRepository : IRepository<ConsumerBankInfo>
    {
        Task<ConsumerBankInfo?> GetById(long id);
    }
}
