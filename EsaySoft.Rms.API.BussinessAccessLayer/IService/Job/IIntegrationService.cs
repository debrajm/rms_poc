using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Service.IService.Job
{
    public interface IIntegrationService
    {
        Task<ConsumerDataViewModel> GetConsumerInfoByConsumerNo(string consumerNo);
        Task<ConsumerAddressDataViewModel> GetConsumerAddressInfoByConsumerNo(string consumerNo);
        Task<ConsumerTariffDataViewModel> GetConsumerTariffInfoByConsumerNo(string consumerNo);
        Task<ConsumerDueBillDetailsViewModel> GetConsumerDueBillDetails(string consumerNo);

        Task<bool> UpdateServiceRequestDemandStatus(long crmPaymentInfoId);

        Task<bool> UpdateNewConnectionDemandStatus(long crmPaymentInfoId);

        Task<long> UpdateConsumerNameCorrectionData(ConsumerNameCorrectionViewModel model);

        Task<long> UpdateConsumerAddressCorrectionData(ConsumerAddressCorrectionViewModel model);

        Task<long> UpdateConsumerEmailCorrectionData(ConsumerEmailCorrectionViewModel model);

        Task<long> UpdateConsumerMobileCorrectionData(ConsumerMobileCorrectionViewModel model);
        Task<long> UpdateConsumerTariffCorrectionData(ConsumerTariffCorrectionViewModel model);
        Task<long> UpdateConsumerOwnerCorrectionData(ConsumerOwnerCorrectionViewModel model);
        Task<long> UpdateConsumerConnectionStatusData(ConsumerConnectionStatusViewModel model, int connectionStatus);
    }
}
