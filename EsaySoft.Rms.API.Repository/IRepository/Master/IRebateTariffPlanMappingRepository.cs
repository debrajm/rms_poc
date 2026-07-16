using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IRebateTariffPlanMappingRepository : IRepository<RebateTariffPlanMapping>
    {
        Task<IList<RebateTariffPlanMappingViewModel>> GetRebateTariffPlanMappingByTariffPlanId(long id);

        Task<RebateTariffPlanMapping> GetById(long id);
    }
}
