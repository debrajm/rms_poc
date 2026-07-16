using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;

namespace EsaySoft.Rms.API.Service.IService.ReportDashboardView
{
    public interface IConsumerDashboardService
    {
        Task<(List<Consumer360ViewModel>, int)> GetConsumer360Data(Consumer360SearchParam searchParam);

        Task<(List<Consumer360BillingViewModel>, int)> GetConsumer360BillingDetails(Consumer360SearchParam param);

        Task<(List<Consumer360PaymentViewModel>, int)> GetConsumer360CollectionDetails(Consumer360SearchParam param);

        Task<(List<Consumer360MeterChangeViewModel>, int)> GetConsumer360MeterChangeData(Consumer360SearchParam searchParam);

        Task<(List<Consumer360MeterDetailViewModel>, int)> GetConsumer360MeterDetailData(Consumer360SearchParam searchParam);

        Task<(List<Consumer360ConsumerChangeViewModel>, int)> GetConsumer360ConsumerChangeData(Consumer360SearchParam searchParam);

        Task<(List<Consumer360ConsumerSupplyViewModel>, int)> GetConsumer360TariffDetails(Consumer360SearchParam searchParam);

        Task<(List<Consumer360ConnectionHistoryViewModel>, int count)> GetConsumerConnectionHistoryDetails(Consumer360SearchParam searchParam);
    }
}
