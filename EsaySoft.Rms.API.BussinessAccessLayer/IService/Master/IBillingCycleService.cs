using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IBillingCycleService
    {
        Task<BaseViewModel> SaveBillingCycle(BillingCycleVM billingCycleViewModel);
        Task<IList<BillingCycleVM>> GetAllBillingCycles(BaseSearchShortParams paramsObj);
        Task<BillingCycleVM> GetBillingCycleById(long billingClassId);

        Task<BaseViewModel> DeleteBillingCycle(long billingCycleId, int loggedInUser);

    }
}
