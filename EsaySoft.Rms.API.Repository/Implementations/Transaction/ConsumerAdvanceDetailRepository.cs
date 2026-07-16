using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class ConsumerAdvanceDetailRepository : Repository<ConsumerAdvanceDetail>, IConsumerAdvanceDetailRepository
    {
        private readonly EsaysoftRmsContext _context;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ConsumerAdvanceDetailRepository(EsaysoftRmsContext context, IGeneticDataProcessService genericMethodUtility) : base(context)
        {
            _context = context;
            _genericMethodUtility = genericMethodUtility;
        }
    }
}
