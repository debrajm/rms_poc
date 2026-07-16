using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IConsumerBillingSummaryRepository : IRepository<ConsumerBillingSummary>
    {
        Task UpdateConsumerBillingSummmaryInfo();
        Task<int> GetTotalRecordCount();
        Task<IEnumerable<long>> GetConsumerIdsBatch(int skip, int take);
        Task<IEnumerable<ConsumerBillingSummary>> GetSummaryRecordsByConsumerIds(List<long> consumerIds);
        Task<List<ConsumerBillingSummaryViewModel>> GetUpdatedConsumerSummaryData(List<long> consumerIds);
        Task<ConsumerBillingSummary> GetConsumerBillSummaryByConsumerId(long consumerid);

        Task<List<ConsumerConnectionStatusMismatchViewModel>> GetConsumerConnectionStatusMismatch();
    }
}
