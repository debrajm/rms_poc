using System.Linq.Expressions;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Repository.IRepository.Reports
{
    public interface IBillingReportRepository
    {
        Task<(List<BillCancellationReportViewModel> list, int total)> BillCancellationSummaryReport(SummaryReportDateParam request, Expression<Func<Tariffcategory, bool>> tariffCategory);
        Task<(List<BillCancellationReportViewModel> list, int total)> BillCancellationSummaryCustomizedReport(SummaryReportDateParam request, Expression<Func<Tariffcategory, bool>> tariffCategory,
        List<DateRange> dateRange);
        Task<(List<BillCancellationDetailReportViewModel> list, int total)> BillCancellationDetailedReport(DetailReportDateParam request, Expression<Func<BillingHeader, bool>> fromandToDatePredicate);
    
    }
}
