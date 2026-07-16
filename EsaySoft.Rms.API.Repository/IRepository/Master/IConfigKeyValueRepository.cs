using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConfigKeyValueRepository : IRepository<ConfigKeyValue>
    {
        Task<List<ConfigKeyMetadataViewModel>> GetConfigKeyMetadataAsync(int companyId);

        Task<List<ConfigKeyValue>> GetConfigKeyValuesByIds(List<long> configKeyValueIds);

        Task<ConfigKeyValue> GetConfigKeyValueByKeyName(string keyName, int companyId);
    }
}