using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IBillingGroupService
    {
        Task<List<BillingGroupViewModel>> GetAllBillingGroup(BaseSearchShortParams paramsObj);

        Task<BillingGroupViewModel> GetBillingGroupById(int id);

        Task<List<BillingCycleViewModel>> GetAllBillingCycle();

        Task<BaseViewModel> SaveBillingGroup(BillingGroupViewModel billingviewmodel);
        Task<BaseViewModel> DeleteBillingGroup(long billingGroupId, int loggedInUser);
    }
}
