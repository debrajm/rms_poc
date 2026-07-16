using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConfigKeyValueRepository : Repository<ConfigKeyValue>, IConfigKeyValueRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ConfigKeyValueRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method to get the list of config key metadata with their values for a specific company. 
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public async Task<List<ConfigKeyMetadataViewModel>> GetConfigKeyMetadataAsync(int companyId)
        {
            var _configkeys = await _dbContext.ConfigKeyMasters.Where(x => x.IsActive == true).ToListAsync();
            var _distinctGroupNames = _configkeys.Select(x => new { x.GroupName, x.GroupSequenceNo }).Distinct().ToList();
            var _configKeyValues = await _dbContext.ConfigKeyValues.Where(x => x.CompanyId == companyId).ToListAsync();

            var _result = new List<ConfigKeyMetadataViewModel>();

            if (_distinctGroupNames.Any())
            {
                foreach (var group in _distinctGroupNames.OrderBy(s => s.GroupSequenceNo).ToList())
                {
                    var filteredConfigKeys = _configkeys.Where(x => x.GroupName.ToLower() == group.GroupName.ToLower()).OrderBy(s => s.SequenceNo).ToList();
                    var configKeysViewModels = new List<ConfigKeysViewModel>();

                    foreach (var configKey in filteredConfigKeys)
                    {
                        configKeysViewModels.Add(new ConfigKeysViewModel
                        {
                            KeyId = configKey.Id,
                            ConfigKeyValueId = 0,
                            Key = configKey.Key,
                            DisplayName = configKey.DisplayName,
                            Description = configKey.Description,
                            DataTypeId = configKey.DataTypeId,
                            ControlTypeId = configKey.ControlTypeId,
                            SequenceNo = configKey.SequenceNo,
                            IsRequired = configKey.IsRequired,
                            IsReadOnly = configKey.IsReadOnly,
                            Value = configKey.DefaultValue,
                            OptionsJson = configKey.OptionsJson,
                            EffectiveFrom = null,
                            EffectiveTo = null,
                            Remarks = null,
                            DefaultValue = configKey.DefaultValue
                        });
                    }

                    var _configKeyMetadata = new ConfigKeyMetadataViewModel
                    {
                        GroupName = group.GroupName,
                        GroupSequenceNo = group.GroupSequenceNo,
                        Data = configKeysViewModels
                    };
                    if (_configKeyMetadata.Data != null && _configKeyMetadata.Data.Any())
                    {
                        foreach (var item in _configKeyMetadata.Data)
                        {
                            var _configKeyValue = _configKeyValues.Where(x => x.ConfigKeyId == item.KeyId).FirstOrDefault();
                            if (_configKeyValue != null)
                            {
                                item.ConfigKeyValueId = _configKeyValue.Id;
                                item.Value = _configKeyValue.Value;
                                item.EffectiveFrom = _configKeyValue.EffectiveFrom;
                                item.EffectiveTo = _configKeyValue.EffectiveTo;
                                item.Remarks = _configKeyValue.Remarks;
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(item.DefaultValue))
                                {
                                    item.Value = item.DefaultValue;
                                }
                            }
                        }
                    }
                    _result.Add(_configKeyMetadata);
                }
            }

            return _result;
        }

        /// <summary>
        /// Method to get the config key value by key name for a specific company.
        /// </summary>
        /// <param name="keyName"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public async Task<ConfigKeyValue> GetConfigKeyValueByKeyName(string keyName, int companyId)
        {
            var _data = await (from ckv in _dbContext.ConfigKeyValues
                               join ckm in _dbContext.ConfigKeyMasters on ckv.ConfigKeyId equals ckm.Id
                               where ckm.Key.ToLower() == keyName.ToLower() && ckv.CompanyId == companyId
                               select ckv).FirstOrDefaultAsync();

            if (_data == null)
            {
                var _configKeyMaster = await _dbContext.ConfigKeyMasters.Where(x => x.Key.ToLower() == keyName.ToLower()).FirstOrDefaultAsync();
                if (_configKeyMaster != null)
                {
                    _data = new ConfigKeyValue
                    {
                        CompanyId = companyId,
                        ConfigKeyId = _configKeyMaster.Id,
                        Value = _configKeyMaster.DefaultValue,
                        EffectiveFrom = DateTime.UtcNow,
                        EffectiveTo = DateTime.UtcNow.AddYears(100)
                    };
                }
            }
            return _data;
        }

        /// <summary>
        /// Method to get the list of config key values by their ids.
        /// </summary>
        /// <param name="configKeyValueIds"></param>
        /// <returns></returns>
        public async Task<List<ConfigKeyValue>> GetConfigKeyValuesByIds(List<long> configKeyValueIds)
        {
            return await _dbContext.ConfigKeyValues.Where(x => configKeyValueIds.Contains(x.Id)).ToListAsync();
        }
    }
}
