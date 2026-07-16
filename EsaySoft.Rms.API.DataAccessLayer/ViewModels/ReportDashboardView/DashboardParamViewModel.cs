using EsaySoft.Rms.API.DataAccessLayer.Arguments;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{
    public class DashboardParamViewModel : BaseSearchShortParams
    {
        public int FinyearDetailId { get; set; }
        public int? AdminHierarchyId { get; set; }
    }
}
