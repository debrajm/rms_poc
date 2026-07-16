using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface IManualMeterReadingService
    {
        Task<BaseViewModel> SaveManualMeterReadingOld(ManualMeterReadingViewModel manualmeterreadingviewmodel);
        Task<DataCounterModel?> GetMeterDataCounter(string profile);
        Task<bool> SaveMeterDataCounter(DataCounterModel meterDataCounterModel);
    }
}
