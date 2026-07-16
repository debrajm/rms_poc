using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IBillingClassRepository : IRepository<BillingClass>
    {
        IList<BillingClassViewModel> GetAllBillingClass(BaseSearchShortParams paramsObj);
        BillingClassViewModel GetBillingClassById(int billingClassId);
        Task<int> CheckBillingClassCodeExistance(int billingClassid, string classSysCode);
    }
}
