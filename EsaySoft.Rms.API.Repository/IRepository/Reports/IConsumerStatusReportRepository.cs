using System.Linq.Expressions;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;

namespace EsaySoft.Rms.API.Repository.IRepository.Reports
{
    public interface IConsumerStatusReportRepository
    {
        Task<(List<ConsumerStatusDataSummaryViewModel> list, int total)> ConsumerStatusSummaryReport(SummaryReportParam request,
                        Expression<Func<LocationWiseProcessSummary, bool>> tariffPredicate);
        Task<(List<ConsumerStatusDetailViewModel> list, int total)> ConsumerStatusDetailedReport(ConsumerStatusDetailFilter request, Expression<Func<Consumer, bool>> consumerPredicate, 
            Expression<Func<ConsumerSupplyInfo, bool>> consumerSupplyInfoPredicate);

        //Task<(List<BillingProcessCycleMappingReportViewModel> list, int total)> BillingProcessingCycleMappingReport(BillingGroupFilter reportFilters, Expression<Func<Consumer, bool>> ConsumerPredicate, Expression<Func<Billinggroup, bool>> BillingGroupPredicate);
        Task<(List<BillingCycleMappingOutput> list, int total)> BillingProcessingCycleMappingReport(BillingGroupFilter reportFilters, Expression<Func<Billinggroup, bool>> BillingGroupPredicate);

        Task<(List<SlabWiseConsumptionSummaryReportViewModel> list, int total)> SlabWiseConsumptionSummaryReport(CommonReportFilters reportFilters, Expression<Func<Tariffcategory, bool>> TariffPredicate, Expression<Func<BillingHeader, bool>> FinancialYearPredicate, Expression<Func<BillingHeader, bool>> FromandToDatePredicate);
        Task<(List<SlabWiseConsumptionDetailReportViewModel> list, int total)> SlabWiseConsumptionDetailedReport(SlabWiseConsumptionDetailSearchFilter searchFilter);
    }
}
