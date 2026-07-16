using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Service.IService.ReportDashboardView
{
    public interface IPaymentReportService
    {
        Task<(ConsumerWisePaymentReport data, int total)> GetConsumerPaymentReportByParams(PaymentProcessReport paymentProcessReport);
        Task<(AreaWisePaymentReport data, int total)> GetAreaPaymentReportByParams(PaymentProcessReport paymentProcessReport);
        Task<(PaymentModeReportViewModel Report, int Total)> GetPaymentModeReportByParams(PaymentProcessReport paymentProcessReport);
        Task<FileResponse> AreaWisePaymentExport(string exportType, PaymentProcessReport paymentProcessReport);
        Task<FileResponse> ConsumerWisePaymentExport(string exportType, PaymentProcessReport paymentProcessReport); 
        Task<(PaymentCancellationSummaryReportViewModel data, int total)> PaymentCancellationSummaryReport(PaymentCancellationReport paymentCancellationReport);
        Task<(PaymentCancellationReportViewModel? data, int total)> PaymentCancellationDetailReport(PaymentCancellationReport paymentCancellationReport);
        Task<(CollectionBillingHeadWiseSummaryReport data, int total)> CollectionBillingHeadWiseSummaryReport(PaymentReport paymentReport);
        Task<(CollectionBillingHeadWiseReportViewModel? data, int total)> CollectionBillingHeadWiseDetailReport(PaymentReport paymentReport);
        Task<FileResponse> PaymentCancellationSummaryExport(string exportType, PaymentCancellationReport paymentCancellationReport);
        Task<FileResponse?> PaymentCancellationDetailExport(string exportType, PaymentCancellationReport paymentCancellationReport);
        //Task<(List<UnbilledSummaryReport> list, int total)> UnbilledSummaryReport(UnBilledReport unBilledReport);
        Task<(UnbilledSummaryReportViewModel list, int total)> UnbilledSummaryReport(SummaryReportDateParam unBilledReport);
        Task<FileResponse> UnbilledSummaryReportExport(string exportType, SummaryReportDateParam reportFilters);
        Task<(List<UnbilledDetailReport> data, int total)> UnbilledDetailReport(UnBilledDetailedReportSearchParams unBilledReport);
        Task<FileResponse> UnbilledDetailedReportExport(string exportType, UnBilledDetailedReportSearchParams reportFilters);
        Task<(BillingSummaryReport3 data, int total)> BillingSummaryReport(BillingSummaryReportParams billingSummaryReportParams);

    }
}
