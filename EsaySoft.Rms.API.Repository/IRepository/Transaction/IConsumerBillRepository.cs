using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IConsumerBillRepository : IRepository<BillingHeader>
    {
        Task<List<BillingConsumer>> GetConsumerForBillGenerateByParams(BillGenerationScheduleParam billGenerationScheduleParam);
        Task<List<BillingConsumer>> GetConsumerForGeneratedBillByParams(BillGenerationScheduleParam billGenerationScheduleParam);
        Task<ConsumerBillDetail> GetConsumerBillByRefId(int refId, string utilityName);
        Task<BillModel> BulkBillCancellationSearch(long BillGroupId, int FinYearId, int FinYearDetailId, int[]? adminHierarchyIds, int[]? SupplyType, int[]? TarrifCode);
        Task<List<AllConsumerBillViewModel>> GetAllConsumerBill();
        int CheckPaymentHistory(int billId);
        Task<BillingConsumer> GetConsumerForBillGenerateByConsumerId(BillGenerationScheduleParam billGenerationScheduleParam);
        Task<List<BillingDetailsViewModel>> GetBillDetailsByRefIdConsumerId(int? refId, string searchType, string? consumerNo, int? yearId, int? monthId);
        Task<List<BillingHeader>> GetById(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason);
        Task<Dictionary<long, ConsumerMeterInfoViewModel>> GetConsumerMeterReadingsBulkAsync(List<long> consumerIds, int finYearDetailId, int finYearId);
        Task<ConsumerMeterInfoViewModel?> GetConsumerMeterReadingAsync(long consumerId);
        Task<Dictionary<long, PaymentCollectionViewModelv2>> GetConsumerDueAmounts(List<long> headerIds);
    }
}