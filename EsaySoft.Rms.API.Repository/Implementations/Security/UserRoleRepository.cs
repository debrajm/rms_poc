using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Security;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Security
{
    public class UserRoleRepository : Repository<UserRole>, IUserRoleRepository
    {
        private readonly EsaysoftRmsContext _dbContext;

        public UserRoleRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserRole> GetByUserIdAsync(int userId)
        {
            return await _dbContext.UserRoles.Include(s=> s.Role).FirstOrDefaultAsync(x => x.UserId == userId);
        }

    }
}
