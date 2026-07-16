using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IPaymentCollectionRepository : IRepository<Paymentcollection>
    {
        ConsumerBillInfoViewModel GetConsumerBillDetailsByBillId(int refId, string pageName);

        ConsumerBillInfoViewModel GetConsumerBillDetailsByReceiptNumber(string receiptnumber);
        Task<ConsumerBillInfoViewModel> GetConsumerBillDetailsByConsumerId(string ConsumerNo, string pageName, int? yearId, int? monthId);
        Task<string> GetConsumerWiseReceiptHtml(long refId, int consumerId, long receiptId = 0, bool isAdvanceReceipt = false);

        Task<PaymentCollectionStatusViewModel> GetPaymentCollectionList(BillGenerationScheduleParam billGenerationScheduleParam);
        IList<PaymentCollectionDumpViewModel> GetPaymentCollectionDumpData(BaseSearchShortParams paramsObj, string utilityType);
        Task<PaymentCollectionViewModel> GetById(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason);
        Task<MonthlypaymentprocessArchivalViewModel> GetMonthlyPaymentProcessById(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason);

        Task BulkInsertAsync(List<Paymentcollection> lstPaymentDump, BulkConfig bulkConfig, CancellationToken cancellationToken);
        Task<(List<Consumer360PaymentViewModel>, int)> GetConsumer360CollectionDetails(Consumer360SearchParam param);

        Task<(List<PaymentCollectionDetailsViewModel> list, int total)> PaymentHistoryDetailsByBillNo(BaseSearchShortParams param, int? billNo);
        Task<Paymentcollection> GetPaymentCollectionInfoByBillingId(long billingHeaderId);
        Task<List<BillingHdrInfoViewModel>> GetBillingHeaderBillDueDateAsync(DateTime currentDate, CancellationToken cancellationToken = default);
        Task<FinancialYearDetailViewModel> GetFinYearDetailsAsync(DateTime current_date, CancellationToken cancellationToken = default);
        Task<List<ConsumerBillingSummary>> GetConsumerBillingSummeryDataAsync(List<BillingHdrInfoViewModel> billingHeaders, CancellationToken cancellationToken);
        Task InsertAdvanceBufferAsync(List<Paymentcollection> insertBuffer, Dictionary<int, decimal> advanceSumByConsumer,
                                      Dictionary<int, ConsumerBillingSummary>? consumerSummaryMap,
                                      int batchSize, CancellationToken cancellationToken);
    }
}
