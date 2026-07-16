using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IConsumerNoSetupService
    {
        Task<BaseViewModel> SaveConsumerNoSetup(ConsumerNoSetupViewModel model);
        Task<ConsumerNoSetupViewModel> GetConsumerNoSetupById(int id);
        Task<List<ConsumerNoSetupViewModel>> GetAllConsumerNoSetups();
        Task<BaseViewModel> DeleteConsumerNOSetupFieldInfoById(int id);
        Task<List<FieldTypeInfo>> GetConsumerSetupFieldTypeList();
    }
}
