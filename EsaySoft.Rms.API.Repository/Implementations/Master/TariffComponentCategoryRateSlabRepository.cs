using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class TariffComponentCategoryRateSlabRepository : Repository<Tariffcomponentcategoryrateslab>, ITariffComponentCategoryRateSlabRepository
    {

        private readonly EsaysoftRmsContext _dbContext;
        public TariffComponentCategoryRateSlabRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }


    }
}
