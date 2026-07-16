using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;

namespace EsaySoft.Rms.API.Service.IService.ReportDashboardView
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardWidgetData(DashboardParamViewModel param);
    }
}
