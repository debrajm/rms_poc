using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IMeterReplacementService
    {
        Task<ConsumerMeterDataInfoViewModel> GetConsumerMeterInfoByConsumerNo(string consumerNo);

        Task<BaseViewModel> SaveMeterReplacementInfo(MeterReplacementViewModel model);
    }
}
