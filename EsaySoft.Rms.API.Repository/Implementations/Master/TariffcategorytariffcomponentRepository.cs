using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class TariffCategoryTariffComponentRepository : Repository<Tariffcategorytariffcomponent>, ITariffCategoryTariffComponentRepository
    {
        private readonly EsaysoftRmsContext _dbContext;

        public TariffCategoryTariffComponentRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tariffcategorytariffcomponent> GetById(long id)
        {
            if (id > 0)
            {
                var _data = await _dbContext.Tariffcategorytariffcomponents.Include(s => s.Tariffcomponentcategoryrateslabs).ThenInclude(s => s.Rateslabdetails)
                                   .Where(x => x.Id == id && x.IsActive == true && x.IsDeleted == false).AsNoTracking().FirstOrDefaultAsync();
                return _data;
            }
            else
                return null;
        }
    }
}
