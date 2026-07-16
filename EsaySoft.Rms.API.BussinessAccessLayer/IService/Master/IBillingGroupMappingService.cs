using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IBillingGroupMappingService
    {
        Task<BaseViewModel> SaveBillingGroupMapping(List<BillingGroupMappingViewModel> lstbillingviewmodel);
        Task<BillingGroupMappingViewModel> GetBillingGroupById(int id);
        Task<IList<BillingGroupMappingViewModel>> GetAllBillingGroupMapping(BaseSearchShortParams paramsObj);
        Task<BaseViewModel> DeleteBillingGroupMapping(int id, string loggedInUser);
        Task<IList<BillingGroupMappingViewModel>> GetBillingGroupMappingByAdminHierarchyId(int adminHierarchyId);
    }
}
