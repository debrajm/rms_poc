using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ITariffComponentRepository : IRepository<Tariffcomponent>
    {
        IList<TariffComponentViewModel> GetAllTariffComponent(BaseSearchShortParams paramsObj);
        TariffComponentViewModel GetTariffComponentById(long tariffComponentId);
        Task<int> CheckTariffComponentCodeExistance(long tariffComponentId, string tariffComponentCode);
        Task<IList<TariffCategoryTariffComponentViewModel>> GetRecordsByTariffComponnetId(long id);
        Task<IList<TariffComponentCategoryRateslabViewModel>> GetRatesLabByComponentID(long id);
        Task<IList<RebateTariffMappingViewModel>> GetRebateTariffMappingByComponentID(long id);
        Task<Tariffcomponent> GetById(long id);
        Task<int> CheckTariffComponentTODMapping(long componentId, int todSetupId, int uomId);
    }
}
