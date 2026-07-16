using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Security
{
    public interface IUserRoleRepository : IRepository<UserRole>
    {
        Task<UserRole> GetByUserIdAsync(int userId);

    }
}
