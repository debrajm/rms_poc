using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Job;

namespace EsaySoft.Rms.API.Repository.Implementations.Job
{
    public class MeterdataparserRepository: Repository<Meterdataparser>,  IMeterdataparserRepository
    {
        private readonly EsaysoftRmsContext _dbContext;

        public MeterdataparserRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
