using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class LanguageRepository : Repository<Language>, ILanguageRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public LanguageRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<List<Language>> GetAllLanguagesAsync()
        {
            var languages = await _dbContext.Languages.Where(s => s.IsDeleted == false).OrderBy(s => s.LanguageCode).ToListAsync();
            return languages;
        }
    }

}
