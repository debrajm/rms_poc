using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Security
{
    public interface IRoleRepository : IRepository<Role>
    {
        Task<List<Role>> GetRolesAllAsync();
        Task<Role> GetByIdAsync(int roleId);
    }
}
