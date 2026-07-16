using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface IPaymentCollectionService
    {
        Task<ConsumerBillInfoViewModel> GetConsumerBillDetailsByBillId(int billNo, string pageName);

        Task<ConsumerBillInfoViewModel> GetConsumerBillDetailsByReceiptNumber(string receiptnumber);

        Task<ConsumerBillInfoViewModel> GetConsumerBillDetailsByConsumerId(string consumerNo, string pageName, int? yearId, int? monthId);

        Task<BaseViewModel> SavePaymentCollection(PaymentCollectionViewModel paymentCollectionViewModel);
        Task<string> GetConsumerWiseReceiptHtml(long refId, int consumerId, long receiptId = 0, bool isAdvanceReceipt = false);

        Task<PaymentCollectionStatusViewModel> GetPaymentCollectionList(BillGenerationScheduleParam billGenerationScheduleParam);
        Task<IList<PaymentCollectionDumpViewModel>> GetPaymentCollectionDumpData(BaseSearchShortParams paramsObj);
        Task<BaseViewModel> CancellationPaymentByBillId(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason, FileDetail? fileDetail);

        Task<BaseViewModel> CancellationPaymentByPaymentReceiptNumber(string receiptNumber, int cancelReasonId, string? cancelReason, string? cancelOtherReason, int refId, FileDetail? fileDetail);

        Task<BaseViewModel> CancelnPaymentWithFile(PaymentCancelByBillIdParams paymentCancelByBillId);

        Task<bool> PaymentCollectionDumpDataApproval();
        Task<PaymentCollectionValidationStatusVM> PaymentCollectionDumpDataChecking();
        Task<int> DumpPaymentCollectionDataPosting(CancellationToken cancellationToken);

        Task<List<PaymentCollectionValidationInfoViewModel>> GetPaymentCollectionValidationInfo();

        Task<ValidationCount> GetPaymentCollectionValidationCount();
        Task<(List<PaymentCollectionImportDumpViewModel> ImportDumpDataViewModels, int Total)> GetImportDataByValidationStatus(BaseSearchShortParams searchParam, int itype);
        Task<(List<PaymentCollectionDetailsViewModel> list, int total)> PaymentHistoryDetailsByBillNo(BaseSearchShortParams paramObj, int? billNo);
        Task<FileResponse> PaymentHistoryDetailsByBillNoExport(BaseSearchShortParams paramObj, int? billNo, string exportType);
        Task<(bool Success, string Message)> AdvancePaymentPostingAsync(DateTime current_date, CancellationToken cancellationToken);
    }
}
