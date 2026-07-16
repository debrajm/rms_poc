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
    public interface IBillValidationSetupService
    {
        Task<BaseViewModel> SaveBillValidationSetup(BillValidationSetupViewModel billvalidationViewModel);
        Task<BillValidationSetupTariffCategory> GetBillValidationById(int Id);
        Task<IList<BillValidationSetupTariffCategory>> GetAllBillValidation(BaseSearchShortParams paramsObj);
    }
}
