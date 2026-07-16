using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using Microsoft.Extensions.Logging;
using System.Data;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class ConsumerBillingSummaryService : IConsumerBillingSummaryService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly IConsumerBillingSummaryRepository _consumerBillingSummaryRepository;
        private readonly IConsumerRepository _consumerRepository;
        private readonly IConsumerSupplyInfoRepository _consumerSupplyInfoRepository;
        private readonly ILogger<ConsumerBillingSummaryService> _logger;

        public ConsumerBillingSummaryService(ISignedInUserService signedInUserService, IConsumerBillingSummaryRepository consumerBillingSummaryRepository, ILogger<ConsumerBillingSummaryService> logger,
                                            IConsumerRepository consumerRepository, IConsumerSupplyInfoRepository consumerSupplyInfoRepository)
        {
            _signedInUserService = signedInUserService;
            _consumerBillingSummaryRepository = consumerBillingSummaryRepository;
            _logger = logger;
            _consumerRepository = consumerRepository;
            _consumerSupplyInfoRepository = consumerSupplyInfoRepository;
        }

        /// <summary>
        /// Method to execute the update of Consumer Billing Summary Information in batches
        /// </summary>
        /// <returns></returns>
        public async Task ExecuteConsumerBillingSummaryInfo()
        {
            const int batchSize = 5000;
            var processedRecords = 0;
            var totalRecords = 0;

            totalRecords = await _consumerBillingSummaryRepository.GetTotalRecordCount();

            while (processedRecords < totalRecords)
            {
                var consumerIds = await _consumerBillingSummaryRepository.GetConsumerIdsBatch(processedRecords, batchSize);

                if (consumerIds == null || !consumerIds.Any())
                {
                    break;
                }

                var consumers = await _consumerBillingSummaryRepository.GetUpdatedConsumerSummaryData(consumerIds.ToList());

                if (consumers == null || !consumers.Any())
                {
                    processedRecords += consumerIds.Count();
                    continue;
                }

                var summaryRecords = await _consumerBillingSummaryRepository.GetSummaryRecordsByConsumerIds(consumerIds.ToList());

                if (summaryRecords == null || !summaryRecords.Any())
                {
                    processedRecords += consumerIds.Count();
                    continue;
                }

                // Step 4: Update the ConsumerBillingSummary records with consumer data
                var recordsToUpdate = new List<ConsumerBillingSummary>();

                foreach (var summary in summaryRecords)
                {
                    var consumer = consumers.FirstOrDefault(c => c.ConsumerId == summary.ConsumerId);
                    if (consumer != null)
                    {
                        // Check if any field has changed before updating
                        bool hasChanges = summary.LastMeterReading != consumer.LastMeterReading ||
                                         summary.LastMeterReadingDate != consumer.LastMeterReadingDate ||
                                         summary.LastConsumeUnit != consumer.LastConsumeUnit ||
                                         summary.BillingHeaderId != consumer.BillingHeaderId ||
                                         summary.LastBillNo != consumer.LastBillNo ||
                                         summary.LastBillAmount != consumer.LastBillAmount ||
                                         summary.PaymentCollectionDetailId != consumer.PaymentCollectionDetailId ||
                                         summary.LastPaidAmount != consumer.LastPaidAmount ||
                                         summary.LastPaymentDate != consumer.LastPaymentDate ||
                                         summary.DueAmount != consumer.DueAmount ||
                                         summary.AdvanceAmount != consumer.AdvanceAmount;

                        if (hasChanges)
                        {
                            // Update fields from consumer data
                            summary.LastMeterReading = consumer.LastMeterReading;
                            summary.LastMeterReadingDate = consumer.LastMeterReading.HasValue ? DateTime.SpecifyKind((DateTime)consumer.LastMeterReadingDate, DateTimeKind.Utc) : null;
                            summary.LastConsumeUnit = consumer.LastConsumeUnit;
                            summary.BillingHeaderId = consumer.BillingHeaderId;
                            summary.LastBillNo = consumer.LastBillNo;
                            summary.LastBillAmount = consumer.LastBillAmount;
                            summary.PaymentCollectionDetailId = consumer.PaymentCollectionDetailId;
                            summary.LastPaidAmount = consumer.LastPaidAmount;
                            summary.LastPaymentDate = consumer.LastPaymentDate.HasValue ? DateTime.SpecifyKind((DateTime)consumer.LastPaymentDate, DateTimeKind.Utc) : null;
                            summary.DueAmount = consumer.DueAmount;
                            summary.AdvanceAmount = consumer.AdvanceAmount;
                            summary.CreatedOn = DateTime.SpecifyKind(summary.CreatedOn, DateTimeKind.Utc);
                            summary.Createdby = _signedInUserService.CurrentUserName();
                            summary.Updatedby = _signedInUserService.CurrentUserName();
                            summary.UpdatedOn = DateTime.UtcNow;

                            recordsToUpdate.Add(summary);
                        }
                    }
                }

                if (recordsToUpdate.Any())
                {
                    await _consumerBillingSummaryRepository.BulkUpdateAsync(recordsToUpdate, batchSize);
                }

                processedRecords += consumerIds.Count();
            }
        }

        /// <summary>
        /// Method to update Consumer Status based on Connection Status Mismatch
        /// </summary>
        /// <returns></returns>
        public async Task UpdateConsumerStatus()
        {
            var mismatchedConsumers = await _consumerBillingSummaryRepository.GetConsumerConnectionStatusMismatch();

            if (mismatchedConsumers != null && mismatchedConsumers.Any())
            {
                foreach (var item in mismatchedConsumers)
                {
                    var _consumer = await _consumerRepository.GetOnlyConsumers(item.ConsumerId);
                    _consumer.ConsumerStatus = item.NewStatusId;
                    _consumer.StatusChangeDate = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                    _consumer.Updatedby = _signedInUserService.CurrentUserName();
                    _consumer.UpdatedOn = DateTime.UtcNow;
                    _consumerRepository.Update(_consumer);
                    await _consumerRepository.Save();

                    var _consumerSupply = await _consumerSupplyInfoRepository.GetByConsumerId(item.ConsumerId);
                    _consumerSupply.ConnectionStatusId = item.NewStatusId; 
                    _consumerSupply.Updatedby = _signedInUserService.CurrentUserName();
                    _consumerSupply.UpdatedOn = DateTime.UtcNow;
                    _consumerSupplyInfoRepository.Update(_consumerSupply);
                    await _consumerSupplyInfoRepository.Save();
                }
            }

        }

    }
}