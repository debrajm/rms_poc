using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class IntegrationAPIDetailRepository : Repository<IntegrationAPIDetail>, IIntegrationAPIDetailRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _geneticDataProcessService;

        public IntegrationAPIDetailRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService) : base(dbContext)
        {
            _dbContext = dbContext;
            _geneticDataProcessService = geneticDataProcessService;
        }

        public async Task<IntegrationAPIDetail?> GetDataByIntegrationCodeAsync(string integrationCode)
        {
            return await _dbContext.IntegrationAPIDetails.FirstOrDefaultAsync(i => i.IntegrationCode == integrationCode);
        }
    }
}
