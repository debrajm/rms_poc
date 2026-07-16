using System.Linq.Expressions;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;

namespace EsaySoft.Rms.API.Repository.IRepository.Reports
{
    public interface IMeterStatusReportRepository
    {
        Task<(List<MeterStatusDataSummaryViewModel> list, int total)> MeterStatusSummaryReport(CommonReportFilters reportFilters, Expression<Func<Tariffcategory, bool>> TariffCategory,
        Expression<Func<(Meter mt, ConsumerWiseMeter cwh), bool>> FinancialYearPredicate);

        Task<(List<MeterStatusDetailViewModel> list, int total)> MeterStatusDetailedReport(MeterStatusDetailFilter meterStatusDetailFilter);

        Task<(List<BillingStatusReportViewModel> list, int total)> BillingStatusReport(SummaryReportDateParam request, Expression<Func<Tariffcategory, bool>> tariffCategory);
        Task<(List<BillingStatusReportViewModel> list, int total)> BillingStatusCustomizedReport(SummaryReportDateParam request, Expression<Func<Tariffcategory, bool>> TariffCategory, 
            List<DateRange> dateRange);

        Task<(List<MeterReadingDataReportViewModel> list, int total)> MonthlyMeterReadingSummaryReport(MeterReadingSummaryReportFilter request, Expression<Func<Meterreading, bool>> MeterreadingPredicate,
            Expression<Func<Tariffcategory, bool>> TariffPredicate, Expression<Func<Meter, bool>> MeterMakePredicate, Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate);
        Task<(List<MeterReadingDataReportViewModel> list, int total)> MonthlyMeterReadingSummaryCustomizedReport(MeterReadingSummaryReportFilter request, Expression<Func<Meterreading, bool>> MeterreadingPredicate,
            Expression<Func<Tariffcategory, bool>> TariffPredicate, Expression<Func<Meter, bool>> MeterMakePredicate, Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate,
            List<DateRange> dateRange);
        Task<(List<MeterReadingDetailViewModel> list, int total)> MonthlyMeterReadingDetailedReceivedReport(MeterReadingDetailFilter request, Expression<Func<Meter, bool>> MeterMakePredicate,
            Expression<Func<Meterreading, bool>> fromandToDatePredicate);
        Task<(List<MeterReadingDetailViewModel> list, int total)> MonthlyMeterReadingDetailedNotReceivedReport(MeterReadingDetailFilter request, Expression<Func<Meter, bool>> MeterMakePredicate,
            Expression<Func<Meterreading, bool>> fromandToDatePredicate);
        Task<List<MeterDetailsV1>> GetMeterMake();

    }
}
