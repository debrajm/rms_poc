using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using System.Linq.Expressions;

namespace EsaySoft.Rms.API.Repository.IRepository.Reports
{
    public interface IPaymentReportRepository
    {
        Task<(List<PaymentConsumerReportViewModel> list, int total)> GetConsumerPaymentReportByParams(PaymentProcessReport paymentProcessReport,
            Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate,
            Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate, Expression<Func<Consumer, bool>> consumerIdPredicate);
        Task<(List<PaymentAreaReportViewModel> list, int total)> GetAreaPaymentReportByParams(PaymentProcessReport paymentProcessReport,
            Expression<Func<Consumer, bool>> consumerPredicate, 
            Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate, Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate);

        Task<(PaymentModeReportViewModel Report, int Total)> GetPaymentModeReportByParams(PaymentProcessReport paymentProcessReport,
            Expression<Func<Paymentcollection, bool>> paymentCollectionPredicate, Expression<Func<PaymentcollectionDetail, bool>> modeOfPaymentPredicate, Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate,
            Expression<Func<Paymentcollection, bool>> paymentCollectionFinancialYearPredicate, Expression<Func<Consumer, bool>> consumerPredicate);

        Task<(PaymentCancellationReportViewModel data, int total)> PaymentCancellationDetailReport(PaymentCancellationReport paymentCancellationReport,
           Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate, Expression<Func<Tariffcategory, bool>> tariffPredicate);
        Task<(List<PaymentCancellationSummaryViewModel> list, int total)> PaymentCancellationSummaryReport(PaymentCancellationReport paymentCancellationReport,
            Expression<Func<PaymentcollectionDetail, bool>> fromandToDatePredicate, Expression<Func<Tariffcategory, bool>> tariffPredicate);

        Task<(List<CollectionBillingHeadWiseSummaryReportViewModel> list, int total)> CollectionBillingHeadWiseSummaryReport(PaymentReport paymentReport,
                    Expression<Func<BillingHeader, bool>> financialYearPredicate,
                    Expression<Func<BillingHeader, bool>> tariffPredicate);
        Task<(CollectionBillingHeadWiseReportViewModel data, int total)> CollectionBillingHeadWiseDetailReport(PaymentReport paymentReport,
            Expression<Func<BillingHeader, bool>> financialYearPredicate,
            Expression<Func<BillingHeader, bool>> tariffPredicate);
        //Task<(List<UnbilledSummaryReport> list, int total)> UnbilledSummaryReport(UnBilledReport unBilledReport, Expression<Func<Consumer, bool>> adminHierarchyPredicate,
        //    Expression<Func<BillingHeader, bool>> financialYearPredicate, Expression<Func<Tariffcategory, bool>> tariffPredicate);

        Task<(List<UnbilledSummaryReport> list, int total)> UnbilledSummaryReport(SummaryReportDateParam unBilledReport, Expression<Func<Meterreading, bool>> readingFinancialYearPredicate,
        Expression<Func<BillingHeader, bool>> financialYearPredicate, Expression<Func<Tariffcategory, bool>> tariffPredicate);

        Task<(List<UnbilledDetailReport> data, int total)> UnbilledDetailReport(UnBilledDetailedReportSearchParams unBilledDetailedSearchParams);
        Task<(List<BillingSummaryReport> data, int total)> BillingSummaryReport(BillingSummaryReportParams billingSummaryReportParams, 
            Expression<Func<BillingHeader, bool>> financialYearPredicate, Expression<Func<BillingHeader, bool>> tariffPredicate, Expression<Func<BillingHeader, bool>> billingGroupPredicate);

    }
}
