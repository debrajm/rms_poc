using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerBankInfoRepository : Repository<ConsumerBankInfo>, IConsumerBankInfoRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ConsumerBankInfoRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method to get ConsumerBankInfo by consumerWiseMeterId
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ConsumerBankInfo?> GetById(long id)
        {
            return await _dbContext.ConsumerBankInfos.Where(s => s.Id == id).FirstOrDefaultAsync();  
        }
    }
}
