using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Service.IService.ReportDashboardView
{
    public interface IMeterStatusReportService
    {
        Task<(MeterStatusSummaryViewModel list, int total)> MeterStatusSummaryReport(CommonReportFilters reportFilters);
        Task<FileResponse> MeterStatusSummaryReportExport(string exportType, CommonReportFilters reportFilters);
        Task<(List<MeterStatusDetailViewModel> list, int total)> MeterStatusDetailedReport(MeterStatusDetailFilter meterStatusDetailFilter);
        Task<FileResponse> MeterStatusDetailedReportExport(string exportType, MeterStatusDetailFilter meterStatusDetailFilter);
        Task<(BillingStatusReportSummaryViewModel data, int total)> BillingStatusReport(SummaryReportDateParam request);
        Task<FileResponse> BillingStatusReportExport(string exportType, SummaryReportDateParam request);
        Task<(MeterReadingReportViewModel list, int total)> MonthlyMeterReadingSummaryReport(MeterReadingSummaryReportFilter reportFilters);
        Task<FileResponse> MonthlyMeterReadingSummaryReportExport(string exportType, MeterReadingSummaryReportFilter reportFilters);
        Task<(List<MeterReadingDetailViewModel> list, int total)> MonthlyMeterReadingDetailedReport(MeterReadingDetailFilter meterReadingDetailFilter);


        Task<List<MeterDetailsV1>> GetMeterMake();
        Task<FileResponse> MonthlyMeterReadingDetailedReportExport(string exportType, MeterReadingDetailFilter reportFilters);

    }
}
