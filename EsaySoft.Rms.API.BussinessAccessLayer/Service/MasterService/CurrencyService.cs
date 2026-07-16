using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class CurrencyService : ICurrencyService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly ICurrencyRepository _currencyRepository;

        public CurrencyService(ISignedInUserService signedInUserService, ICurrencyRepository currencyRepository)
        {
            _signedInUserService = signedInUserService;
            _currencyRepository = currencyRepository;
        }

        /// <summary>
        /// Method for Get All Currencies
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<List<CurrencyViewModel>> GetAllCurrencies()
        {
            return await _currencyRepository.GetAllCurrencies();
        }
    }
}
