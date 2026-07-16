using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IRebateTariffMappingRepository : IRepository<RebateTariffMapping>
    {
        Task<RebateTariffMappingViewModel> GetRebateTariffMappingById(long id);
        Task<IList<RebateTariffMappingViewModel>> GetAllRebateTariffMapping(BaseSearchShortParams paramsObj);
        Task<IList<RebateTariffMappingViewModel>> GetRebateTariffMappingByRebateId(long id);
        Task<RebateTariffMapping> GetById(long id);

    }
}
