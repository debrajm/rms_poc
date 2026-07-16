using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ICompanyRepository : IRepository<Company>
    {
        Task<Company> GetCompany(int id);
        Task<CompanyViewModel> GetCompanyById(int id);
        Task<Company> GetById(int id);
    }
}
