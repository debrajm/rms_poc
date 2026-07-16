using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;
using EsaySoft.RMS.Api.ViewModel;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConsumerRepository : IRepository<Consumer>
    {
        Task<List<ConsumerInfoViewModel>> ConsumerInfoByBillGrpId(int billGrpId, BaseSearchShortParams paramsObj);
        Task<ConsumerInfoNewViewModel> GetConsumerByConsumerId(long consumerId);
        Task<Consumer> GetOnlyConsumers(long consumerId);
        Task<(List<Consumer>, int)> GetConsumers(BaseSearchShortParams searchParam);
        Task<List<string>> GetAllValidatedMsns();
        Task<(List<ConsumerViewModel2> consumerList, int total)> GetConsumersByParam(BaseSearchShortParams paramsObj);
        Task<ConsumerDetails?> GetConsumerInfoByConsumerId(long consumerId);
        Task<Consumer> GetConsumerByMeterId(string meterid);
        Task<IList<TariffCateogryViewModelV2>> GetTariffCategoryBySupplyTypeAndCategory(int SupplyTypeId, long? CategoryId);
        Task<List<ConsumerValidationInfoViewModel>> GetConsumerValidationInfo();
        Task<ConsumerMeterViewModel> GetConsumerByConsumerNo(string consumerNo);
        Task<List<Consumer>> GetAllConsumers();
        Task<(List<Consumer360ViewModel>, int)> GetConsumer360Data(BaseSearchShortParams searchParam);
        Task<(List<Consumer360MeterChangeViewModel>, int)> GetConsumer360MeterChangeData(Consumer360SearchParam searchParam);
        Task<ConsumerDataViewModel> GetConsumerInfoByConsumerNo(string consumerNo);
        Task<ConsumerAddressDataViewModel> GetConsumerAddressInfoByConsumerNo(string consumerNo);
        Task<List<ConsumerSupplyTypeViewModel>> GetSupplyTypeByProcessGroupIdAsync(int processGroupId);
        Task<int> GetLastConsumerSerialNo();
    }
}
