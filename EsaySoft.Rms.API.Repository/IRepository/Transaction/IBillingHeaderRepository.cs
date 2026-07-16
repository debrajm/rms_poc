using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IBillingHeaderRepository : IRepository<BillingHeader>
    {
        Task<BillingHeader?> GetBillingHeaderByBillId(long billId);
        Task<BillingHeader?> GetBillingHeaderById(long id);
        Task<(List<Consumer360BillingViewModel>, int)> GetConsumer360BillingDetails(Consumer360SearchParam param);
        Task<List<BillingHeaderViewModelv2>> GetBillingHeadersDetailAsync(BillGenerationRequestModel param);
        Task<BillingHeaderViewModelv2?> GetBillingHeadersDetailAsync(long billId);
        Task<Dictionary<long, List<BillingDetailViewModelv2>>> GetBillingDetailBulkAsync(List<long> headerIds);
        Task<bool> UpdateBillingHeadersBulk(List<BillingHeaderViewModelv3> lstheaderViewModel);
        Task<List<FinancialYearDetailViewModel>> GetPendngFinyearMonthsByConsumerNo(int yearId, string consumerNo);
        Task<List<FinancialYearDetailViewModel>> GetPendngFinyearMonthsByMeterNo(int yearId, string meterNo);
        Task<ConsumerDueBillDetailsViewModel> GetConsumerDueBillDetails(string consumerNo);
        Task<(List<ConsumerBillGenerationSummaryViewModel>, int)> GetConsumerBillGenerationSummary(BillSummaryInfoSearchparam billSummaryInfoSearchparam);
        Task<long> GetMaxBillNo(CancellationToken cancellationToken);

        Task<CashDeskDetailsViewModel?> GetCashDeskDetailsByConsumerNo(string? consumerNo, string? billNo);
        Task<bool> UpdateBillingHeadersNArearBulk(BillGenerationRequestModel param, List<(List<int> TariffCategoryIds, DateTime DueDate)> tariffs);
        Task<List<ConsumerDueBillDetailsViewModel>> GetLastBillInfoByConsumerId(long ConsumerId);
    }
}

