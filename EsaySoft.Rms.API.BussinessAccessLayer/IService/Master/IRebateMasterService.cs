using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IRebateMasterService
    {
        Task<BaseViewModel> SaveRebateMaster(List<RebateMasterViewModel> lstrebatemasterviewmodel);
        Task<RebateMasterViewModel> GetRebateMasterId(long id);
        Task<IList<RebateMasterViewModel>> GetAllRebateMaster(BaseSearchShortParams paramsObj);
        Task<BaseViewModel> DeleteRebateMasterById(long Id);
        Task<IList<RebateMasterViewModel>> GetRebateByBasedOnId(int basedOnId);
        Task<BaseViewModel> DeleteRebateSlabBySlabID(long SlabId, long RebateMasterId);
        Task<BaseViewModel> SaveRebate(RebateMasterViewModel rebateViewModel);
    }
}
