using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IBillingCycleRepository : IRepository<Billingcycle>
    {
        BillingCycleVM GetBillingCycleById(long billingCycleId);
        Task<IList<BillingCycleVM>> GetAllBillingCycles(BaseSearchShortParams paramsObj);
        Task<int> CheckBillingCycleSysCodeExistance(long billingCycleId, string billingCycleCode);
        Task<int?> GetIdByCodeAsync(string code);
    }
}
