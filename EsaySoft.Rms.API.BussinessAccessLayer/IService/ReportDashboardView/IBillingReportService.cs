using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Service.IService.ReportDashboardView
{
    public interface IBillingReportService
    {
        Task<(BillCancellationReport data, int total)> BillCancellationSummaryReport(SummaryReportDateParam request);
        Task<(List<BillCancellationDetailReportViewModel> list, int total)> BillCancellationDetailedReport(DetailReportDateParam request);

        Task<FileResponse> BillCancellationSummaryReportExport(string exportType, SummaryReportDateParam request);
        Task<FileResponse> BillCancellationDetailedReportExport(string exportType, DetailReportDateParam request);
    }
}
