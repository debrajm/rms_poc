using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.RMS.Api.ViewModel;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IConsumerService
    {
        Task<List<ConsumerInfoViewModel>> ConsumerInfoByBillGrpId(int billGrpId, BaseSearchShortParams paramsObj);

        Task<int> SaveConsumerTariffSupplyType(ConsumerTariffMappingParams consumerTariffMap);

        Task<ConsumerInfoValidationStatus> ConsumerDumpDataChecking();

        Task<List<ConsumerImportDumpViewModel>> GetInvalidRecordLists(BaseSearchShortParams searchParam);

        Task<int> ConsumerDumpDataInsertion(CancellationToken cancellationToken);
        Task<int> ConsumerDumpDataApproval();

        Task<(List<ConsumerImportDumpDisplayViewModel> ImportDumpDataViewModel, int Total)> GetConsumerDataFromDumpAfterUpload(BaseSearchShortParams searchParam, int itype);
        Task<ValidationCount> GetConsumerValidationCount();
        Task<ConsumerInfoNewViewModel> GetConsumerByConsumerId(long consumerId);
        Task<BaseViewModel> ConsumerInfoSave(ConsumerInfoNewViewModel conVM);
        Task<BaseViewModel> ConsumerPublishSave(long consumerId, bool ispublish);

        Task<ConsumerImportDumpDisplayViewModel> GetConsumerDataByConsumerId(string consumerId);

        Task<(List<ConsumerViewModel3>, int)> GetConsumers(BaseSearchShortParams searchParam);
        Task<(List<ConsumerViewModel2> consumerList, int total)> GetConsumersByParam(BaseSearchShortParams paramsObj);
        Task<ConsumerDetails?> GetConsumerInfoByConsumerId(long consumerId);
        Task<FileResponse> ConsumerListExport(string exportType, BaseSearchShortParams paramsObj);
        Task<IList<TariffCateogryViewModelV2>> GetTariffCategoryBySupplyTypeAndCategory(int SupplyTypeId, long? CategoryId);
        Task<List<ConsumerValidationInfoViewModel>> GetConsumerValidationInfo();
        Task<ConsumerMeterViewModel?> GetConsumerInfoByConsumerNo(string consumerNo);

        Task<BaseViewModel> SaveConsumerMeterMappingData(ConsumerMeterViewModel viewModel);
        Task<BaseViewModel> SaveConsumerInfoMappingDataAsync(ConsumerInfoNewViewModel viewModel);
        Task<List<ConsumerSupplyTypeViewModel>> GetSupplyTypeByProcessGroupIdAsync(int processGroupId);

    }
}
