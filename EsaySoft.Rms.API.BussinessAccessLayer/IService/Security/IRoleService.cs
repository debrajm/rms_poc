using EsaySoft.Rms.API.DataAccessLayer.Models.Security;

namespace EsaySoft.Rms.API.Service.IService.Security
{
    public interface IRoleService
    {
        Task<List<Role>> GetRolesAllAsync();
        Task<Role> GetByIdAsync(int roleId);
    }
}
