using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class ManualMeterReadingRepository : Repository<Meterreading>, IManualMeterReadingRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly ILogger _logger;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        public ManualMeterReadingRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            //_logger = logger;
            _genericMethodUtility = genericMethodUtility;

        }

        public async Task<Meterreading> GetMeterreadingAsync(int finyearid, int finyeardetailid, string meterId)
        {
            return await _dbContext.Meterreadings.Where(s => s.Finyeardetailid == finyeardetailid && s.Finyearid == finyearid && s.Meterid == meterId && s.IsActive).FirstOrDefaultAsync();
        }

        public async Task<List<Meterreading>> GetMeterreadingForPastAsync(int finyearid, int finyeardetailid, string meterId)
        {
            var _finyearDetails = await _dbContext.FinancialYearDetails.Where(s => s.Finyearid == finyearid && s.Id == finyeardetailid).FirstOrDefaultAsync();
            DateTime startDate = new DateTime(_finyearDetails.Startdate.Year, _finyearDetails.Startdate.Month, 1);
            return await _dbContext.Meterreadings.Where(s => s.Metercurrentreadingddate <= DateTime.SpecifyKind(startDate, DateTimeKind.Utc)
                                                            && s.Meterid == meterId && s.IsActive).ToListAsync();
        }

        public async Task<Meterreading> GetMeterreadingById(long id)
        {
            return await _dbContext.Meterreadings.Where(s => s.Meterreadingid == id).FirstOrDefaultAsync();
        }

        public async Task<List<Meterreading>> GetPendingMeterReadingData()
        {
            return await _dbContext.Meterreadings.Where(s => s.Validationstatus == 0 && s.IsActive).OrderBy(s=> s.CreatedOn).Take(100).ToListAsync();
        }
    }
}
