using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Security
{
    public interface IUserWiseAdminHierarchyRepository : IRepository<UserWiseAdminHierarchy>
    {
        Task<List<UserWiseAdminHierarchy>> GetByUserIdAsync(int userId);
    }
}
