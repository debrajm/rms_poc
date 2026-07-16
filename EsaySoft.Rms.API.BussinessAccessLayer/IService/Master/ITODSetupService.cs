using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ITODSetupService
    {
        Task<BaseViewModel> SaveTODSetup(TODSetupDataViewModel todSetupModel);

        Task<(List<TODSetupDataViewModel>, int)> GetAllTODSetup(BaseSearchShortParams paramsObj);
        Task<TODSetupViewModel> GetTODSetupById(int id);
        Task<BaseViewModel> SaveTODSetupDetail(TODSetupDetailViewModel detailViewModel);
    }
}