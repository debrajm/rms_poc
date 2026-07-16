using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConsumerNoSetupRepository : IRepository<ConsumerNoSetup>
    {
        Task<ConsumerNoSetupViewModel> GetConsumerNoSetupById(int id);
        Task<List<ConsumerNoSetupViewModel>> GetAllConsumerNoSetups();
        Task<ConsumerNoSetupDetail> GetConsumerNoSetupDetailById(int id);
        Task<List<FieldTypeInfo>> GetConsumerSetupFieldTypeList();
        Task<bool> GetConsumerNoSetupByCompanyServiceUtility(int companyId, int serviceId, int utilityId);
        Task<ConsumerNoSetup> GetConsumerSetupData(int companyId, int serviceId, int utilityId);
    }
}
