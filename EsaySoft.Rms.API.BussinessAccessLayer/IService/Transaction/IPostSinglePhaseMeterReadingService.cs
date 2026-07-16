using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface IPostSinglePhaseMeterReadingService
    {
        Task<BaseViewModel> PostSinglePhaseMeterReading(SPMeterReading spmeterreading);
    }
}
