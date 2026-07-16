using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class StateRepository : Repository<State>, IStateRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public StateRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method to get all Banks
        /// </summary>
        /// <returns></returns>
        public async Task<List<State>> GetAllStates()
        {
            return await _dbContext.States.Where(s => s.IsActive && !s.IsDeleted).ToListAsync();
        }

        /// <summary>
        /// Method to get State by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<State> GetById(int id)
        {
            return await _dbContext.States.FindAsync(id);
        }
    }
}
