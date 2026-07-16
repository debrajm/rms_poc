using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IFinyearSetupService
    {
        Task<BaseViewModel> SaveFinyearSetup(FinyearSetupViewModel finyearsetupviewmodel);
        Task<IList<FinyearSetupViewModel>> GetAllFinyearSetup(BaseSearchShortParams paramsObj);
        Task<FinyearSetupViewModel> GetFinyearSetupById(int finyearSetupId);
        Task<BaseViewModel> DeleteFinyearSetup(int finyearSetupId, int loggedInUser);
    }
}
