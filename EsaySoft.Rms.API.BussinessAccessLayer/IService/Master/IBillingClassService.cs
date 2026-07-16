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
    public interface IBillingClassService
    {
        Task<BaseViewModel> SaveBillingClass(BillingClassViewModel billingClassViewModel);
        Task<IList<BillingClassViewModel>> GetAllBillingClass(BaseSearchShortParams paramsObj);
        Task<BillingClassViewModel> GetBillingClassById(int billingClassId);
        //Task<BaseViewModel> DeleteBillingClass(int billingClassId, int loggedInUser);
    }
}
