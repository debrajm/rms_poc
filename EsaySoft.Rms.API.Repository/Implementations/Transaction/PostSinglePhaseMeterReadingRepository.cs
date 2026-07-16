using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class PostSinglePhaseMeterReadingRepository : Repository<Meterdataparser>, IPostSinglePhaseMeterReadingRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        public PostSinglePhaseMeterReadingRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
