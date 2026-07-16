using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class TariffArchivalRepository : Repository<Tariffarchival>, ITariffArchivalRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        public TariffArchivalRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
