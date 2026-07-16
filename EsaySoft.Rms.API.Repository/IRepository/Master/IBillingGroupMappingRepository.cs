using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IBillingGroupMappingRepository : IRepository<BillingGroupMapping>
    {
        Task<IList<BillingGroupMappingViewModel>> GetAllBillingGroupMapping(BaseSearchShortParams paramsObj);
        Task<BillingGroupMappingViewModel> GetBillingGroupById(int id);
        Task<int> CheckBillingGroupMappingExists(long billingGroupId, int adminHierarchyID, int parentAdminID, int Billinggroupmappingid, int? supplytypeid);
        Task<IList<BillingGroupMappingViewModel>> GetBillingGroupMappingByAdminHierarchyId(int adminHierarchyId);
        Task<List<BillingGroupMappingInfoViewModel>> GetBillingGroupMappingByBillingGroupId(int billingGroupId);
    }
}
