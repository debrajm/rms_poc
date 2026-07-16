using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IRebateMasterRepository : IRepository<RebateMaster>
    {
        Task<RebateMasterViewModel> GetRebateMasterId(long id);
        Task<IList<RebateMasterViewModel>> GetAllRebateMaster(BaseSearchShortParams paramsObj);
        Task<IList<RebateMasterViewModel>> GetRebateByBasedOnId(int basedOnId);
        Task<int> CheckRebateMasterCodeExistance(long lngRebateMasterId, string RebateSysCode);
        Task<int> CheckRebateSlabCodeExistance(long lngRebateMasterId, string RebateSlabCode);
        Task<RebateSlabViewModel> GetRebateSlabBySlabId(long RebateSlabId, long RebateMasterId);
        Task<bool> IsUsedForBilling(long rebateId);
        Task<RebateMaster?> GetRebateByIdWithSlabs(long id);
    }
}
