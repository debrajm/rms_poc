using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.NCMS;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Repository.Implementations.NCMS
{
    public class ServiceVerificationRepository: Repository<ServiceVerification>, IServiceVerificationRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly ILogger _logger;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ServiceVerificationRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }
    }
}
