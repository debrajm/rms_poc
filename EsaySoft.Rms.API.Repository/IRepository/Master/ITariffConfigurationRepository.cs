using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ITariffConfigurationRepository : IRepository<Tariffcategorytariffcomponent>
    {
        Task<TariffConfigurationOldViewModel> GetTariffConfigurationById(int tariffCategoryId);


        Task<(List<TariffConfigurationListViewModel>, int totalCount)> GetAllTariffConfigurations(BaseSearchShortParams paramObj);

        Task<List<TariffConfigurationComponentViewModel>> GetTariffCategoryComponentList(int tariffCategoryId);

        Task<List<TariffConfigurationComponentViewModel>> GetPendingTariffComponentList(int tariffCategoryId);

        Task<TariffConfigurationViewModel> GetTariffConfigurationInfoById(long id);
    }
}
