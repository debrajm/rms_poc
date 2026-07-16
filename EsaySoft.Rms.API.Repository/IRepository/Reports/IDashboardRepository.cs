using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;

namespace EsaySoft.Rms.API.Repository.IRepository.Reports
{
    public interface IDashboardRepository
    {
        Task<List<LocationWiseProcessSummaryViewModel>> GetLocationWiseSummaryData(int finyearId, int finyearDetailId, List<int> adminHierarchyIds);

        Task<List<LocationWiseProcessSummaryViewModel>> GetDashboardLastThreeMonthData(List<int> finyearDetailIds, List<int> adminHierarchyIds);

        Task<List<DashboardDefaulterAnalysisViewModel>> GetDefaulterAnalysisData(int finyearId, int finyearDetailId, List<int> adminHierarchyIds, string symbol, string unitSuffix, decimal divisor);
    }
}
