using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConsumerTariffCategorySupplyTypeRepository : IRepository<Consumertariffcategorysupplytype>
    {
        Task<Consumertariffcategorysupplytype> GetConsumertariffcategorysupplytypeByConsumerId(long consumerId);
        Task<Dictionary<long, ConsumerSupplyInfoViewModel>> GetConsumerTariffCategorySupplyTypeAsync(List<long> consumerIds);
    }
}
