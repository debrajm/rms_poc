using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface IConsumerBillService
    {
        Task<List<BillingConsumer>> GetConsumerForBillGenerateByParams(BillGenerationScheduleParam billGenerationScheduleParam);
        Task<List<BillingConsumer>> GetConsumerForGeneratedBillByParams(BillGenerationScheduleParam billGenerationScheduleParam);
        Task<ConsumerBillDetail> GetConsumerBillByRefId(int refId, string utilityName);
        Task<BillModel> BulkBillCancellationSearch(long BillGroupId, int FinYearId, int FinYearDetailId, int[]? adminHierarchyIds, int[]? SupplyType, int[]? TarrifCode);
        Task<List<AllConsumerBillViewModel>> GetAllConsumerBill();
        Task<string> GetAllConsumerBillByBillId(int billId, string filePath);
        Task<FileFetchResult> GetBillByBillId(int billId);
        Task<BaseViewModel> CancellationGeneratedBillByBillId(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason);
        Task<BillingConsumer> GetConsumerForBillGenerateByConsumerId(BillGenerationScheduleParam billGenerationScheduleParam);
        Task<List<BillingDetailsViewModel>> GetBillDetailsByRefIdConsumerId(int? refId, string searchType, string? consumerNo, int? yearId, int? monthId);
        Task<string> GenerateBillForGasPdf(long billId, string contentRootPath);
        Task<(byte[]? fileBytes, string fileName)> DownloadGasBillsPdf(int jobId);
        Task<int> GenerateBillsForGasPdf(BillGenerationRequestModel req, string contentRootPath);
        Task<(MemoryStream? stream, string fileName, string message)> DownloadGasBillsPdfZip(int jobId);
        Task<(List<ConsumerBillGenerationSummaryViewModel>, int)> GetConsumerBillGenerationSummary(BillSummaryInfoSearchparam billSummaryInfoSearchparam);
    }
}
