using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class CalendarYearMasterRepository : Repository<Calendaryearmaster>, ICalendarYearMasterRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        public CalendarYearMasterRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Calendaryearmaster>> GetCalendaryearmasters()
        {
            return await _dbContext.Calendaryearmasters.ToListAsync();
        }

        
    }
}
