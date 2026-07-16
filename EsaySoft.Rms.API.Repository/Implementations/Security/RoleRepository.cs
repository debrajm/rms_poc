using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Security;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Security
{
    public class RoleRepository : Repository<Role>, IRoleRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        public RoleRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Role>> GetRolesAllAsync()
        {
            return await _dbContext.Roles.Where(s => s.RoleType != 1).ToListAsync();
        }

        public async Task<Role> GetByIdAsync(int roleId)
        {
            return await _dbContext.Roles.FirstOrDefaultAsync(x => x.RoleId == roleId);
        }
    }
}
