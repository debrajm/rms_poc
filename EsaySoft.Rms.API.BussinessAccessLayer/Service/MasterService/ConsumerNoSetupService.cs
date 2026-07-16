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
    public class ConsumerNoSetupService : IConsumerNoSetupService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IConsumerNoSetupRepository _consumerNoSetupRepository;
        private readonly IConsumerNoSetupDetailRepository _consumerNoSetupDetailRepository;

        public ConsumerNoSetupService(ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> localizer, IConsumerNoSetupRepository consumerNoSetupRepository,
                                        IConsumerNoSetupDetailRepository consumerNoSetupDetailRepository)
        {
            _signedInUserService = signedInUserService;
            _localizer = localizer;
            _consumerNoSetupRepository = consumerNoSetupRepository;
            _consumerNoSetupDetailRepository = consumerNoSetupDetailRepository;
        }

        /// <summary>
        /// Method to Delete Consumer No Setup Field Info By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> DeleteConsumerNOSetupFieldInfoById(int id)
        {
            BaseViewModel baseViewModel = new();

            var data = await _consumerNoSetupRepository.GetConsumerNoSetupDetailById(id);
            if (data == null)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.NotFound.ToString();
                return baseViewModel;
            }

            var deleteResult = await _consumerNoSetupDetailRepository.Delete(id);
            if (!deleteResult)
            {
                baseViewModel.StatusMessage = _localizer["DeleteFailed"];
                baseViewModel.StatusCode = HttpStatusCode.InternalServerError.ToString();
                return baseViewModel;
            }

            await _consumerNoSetupDetailRepository.Save();

            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        /// <summary>
        /// Method to Get All Consumer No Setups
        /// </summary>
        /// <returns></returns>
        public async Task<List<ConsumerNoSetupViewModel>> GetAllConsumerNoSetups()
        {
            return await _consumerNoSetupRepository.GetAllConsumerNoSetups();
        }

        /// <summary>
        /// Method to Get Consumer No Setup By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ConsumerNoSetupViewModel> GetConsumerNoSetupById(int id)
        {
            return await _consumerNoSetupRepository.GetConsumerNoSetupById(id);
        }

        /// <summary>
        /// Method to Get Consumer Setup Field Type List
        /// </summary>
        /// <returns></returns>
        public async Task<List<FieldTypeInfo>> GetConsumerSetupFieldTypeList()
        {
            return await _consumerNoSetupRepository.GetConsumerSetupFieldTypeList();
        }

        /// <summary>
        /// Method to Save Consumer No Setup Data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveConsumerNoSetup(ConsumerNoSetupViewModel model)
        {
            BaseViewModel baseViewModel = new();
            var existingData = await _consumerNoSetupRepository.GetConsumerNoSetupById(model.Id);

            if (model.Id == 0)
            {
                var _checkExisting = await _consumerNoSetupRepository.GetConsumerNoSetupByCompanyServiceUtility(_signedInUserService.CurrentCompanyId(), _signedInUserService.CurrentServiceId(),
                                                                                                                _signedInUserService.CurrentUtilityId());
                if (_checkExisting == true)
                {
                    baseViewModel.StatusMessage = _localizer["ConsumerNoSetupAlreadyExists"];
                    baseViewModel.StatusCode = HttpStatusCode.Conflict.ToString();
                    return baseViewModel;
                }
            }
            if (model != null)
            {
                var consumerNoSetup = new ConsumerNoSetup()
                {
                    Id = model.Id,
                    CompanyId = _signedInUserService.CurrentCompanyId(),
                    ServiceId = _signedInUserService.CurrentServiceId(),
                    UtilityId = _signedInUserService.CurrentUtilityId(),
                    StartNumber = model.StartNumber,
                    IncrementedBy = model.IncrementedBy,
                    TotalLength = model.TotalLength,
                    IsZeroPadding = true,
                    IsActive = true,
                    ConsumerNoSetupDetails = new List<ConsumerNoSetupDetail>(),
                    Createdby = model.Id > 0 ? existingData.CreatedBy : _signedInUserService.CurrentUserName(),
                    CreatedOn = model.Id > 0 ? existingData.CreatedOn : DateTime.UtcNow,
                    Updatedby = model.Id > 0 ? _signedInUserService.CurrentUserName() : null,
                    UpdatedOn = model.Id > 0 ? DateTime.UtcNow : null
                };

                if (model.HierarchyData != null && model.HierarchyData.Any())
                {
                    foreach (var item in model.HierarchyData)
                    {

                        var setupDetail = new ConsumerNoSetupDetail()
                        {
                            Id = item.Id,
                            ConsumerNoSetupId = consumerNoSetup.Id,
                            FieldLength = item.FieldLength,
                            FieldTypeId = item.FieldTypeId,
                            IsActive = true,
                            Createdby = model.Id > 0 ? existingData.CreatedBy : _signedInUserService.CurrentUserName(),
                            CreatedOn = model.Id > 0 ? existingData.CreatedOn : DateTime.UtcNow,
                            Updatedby = model.Id > 0 ? _signedInUserService.CurrentUserName() : null,
                            UpdatedOn = model.Id > 0 ? DateTime.UtcNow : null
                        };
                        consumerNoSetup.ConsumerNoSetupDetails.Add(setupDetail);
                    }
                }

                if (model.Id > 0)
                    _consumerNoSetupRepository.Update(consumerNoSetup);
                else
                    _consumerNoSetupRepository.Add(consumerNoSetup);

                await _consumerNoSetupRepository.Save();

                baseViewModel.Data = consumerNoSetup.Id;
                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            }
            return baseViewModel;
        }
    }
}