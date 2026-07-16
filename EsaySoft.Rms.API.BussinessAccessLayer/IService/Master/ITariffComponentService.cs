using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ITariffComponentService
    {
        Task<BaseViewModel> SaveTariffComponent(TariffComponentViewModel tariffcomponentviewmodel);
        Task<IList<TariffComponentViewModel>> GetAllTariffComponent(BaseSearchShortParams paramsObj);
        Task<TariffComponentViewModel> GetTariffComponentById(long tariffComponentId);
        Task<BaseViewModel> DeleteTariffComponent(long tariffComponentId, int loggedInUser);
    }
}
