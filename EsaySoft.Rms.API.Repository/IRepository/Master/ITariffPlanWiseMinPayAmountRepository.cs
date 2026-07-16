using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ITariffPlanWiseMinPayAmountRepository : IRepository<TariffPlanWiseMinPayAmount>
    {
        Task<TariffPlanWiseMinPayAmount> GetTariffPlanWiseMinPayAmountByTariffCategoryId(int tariffCategoryId);

        Task<TariffPlanWiseMinPayAmount> GetTariffPlanWiseMinPayAmountById(long id);
    }
}
