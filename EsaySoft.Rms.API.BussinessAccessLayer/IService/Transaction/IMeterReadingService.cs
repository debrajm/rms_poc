using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface IMeterReadingService
    {
        //Task<BaseViewModel> MeterRadingDataPosting(string utilityType);
        Task<(bool Success, string Message)> MeterRadingDataPosting();
        Task<ApiResponse<long>> SaveManualMeterReading(ManualMeterReadingGASViewModel manualMeterEntryGasViewModel);
        Task<MeterReadingDTO> GetManualMeterReding(bool isConsumer, string searchNumber, int finyearid, int finyeardetailid);
        Task<TransTConsumptionMonthlyModelResult> SaveMeterReadingsAsync(List<TransTConsumptionMonthlyModel> data);
    }
}
