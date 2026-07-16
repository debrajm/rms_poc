using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class TemptransbillarchivalRepository : Repository<TemptransbillArchival>, ITemptransbillarchivalRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public TemptransbillarchivalRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = geneticDataProcessService;
        }
    }
}
