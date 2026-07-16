using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface ILocationWiseProcessSummaryRepository : IRepository<LocationWiseProcessSummary>
    {
        Task<List<LocationWiseProcessSummaryViewModel>> GetLocationWiseProcessSummaryAsync(int finyearId, int finyearDetailId, DateTime startDate);

        Task<List<LocationWiseProcessSummary>> GetLocationWiseProcessSummaryByMonthId(int monthId);
    }
}
