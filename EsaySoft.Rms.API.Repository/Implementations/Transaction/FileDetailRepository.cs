using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class FileDetailRepository : Repository<FileDetail>, IFileDetailRepository
    {
        private readonly EsaysoftRmsContext _context;
        protected readonly IGeneticDataProcessService _genericUtility;

        public FileDetailRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService) : base(dbContext)
        {
            _context = dbContext;
            _genericUtility = geneticDataProcessService;
        }
    }
}
