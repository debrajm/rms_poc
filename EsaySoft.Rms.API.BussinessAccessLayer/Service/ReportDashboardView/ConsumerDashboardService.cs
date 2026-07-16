using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.ReportDashboardView;
using EsaySoft.Rms.API.Service.IService.Security;

namespace EsaySoft.Rms.API.Service.Service.ReportDashboardView
{
    public class ConsumerDashboardService : IConsumerDashboardService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly IConsumerRepository _consumerRepository;
        private readonly IBillingHeaderRepository _billingHeaderRepository;
        private readonly IPaymentCollectionRepository _paymentCollectionRepository;
        private readonly IMeterReadingRepository _meterReadingRepository;
        private readonly IConsumerChangeHistoryRepository _consumerChangeHistoryRepository;
        private readonly IConsumerSupplyInfoRepository _consumerSupplyInfoRepository;
        private readonly IConsumerConnectionHistoryRepository _consumerConnectionHistoryRepository;

        public ConsumerDashboardService(ISignedInUserService signedInUserService, IConsumerRepository consumerRepository, IBillingHeaderRepository billingHeaderRepository, 
                                        IPaymentCollectionRepository paymentCollectionRepository, IMeterReadingRepository meterReadingRepository, IConsumerChangeHistoryRepository consumerChangeHistoryRepository, 
                                        IConsumerSupplyInfoRepository consumerSupplyInfoRepository, IConsumerConnectionHistoryRepository consumerConnectionHistoryRepository)
        {
            _signedInUserService = signedInUserService;
            _consumerRepository = consumerRepository;
            _billingHeaderRepository = billingHeaderRepository;
            _paymentCollectionRepository = paymentCollectionRepository;
            _meterReadingRepository = meterReadingRepository;
            _consumerChangeHistoryRepository = consumerChangeHistoryRepository;
            _consumerSupplyInfoRepository = consumerSupplyInfoRepository;
            _consumerConnectionHistoryRepository = consumerConnectionHistoryRepository;
        }

        /// <summary>
        /// Method to get consumer 360 billing details
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<(List<Consumer360BillingViewModel>,int)> GetConsumer360BillingDetails(Consumer360SearchParam param)
        {
            return await _billingHeaderRepository.GetConsumer360BillingDetails(param);
        }

        /// <summary>
        /// Method for Billing Collection Details
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<(List<Consumer360PaymentViewModel>, int)> GetConsumer360CollectionDetails(Consumer360SearchParam param)
        {
            return await _paymentCollectionRepository.GetConsumer360CollectionDetails(param);
        }

        /// <summary>
        /// Method for Consumer Change Data
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<(List<Consumer360ConsumerChangeViewModel>, int)> GetConsumer360ConsumerChangeData(Consumer360SearchParam searchParam)
        {
            return await _consumerChangeHistoryRepository.GetConsumerChangeHistoryDetails(searchParam);
        }

        /// <summary>
        /// method to get consumer 360 data
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public async Task<(List<Consumer360ViewModel>, int)> GetConsumer360Data(Consumer360SearchParam searchParam)
        {
            return await _consumerRepository.GetConsumer360Data(searchParam);
        }

        /// <summary>
        /// Method for Meter Change Data
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<(List<Consumer360MeterChangeViewModel>, int)> GetConsumer360MeterChangeData(Consumer360SearchParam searchParam)
        {
            return await _consumerRepository.GetConsumer360MeterChangeData(searchParam);
        }

        /// <summary>
        /// Method for Get Meter Details Data
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<(List<Consumer360MeterDetailViewModel>, int)> GetConsumer360MeterDetailData(Consumer360SearchParam searchParam)
        {
            return await _meterReadingRepository.GetConsumer360MeterDetailData(searchParam);
        }

        /// <summary>
        /// Method for Get Tariff Details Data
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public async Task<(List<Consumer360ConsumerSupplyViewModel>, int)> GetConsumer360TariffDetails(Consumer360SearchParam searchParam)
        {
            return await _consumerSupplyInfoRepository.GetConsumer360TariffDetails(searchParam);
        }

        /// <summary>
        /// Method for Fetch consumer change history details
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public async Task<(List<Consumer360ConnectionHistoryViewModel>, int count)> GetConsumerConnectionHistoryDetails(Consumer360SearchParam searchParam)
        {
            return await _consumerConnectionHistoryRepository.GetConsumerConnectionHistoryDetails(searchParam);
        }
    }
}
