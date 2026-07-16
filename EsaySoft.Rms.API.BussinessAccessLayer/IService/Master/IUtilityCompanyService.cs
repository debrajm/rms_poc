using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IUtilityCompanyService
    {
        Task<List<UtilityCompanyViewModel>> GetAllUtilityCompany();

        Task<BaseViewModel> SaveUtilityCompanyInfo(UtilityCompanyViewModel model);
    }
}
