using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IRateSlabService
    {
        Task<BaseViewModel> SaveRateSlab(RateSlabViewModel rateSlabViewModel);
        Task<IList<RateSlabViewModel>> GetAllRateSlab(BaseSearchShortParams paramsObj);
        Task<RateSlabViewModel> GetRateSlabById(int rateSlabId);
        Task<BaseViewModel> DeleteRateSlab(int rateslabId, int loggedInUser);
        Task<IList<RateSlabViewModel>> GetAllRateSlabUntagg(BaseSearchShortParams paramsObj);
    }
}
