using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Utilities.RequestResponse;

namespace EsaySoft.Rms.API.Service.IService.ReportDashboardView
{
    public interface IConsumerStatusReportService
    {
        Task<(ConsumerStatusSummaryViewModel data, int total)> ConsumerStatusSummaryReport(SummaryReportParam request);
        Task<FileResponse> ConsumerStatusSummaryReportExport(string exportType, SummaryReportParam request);
        Task<(List<ConsumerStatusDetailViewModel> list, int total)> ConsumerStatusDetailedReport(ConsumerStatusDetailFilter consumerStatusDetailFilter);
        Task<FileResponse> ConsumerStatusDetailedReportExport(string exportType, ConsumerStatusDetailFilter consumerStatusDetailFilter);
        Task<(BillingCycleMapping data, int total)> BillingProcessingCycleMappingReport(BillingGroupFilter reportFilters);
        Task<FileResponse> BillingProcessingCycleMappingExport(BillingGroupFilter reportFilters, string exportType);
        Task<(SlabWiseConsumptionSummaryViewModel data, int total)> SlabWiseConsumptionSummaryReport(CommonReportFilters reportFilters);
        Task<FileResponse> SlabWiseConsumptionSummaryReportExport(string exportType, CommonReportFilters reportFilters);
        Task<(List<SlabWiseConsumptionDetailReportViewModel> list, int total)> SlabWiseConsumptionDetailedReport(SlabWiseConsumptionDetailSearchFilter filter);
        Task<FileResponse> SlabWiseConsumptionDetailedReportExport(string exportType, SlabWiseConsumptionDetailSearchFilter reportFilters);
    }
}
