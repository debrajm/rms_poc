using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerTransferInfoRepository : Repository<ConsumerTransferInfo>, IConsumerTransferInfoRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ConsumerTransferInfoRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method to get consumer transfer info by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ConsumerTransferInfo?> GetById(long id)
        {
            return await _dbContext.ConsumerTransferInfos.Where(x => x.Id == id).FirstOrDefaultAsync();
        }
    }
}