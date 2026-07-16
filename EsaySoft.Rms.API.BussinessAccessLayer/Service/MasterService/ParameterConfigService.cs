using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ParameterConfigService : IParameterConfigService
    {
        private readonly IConfigKeyValueRepository _configKeyValueRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ParameterConfigService(IConfigKeyValueRepository configKeyValueRepository, ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> localizer)
        {
            _configKeyValueRepository = configKeyValueRepository;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }

        /// <summary>
        /// Method to get the list of config key metadata which will be used to display the config key value in UI. 
        /// </summary>
        /// <returns></returns>
        public async Task<List<ConfigKeyMetadataViewModel>> GetConfigKeyMetadataAsync()
        {
            return await _configKeyValueRepository.GetConfigKeyMetadataAsync(_signedInUserService.CurrentCompanyId());
        }

        /// <summary>
        /// Method to save the config key values based on the config key metadata.
        /// </summary>
        /// <param name="configKeyValueSaveViewModels"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveConfigKeyValuesAsync(List<ConfigKeyMetadataViewModel> configKeyValueSaveViewModels)
        {
            BaseViewModel baseViewModel = new();
            List<ConfigKeysViewModel> data = configKeyValueSaveViewModels.SelectMany(x => x.Data ?? new List<ConfigKeysViewModel>()).ToList();

            var _newRecords = data.Where(x => x.ConfigKeyValueId == 0).ToList();
            var _updateRecords = data.Where(x => x.ConfigKeyValueId != 0).ToList();

            AddParaterConfigData(_newRecords);
            await UpdateParameterConfigData(_updateRecords);
            await _configKeyValueRepository.Save();
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];

            return baseViewModel;
        }

        /// <summary>
        /// Method to get the config key value based on the key name which will be used to display the config key value in UI.
        /// </summary>
        /// <param name="keyName"></param>
        /// <returns></returns>
        public async Task<ConfigKeyValue> GetConfigKeyValueByKeyName(string keyName)
        {
            return await _configKeyValueRepository.GetConfigKeyValueByKeyName(keyName, _signedInUserService.CurrentCompanyId());
        }

        #region Private Methods

        /// <summary>
        /// Method to add the new config key values in database based on the config key metadata.
        /// </summary>
        /// <param name="paraterConfigData"></param>
        public void AddParaterConfigData(List<ConfigKeysViewModel> paraterConfigData)
        {
            if (paraterConfigData.Count > 0)
            {
                var _finalNewEntry = new List<ConfigKeyValue>();
                foreach (var item in paraterConfigData)
                {
                    if (!string.IsNullOrEmpty(item.Key) && !string.IsNullOrEmpty(item.Value))
                    {
                        var configkeyValueObjects = new ConfigKeyValue()
                        {
                            Id = 0,
                            CompanyId = _signedInUserService.CurrentCompanyId(),
                            ConfigKeyId = item.KeyId,
                            Value = item.Value,
                            EffectiveFrom = DateTime.UtcNow,
                            EffectiveTo = item.EffectiveTo ?? DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc),
                            IsActive = true,
                            Remarks = item.Remarks,
                            Createdby = _signedInUserService.CurrentUserName(),
                            CreatedOn = DateTime.UtcNow
                        };
                        _finalNewEntry.Add(configkeyValueObjects);
                    }
                }
                if (_finalNewEntry.Count > 0)
                    _configKeyValueRepository.AddRange(_finalNewEntry);
            }
        }

        /// <summary>
        /// Method to update the existing config key values in database based on the config key metadata. 
        /// </summary>
        /// <param name="paraterConfigData"></param>
        /// <returns></returns>
        public async Task UpdateParameterConfigData(List<ConfigKeysViewModel> paraterConfigData)
        {
            if (paraterConfigData.Count > 0)
            {
                var _finalUpdateEntry = await _configKeyValueRepository.GetConfigKeyValuesByIds(paraterConfigData.Select(x => x.ConfigKeyValueId).ToList());
                foreach (var item in _finalUpdateEntry)
                {
                    var currentItem = paraterConfigData.FirstOrDefault(x => x.ConfigKeyValueId == item.Id);
                    if (currentItem != null && !string.IsNullOrEmpty(currentItem.Value))
                    {
                        item.Value = currentItem.Value;
                        item.EffectiveTo = currentItem.EffectiveTo ?? DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc);
                        item.Remarks = currentItem.Remarks;
                        item.Updatedby = _signedInUserService.CurrentUserName();
                        item.UpdatedOn = DateTime.UtcNow;
                    }
                }
                _configKeyValueRepository.UpdateRange(_finalUpdateEntry);
            }
        }

        #endregion
    }
}