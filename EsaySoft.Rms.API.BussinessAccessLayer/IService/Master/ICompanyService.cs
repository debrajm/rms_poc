using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ICompanyService
    {
        Task<CompanyViewModel> GetCompany(int companyId);
        Task<CompanyViewModel> GetCompanyById();
        Task<BaseViewModel> SaveCompany(CompanyViewModel model, IFormFile? logoFile);
    }
}
