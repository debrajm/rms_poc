using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class DataCounterRepository : Repository<DataCounter>, IDataCounterRepository
    {
        private readonly EsaysoftRmsContext _dbContext;

        public DataCounterRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DataCounter?> GetDataCounter(string profile)
        {
            return await _dbContext.DataCounters.Where(x => x.Table == "meterreading" && x.Profile!.ToLower() == profile.ToLower()).OrderByDescending(y=>y.CreatedOn).FirstOrDefaultAsync();
        }
    }
}
