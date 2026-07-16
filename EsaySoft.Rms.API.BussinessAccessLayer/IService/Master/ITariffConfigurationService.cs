using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ITariffConfigurationService
    {
        Task<BaseViewModel> SaveOldTariffConfiguration(TariffConfigurationOldViewModel tariffConfigurationViewModel);
        Task<TariffConfigurationOldViewModel> GetOldTariffConfigurationById(int tariffCat);

        Task<List<PaymentPrecedenceViewModel>> GetPaymentSequenceByCategoryId(int tariffCategoryId);
        Task<BaseViewModel> SavePaymentPrecedence(List<PaymentPrecedenceViewModel> paymentPrecedenceViewModels);

        Task<(List<TariffConfigurationListViewModel>, int totalCount)> GetAllTariffConfigurations(BaseSearchShortParams paramObj);

        Task<List<TariffConfigurationComponentViewModel>> GetTariffCategoryComponentList(int tariffCategoryId);

        Task<List<TariffConfigurationComponentViewModel>> GetPendingTariffComponentList(int tariffCategoryId);
        Task<BaseViewModel> SaveTariffConfiguration(TariffConfigurationViewModel tariffConfigurationViewModel);
        Task<TariffConfigurationViewModel> GetTariffConfigurationInfoById(long id);
    }
}
