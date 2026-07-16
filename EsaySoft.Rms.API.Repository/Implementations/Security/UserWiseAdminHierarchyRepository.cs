using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Security;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Security
{
    public class UserWiseAdminHierarchyRepository : Repository<UserWiseAdminHierarchy>, IUserWiseAdminHierarchyRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public UserWiseAdminHierarchyRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = geneticDataProcessService;
        }

        public async Task<List<UserWiseAdminHierarchy>> GetByUserIdAsync(int userId)
        {
            return await _dbContext.UserWiseAdminHierarchies
                                   .Where(x => x.UserId == userId)
                                   .ToListAsync();
        }
    }
}
