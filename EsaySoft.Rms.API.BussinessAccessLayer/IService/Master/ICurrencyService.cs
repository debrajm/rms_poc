using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ICurrencyService
    {
        Task<List<CurrencyViewModel>> GetAllCurrencies();
    }
}
