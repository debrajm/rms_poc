using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class CityRepository : Repository<City>, ICityRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public CityRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method to get all Cities
        /// </summary>
        /// <returns></returns>
        public async Task<List<City>> GetAllCities()
        {
            return await _dbContext.Citys.Where(s => s.IsActive && !s.IsDeleted).ToListAsync();
        }

        /// <summary>
        /// Method to get City by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<City> GetById(int id)
        {
            return await _dbContext.Citys.FindAsync(id);
        }
    }
}
