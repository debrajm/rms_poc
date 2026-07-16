using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class MeterreadingArchivalRepository: Repository<MeterreadingArchival>, IMeterreadingArchivalRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        protected readonly IGeneticDataProcessService _genericUtility;

        public MeterreadingArchivalRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
            _genericUtility = genericUtility;
        }
    }
}
