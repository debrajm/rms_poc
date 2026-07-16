using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class PersonRepository : Repository<Person>, IPersonRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly ILogger _logger;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        public PersonRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<Person?> GetById(long personId)
        {
            return await _dbContext.Persons.Where(p => p.PersonId == personId).FirstOrDefaultAsync();
        }


        public async Task BulkInsertAsync(List<Person> buffer, BulkConfig bulkConfig, CancellationToken cancellationToken)
        {
            await _dbContext.BulkInsertAsync(buffer, bulkConfig, null, null, cancellationToken);
        }
    }
}
