using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IParameterConfigService
    {
        Task<List<ConfigKeyMetadataViewModel>> GetConfigKeyMetadataAsync();

        Task<BaseViewModel> SaveConfigKeyValuesAsync(List<ConfigKeyMetadataViewModel> configKeyValueSaveViewModels);

        Task<ConfigKeyValue> GetConfigKeyValueByKeyName(string keyName);
    }
}
