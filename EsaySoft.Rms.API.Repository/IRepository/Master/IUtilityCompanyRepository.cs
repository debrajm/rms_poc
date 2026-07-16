using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IUtilityCompanyRepository : IRepository<UtilityCompany>
    {
        Task<UtilityCompany> GetById(int id);

        Task<List<UtilityCompanyViewModel>> GetAllUtilityCompany();

        Task<bool> IsDuplicateCode(string code, int id);

        Task<bool> IsDuplicateName(string name, int id);
    }
}