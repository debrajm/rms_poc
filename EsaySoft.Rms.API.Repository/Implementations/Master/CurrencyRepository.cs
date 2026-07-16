using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class CurrencyRepository : Repository<Currency>, ICurrencyRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public CurrencyRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        /// <summary>
        /// Method for getting all currencies
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<List<CurrencyViewModel>> GetAllCurrencies()
        {
           var _data = await (from currency in _dbContext.Currencies
                              select new CurrencyViewModel
                              {
                                  CurrencyId = currency.CurrencyId,
                                  CurrencyCountry = currency.CurrencyCountry,
                                  CurrencyCode = currency.CurrencyCode,
                                  CurrencyDescription = currency.CurrencyDescription,
                                  CurrencySymbol = currency.CurrencySymbol,
                                  SubCurrencyUnit = currency.SubCurrencyUnit,
                                  SubCurrencyValue = currency.SubCurrencyValue
                              }).ToListAsync();
            return _data;
        }
    }
}
