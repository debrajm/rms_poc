using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using Microsoft.Extensions.DependencyInjection;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class LocationWiseProcessSummaryService : ILocationWiseProcessSummaryService
    {
        private readonly ILocationWiseProcessSummaryRepository _locationWiseProcessSummaryRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly int _maxDegreeOfParallelism;
        private readonly int _bulkBatchSize;
        private readonly IFinancialYearRepository _financialYearRepository;
        private readonly IConsumerBillingSummaryRepository _consumerBillingSummaryRepository;
        private readonly IConsumerBillingSummaryService _consumerBillingSummaryService; 

        public LocationWiseProcessSummaryService(ILocationWiseProcessSummaryRepository locationWiseProcessSummary, ISignedInUserService signedInUserService, IServiceScopeFactory scopeFactory,
                                                IFinancialYearRepository financialYearRepository, IConsumerBillingSummaryRepository consumerBillingSummaryRepository,
                                                IConsumerBillingSummaryService consumerBillingSummaryService)
        {
            _locationWiseProcessSummaryRepository = locationWiseProcessSummary;
            _signedInUserService = signedInUserService;
            _scopeFactory = scopeFactory;
            _financialYearRepository = financialYearRepository;
            
            _maxDegreeOfParallelism = 4;
            _bulkBatchSize = 500;
            _consumerBillingSummaryRepository = consumerBillingSummaryRepository;
            _consumerBillingSummaryService = consumerBillingSummaryService;
        }

        /// <summary>
        /// Method for executing the counter update summary
        /// </summary>
        /// <returns></returns>
        public async Task ExecuteCounterUpdateSummary()
        {
            await GeneratePendingLocationWiseSummary();
            await _consumerBillingSummaryService.UpdateConsumerStatus();
            await _consumerBillingSummaryService.ExecuteConsumerBillingSummaryInfo();
        }

        #region Private Methods

        /// <summary>
        /// Method for generating pending location wise summary
        /// </summary>
        /// <returns></returns>
        private async Task GeneratePendingLocationWiseSummary()
        {
            var finyearDetails = await _financialYearRepository.GetFinancialYearDetails();
            if (finyearDetails == null || !finyearDetails.Any())
                return;

            //var monthsToProcess = finyearDetails.Where(m => !m.IsProcessed).ToArray();
            var monthsToProcess = finyearDetails.ToArray();
            if (!monthsToProcess.Any())
                return;

            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = _maxDegreeOfParallelism };

            await Parallel.ForEachAsync(monthsToProcess, parallelOptions, async (month, ct) =>
            {
                using var scope = _scopeFactory.CreateScope();
                var _locationRepo = scope.ServiceProvider.GetRequiredService<ILocationWiseProcessSummaryRepository>();
                var _finyearRepo = scope.ServiceProvider.GetRequiredService<IFinancialYearRepository>();

                var utcNow = DateTime.UtcNow;

                var data = await _locationRepo.GetLocationWiseProcessSummaryAsync(month.Finyearid, month.Id, month.Startdate);
                if (data == null || !data.Any())
                    return;

                var existingData = await _locationRepo.GetLocationWiseProcessSummaryByMonthId(month.Id);

                var existingByKey = new Dictionary<string, LocationWiseProcessSummary>();
                if (existingData != null)
                {
                    foreach (var ex in existingData)
                    {
                        var key = $"{ex.AdminHierarchyId}|{ex.FinyearId}|{ex.FinyearDetailId}|{ex.BillingGroupId}|{ex.CategoryId}|{ex.TariffId}";
                        if (!existingByKey.ContainsKey(key))
                            existingByKey[key] = ex;
                    }
                }

                var toInsert = new List<LocationWiseProcessSummary>();
                var toUpdate = new List<LocationWiseProcessSummary>();

                foreach (var item in data)
                {
                    var key = $"{item.AdminHierarchyId}|{item.FinyearId}|{item.FinyearDetailId}|{item.BillingGroupId}|{item.CategoryId}|{item.TariffId}";

                    if (existingByKey.TryGetValue(key, out var existingItem))
                    {
                        // Compare and update only when values changed
                        var changed = false;

                        if (!Equals(existingItem.ActiveConsumerCount, item.ActiveConsumerCount)) { existingItem.ActiveConsumerCount = item.ActiveConsumerCount; changed = true; }
                        if (!Equals(existingItem.TempDisconnectConsumerCount, item.TempDisconnectConsumerCount)) { existingItem.TempDisconnectConsumerCount = item.TempDisconnectConsumerCount; changed = true; }
                        if (!Equals(existingItem.PermDisconnetConsumerCount, item.PermDisconnetConsumerCount)) { existingItem.PermDisconnetConsumerCount = item.PermDisconnetConsumerCount; changed = true; }
                        if (!Equals(existingItem.TotalReadingReceiveCount, item.TotalReadingReceiveCount)) { existingItem.TotalReadingReceiveCount = item.TotalReadingReceiveCount; changed = true; }
                        if (!Equals(existingItem.TotalValidReadingCount, item.TotalValidReadingCount)) { existingItem.TotalValidReadingCount = item.TotalValidReadingCount; changed = true; }
                        if (!Equals(existingItem.TotalInValidReadingCount, item.TotalInValidReadingCount)) { existingItem.TotalInValidReadingCount = item.TotalInValidReadingCount; changed = true; }
                        if (!Equals(existingItem.TotalConsumerUnit, item.TotalConsumerUnit)) { existingItem.TotalConsumerUnit = item.TotalConsumerUnit; changed = true; }
                        if (!Equals(existingItem.TotalBilledConsumerCount, item.TotalBilledConsumerCount)) { existingItem.TotalBilledConsumerCount = item.TotalBilledConsumerCount; changed = true; }
                        if (!Equals(existingItem.TotalValidBillConsumerCount, item.TotalValidBillConsumerCount)) { existingItem.TotalValidBillConsumerCount = item.TotalValidBillConsumerCount; changed = true; }
                        if (!Equals(existingItem.TotalInvalidBillConsumerCount, item.TotalInvalidBillConsumerCount)) { existingItem.TotalInvalidBillConsumerCount = item.TotalInvalidBillConsumerCount; changed = true; }
                        if (!Equals(existingItem.TotalUnBilledCounsumerCount, item.TotalUnBilledCounsumerCount)) { existingItem.TotalUnBilledCounsumerCount = item.TotalUnBilledCounsumerCount; changed = true; }
                        if (!Equals(existingItem.TotalBilledAmount, item.TotalBilledAmount)) { existingItem.TotalBilledAmount = item.TotalBilledAmount; changed = true; }
                        if (!Equals(existingItem.FullPaidConsumerCount, item.FullPaidConsumerCount)) { existingItem.FullPaidConsumerCount = item.FullPaidConsumerCount; changed = true; }
                        if (!Equals(existingItem.PartialPaidConsumerCount, item.PartialPaidConsumerCount)) { existingItem.PartialPaidConsumerCount = item.PartialPaidConsumerCount; changed = true; }
                        if (!Equals(existingItem.TotalReceiveAmount, item.TotalReceiveAmount)) { existingItem.TotalReceiveAmount = item.TotalReceiveAmount; changed = true; }
                        if (!Equals(existingItem.DefaulterCount, item.DefaulterCount)) { existingItem.DefaulterCount = item.DefaulterCount; changed = true; }
                        if (!Equals(existingItem.TotalDefaulterAmount, item.TotalDefaulterAmount)) { existingItem.TotalDefaulterAmount = item.TotalDefaulterAmount; changed = true; }

                        if (changed)
                        {
                            existingItem.LastProcessedOn = utcNow;
                            toUpdate.Add(existingItem);
                        }
                    }
                    else
                    {
                        var newObject = new LocationWiseProcessSummary()
                        {
                            AdminHierarchyId = item.AdminHierarchyId,
                            FinyearId = item.FinyearId,
                            FinyearDetailId = item.FinyearDetailId,
                            BillingGroupId = item.BillingGroupId,
                            CategoryId = item.CategoryId,
                            TariffId = item.TariffId,
                            ActiveConsumerCount = item.ActiveConsumerCount,
                            TempDisconnectConsumerCount = item.TempDisconnectConsumerCount,
                            PermDisconnetConsumerCount = item.PermDisconnetConsumerCount,
                            TotalReadingReceiveCount = item.TotalReadingReceiveCount,
                            TotalValidReadingCount = item.TotalValidReadingCount,
                            TotalInValidReadingCount = item.TotalInValidReadingCount,
                            TotalConsumerUnit = item.TotalConsumerUnit,
                            TotalBilledConsumerCount = item.TotalBilledConsumerCount,
                            TotalValidBillConsumerCount = item.TotalValidBillConsumerCount,
                            TotalInvalidBillConsumerCount = item.TotalInvalidBillConsumerCount,
                            TotalUnBilledCounsumerCount = item.TotalUnBilledCounsumerCount,
                            TotalBilledAmount = item.TotalBilledAmount,
                            FullPaidConsumerCount = item.FullPaidConsumerCount,
                            PartialPaidConsumerCount = item.PartialPaidConsumerCount,
                            TotalReceiveAmount = item.TotalReceiveAmount,
                            DefaulterCount = item.DefaulterCount,
                            TotalDefaulterAmount = item.TotalDefaulterAmount,
                            LastProcessedOn = utcNow
                        };
                        toInsert.Add(newObject);
                    }
                }
                if (toUpdate.Any())
                {
                    _locationRepo.UpdateRange(toUpdate);
                    await _locationRepo.Save();
                    if (month.Startdate < utcNow.Date)
                        await _finyearRepo.UpdateFinyearMonthStatus(new List<int> { month.Id }, true);
                }
                if (toInsert.Any())
                {
                    await _locationRepo.BulkInsertOrUpdateAsync(toInsert, _bulkBatchSize, ct);
                    if (month.Startdate < utcNow.Date)
                        await _finyearRepo.UpdateFinyearMonthStatus(new List<int> { month.Id }, true);
                }
            });

            await _consumerBillingSummaryRepository.UpdateConsumerBillingSummmaryInfo();
        }
        #endregion
    }
}