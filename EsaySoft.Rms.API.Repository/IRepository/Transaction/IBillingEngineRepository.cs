using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IBillingEngineRepository
    {
        Task<List<Rateslabdetail>> GetAllActiveRateSlabDetailsAsync(CancellationToken cancellationToken = default);
        Task<List<Tariffcomponentcategoryrateslab>> GetTariffComponentCategoryRateSlabsAsync(CancellationToken cancellationToken);
        Task<List<Lookup>> GetAllLookupAsync(CancellationToken cancellationToken);
        Task<List<TariffRebateVM>> GetAllTariffRebatesAsync(CancellationToken cancellationToken);
        Task<List<RebateTariffMappingVM>> GetAllComponentRebateAsync(int monthId, CancellationToken cancellationToken);
        Task<List<Meterreading>> GetAllMeterReadingAsync(int monthId, int yearId, CancellationToken cancellationToken);
        Task<List<ConsumerUnitDto>> GetAllConsumerUnitsAsync(int monthId, int yearId, int adminHierarchyId, int billGroupId,int consumerId, CancellationToken cancellationToken);
        Task<HashSet<long>> GetAllExistingBillConsumersAsync(int monthId, int yearId, CancellationToken cancellationToken);
        Task<Dictionary<long, decimal>> GetAllArearsAsync(int monthId, int yearId, CancellationToken cancellationToken);
        Task<Dictionary<long, decimal>> GetAllAdvanceAmountsAsync(int monthId, int yearId, CancellationToken cancellationToken);
        Task<Dictionary<long?, int?>> GetAllConsumersTariff(CancellationToken cancellationToken);
        Task<List<RateChartModelViewModel>> GetAllRateChartsAsync(CancellationToken cancellationToken);
        long GetComponentAsync(int rateSlabId, int tariffCategoryId);
        decimal? GetUnitPriceAsync(int rateSlabId, long tariffComponentId);
        Task BulkInsertBillGenerationAsync(List<BillingHeader> headers, int BatchSize);
        Task<BatchProcessInfo> SaveBatchProcessInfoAsync(int? billGroupId, int? yearId, int? monthId, string utilityType, string fileNamePrefix, CancellationToken cancellationToken);
        Task<BatchProcessInfo> UpdateBatchProcessInfoAsync(BatchProcessInfo batchInfo, bool isSuccess, long totalInserted, long totalRecord,
                                                                long elapsedTime, double totalMinutes, string message = null, CancellationToken cancellationToken = default);
        decimal? GetUnitPercentageAsync(int rateSlabId, long tariffComponentId);
        Task<List<TariffCategoryViewModel>> GetAllTariffCategoriesAsync(CancellationToken cancellationToken = default);
    }
}
