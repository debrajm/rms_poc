using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ConnectionPurposeService : IConnectionPurposeService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IConnectionPurposeRepository _connectionPurposeRepository;

        public ConnectionPurposeService(ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> localizer, IConnectionPurposeRepository connectionPurposeRepository)
        {
            _signedInUserService = signedInUserService;
            _localizer = localizer;
            _connectionPurposeRepository = connectionPurposeRepository;
        }

        /// <summary>
        /// Method for delete Connection Purpose by id
        /// </summary>
        /// <param name="bankId"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> DeleteConsumerPurposeById(int bankId)
        {
            BaseViewModel baseViewModel = new();
            var data = await _connectionPurposeRepository.GetById(bankId);
            if (data == null)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.NotFound.ToString();
                return baseViewModel;
            }
            data.IsActive = false;
            data.IsDeleted = true;
            data.Updatedby = _signedInUserService.CurrentUserName();
            data.UpdatedOn = DateTime.UtcNow;
            _connectionPurposeRepository.Update(data);
            await _connectionPurposeRepository.Save();
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        /// <summary>
        /// Method for get all Connection Purposes
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<ConnectionPurposeViewModel> dataList, int totalRecords)> GetAllConsumerPurposesAsync(BaseSearchShortParams searchParams)
        {
            return await _connectionPurposeRepository.GetAllConsumerPurposesAsync(searchParams);
        }

        /// <summary>
        /// Method for get Connection Purpose by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ConnectionPurposeViewModel> GetConsumerPurposeById(int id)
        {
            return await _connectionPurposeRepository.GetConsumerPurposeById(id);
        }

        /// <summary>
        /// Method for save and update Connection Purpose
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveConsumerPurposeData(ConnectionPurposeViewModel model)
        {
            BaseViewModel baseViewModel = await ValidateConnectionPurposeData(model);
            if (!string.IsNullOrEmpty(baseViewModel.StatusMessage))
            {
                return baseViewModel;
            }

            if (model.Id > 0)
            {
                var existingData = await _connectionPurposeRepository.GetById(model.Id);
                if (existingData == null)
                {
                    baseViewModel.StatusMessage = _localizer["NotFound"];
                    baseViewModel.StatusCode = HttpStatusCode.NotFound.ToString();
                    return baseViewModel;
                }
                existingData.Code = model.Code;
                existingData.ShortDescription = model.ShortDescription;
                existingData.LongDescription = model.LongDescription;
                existingData.Updatedby = _signedInUserService.CurrentUserName();
                existingData.UpdatedOn = DateTime.UtcNow;
                _connectionPurposeRepository.Update(existingData);
                await _connectionPurposeRepository.Save();
                baseViewModel.Data = model.Id;
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                
            }
            else
            {
                var newData = new DataAccessLayer.Models.Master.ConnectionPurpose
                {
                    Code = model.Code,
                    ShortDescription = model.ShortDescription,
                    LongDescription = model.LongDescription,
                    Createdby = _signedInUserService.CurrentUserName(),
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    IsDeleted = false
                };
                _connectionPurposeRepository.Add(newData);
                await _connectionPurposeRepository.Save();
                baseViewModel.Data = newData.Id;
                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();                
            }
            return baseViewModel;
        }

        #region Private Method
        /// <summary>
        /// Method to validate connection purpose data for duplicates
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<BaseViewModel> ValidateConnectionPurposeData(ConnectionPurposeViewModel model)
        {
            BaseViewModel baseViewModel = new();

            // Check for duplicate Code
            if (!string.IsNullOrWhiteSpace(model.Code))
            {
                var isDuplicateCode = await _connectionPurposeRepository.VerifyConnectionPurposeCode(model.Code, model.Id);
                if (isDuplicateCode)
                {
                    baseViewModel.StatusMessage = _localizer["DuplicateConnectionPurposeCode"];
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }
            }

            // Check for duplicate Short Description
            if (!string.IsNullOrWhiteSpace(model.ShortDescription))
            {
                var isDuplicateShortDescription = await _connectionPurposeRepository.VerifyConnectionPurposeShortDescription(model.ShortDescription, model.Id);
                if (isDuplicateShortDescription)
                {
                    baseViewModel.StatusMessage = _localizer["DuplicateConnectionPurposeShortDescription"];
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }
            }

            return baseViewModel;
        }
        #endregion
    }
}
