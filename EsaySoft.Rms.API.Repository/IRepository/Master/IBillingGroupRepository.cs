using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public  interface IBillingGroupRepository : IRepository<Billinggroup>
    {
        Task<List<BillingGroupViewModel>> GetAllBillingGroup(BaseSearchShortParams paramsObj);

        Task<BillingGroupViewModel> GetBillingGroupById(int id);

        Task<long?> GetBillingGroupId(string billingGrpName);

        Task<List<BillingCycleViewModel>> GetAllBillingCycle();

        Task<int> CheckExistingGroupCode(string billingGrpCode, long id);

        Task<int> BillingGroupCountInGroupMapping(long id);
        Task<List<AllConsumerBillViewModel>> GetAllConsumerBillByBillGroupId(long billGroupId);

    }
}
