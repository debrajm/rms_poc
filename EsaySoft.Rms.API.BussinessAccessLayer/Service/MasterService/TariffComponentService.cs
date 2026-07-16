using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class TariffComponentService : ITariffComponentService
    {
        private readonly ILogger<TariffComponentService> _logger;
        private readonly ITariffComponentRepository _tariffcomponentrepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public TariffComponentService(ILogger<TariffComponentService> logger, ITariffComponentRepository tariffcomponentrepository, ISignedInUserService signedInUserService,
                                        IStringLocalizer<SharedResource> localizer)
        {
            _logger = logger;
            _tariffcomponentrepository = tariffcomponentrepository;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }

        /// <summary>
        /// Method for Save Tariff Component Data
        /// </summary>
        /// <param name="tariffcomponentviewmodel"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveTariffComponent(TariffComponentViewModel tariffcomponentviewmodel)
        {
            BaseViewModel baseViewModel = await ValidateTariffComponentData(tariffcomponentviewmodel);
            if (!string.IsNullOrEmpty(baseViewModel.StatusMessage))
            {
                baseViewModel.Data = (int)tariffcomponentviewmodel.Tariffcomponentid;
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            if (tariffcomponentviewmodel.Tariffcomponentid > 0)
            {   // for update records
                var tariff_componentviewmodel = await _tariffcomponentrepository.GetById(tariffcomponentviewmodel.Tariffcomponentid);

                tariff_componentviewmodel.TariffComponentId = tariffcomponentviewmodel.Tariffcomponentid;
                tariff_componentviewmodel.TariffComponentSysCode = tariffcomponentviewmodel.Tariffcomponentsyscode;
                tariff_componentviewmodel.TariffComponentShortDesc = tariffcomponentviewmodel.Tariffcomponentshortdesc;
                tariff_componentviewmodel.TariffComponentLongDesc = tariffcomponentviewmodel.Tariffcomponentlongdesc;
                tariff_componentviewmodel.SubLedgerId = tariffcomponentviewmodel.SubLedgerId;
                tariff_componentviewmodel.IsTODApply = tariffcomponentviewmodel.IsTODApply;
                tariff_componentviewmodel.CategoryTypeId = tariffcomponentviewmodel.CategoryTypeId;
                tariff_componentviewmodel.LedgerId = tariffcomponentviewmodel.LedgerId;
                tariff_componentviewmodel.TODSetupId = tariffcomponentviewmodel.TODSetupId;
                tariff_componentviewmodel.UOMId = tariffcomponentviewmodel.UOMId;
                tariff_componentviewmodel.Updatedby = _signedInUserService.CurrentUserName();
                _tariffcomponentrepository.Update(tariff_componentviewmodel);
            }
            else
            {
                Tariffcomponent tariffComponent = new();
                // for insert records
                tariffComponent.TariffComponentId = tariffcomponentviewmodel.Tariffcomponentid;
                tariffComponent.TariffComponentSysCode = tariffcomponentviewmodel.Tariffcomponentsyscode;
                tariffComponent.TariffComponentShortDesc = tariffcomponentviewmodel.Tariffcomponentshortdesc;
                tariffComponent.TariffComponentLongDesc = tariffcomponentviewmodel.Tariffcomponentlongdesc;
                tariffComponent.ServiceId = tariffcomponentviewmodel.Serviceid == 0 ? 1 : tariffcomponentviewmodel.Serviceid;
                tariffComponent.SubLedgerId = tariffcomponentviewmodel.SubLedgerId;
                tariffComponent.IsTODApply = tariffcomponentviewmodel.IsTODApply;
                tariffComponent.LedgerId = tariffcomponentviewmodel.LedgerId;
                tariffComponent.CategoryTypeId = tariffcomponentviewmodel.CategoryTypeId;
                tariffComponent.TODSetupId = tariffcomponentviewmodel.TODSetupId;
                tariffComponent.UOMId = tariffcomponentviewmodel.UOMId;
                tariffComponent.Createdby = _signedInUserService.CurrentUserName();
                _tariffcomponentrepository.Add(tariffComponent);
            }
            await _tariffcomponentrepository.Save();

            baseViewModel.Data = (int)tariffcomponentviewmodel.Tariffcomponentid;
            if (tariffcomponentviewmodel.Tariffcomponentid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        /// <summary>
        /// Method to get all Tariff Component records based on search and pagination parameters
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        public async Task<IList<TariffComponentViewModel>> GetAllTariffComponent(BaseSearchShortParams paramsObj)
        {
            return _tariffcomponentrepository.GetAllTariffComponent(paramsObj);
        }

        /// <summary>
        /// Method to get Tariff Component record based on TariffComponentId
        /// </summary>
        /// <param name="tariffComponentId"></param>
        /// <returns></returns>
        public async Task<TariffComponentViewModel> GetTariffComponentById(long tariffComponentId)
        {
            return _tariffcomponentrepository.GetTariffComponentById(tariffComponentId);
        }

        /// <summary>
        /// Method to delete Tariff Component record based on TariffComponentId. 
        /// </summary>
        /// <param name="tariffComponentId"></param>
        /// <param name="loggedInUser"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> DeleteTariffComponent(long tariffComponentId, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            var lstTariffCatgTariffCompVM = await _tariffcomponentrepository.GetRecordsByTariffComponnetId(tariffComponentId);

            if (lstTariffCatgTariffCompVM != null && lstTariffCatgTariffCompVM.Count > 0)
            {
                baseViewModel.Data = (int)tariffComponentId;
                baseViewModel.StatusMessage = string.Format(_localizer["DeleteFailureDueToChildRecordsFormat"], CheckMasterPageCode.TariffComponent.GetDescription().ToString(), CheckMasterPageCode.TariffCategory.GetDescription().ToString());
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            var tariffComponent = await _tariffcomponentrepository.GetById(tariffComponentId);
            tariffComponent.IsActive = false;
            tariffComponent.IsDeleted = true;
            tariffComponent.Updatedby = _signedInUserService.CurrentUserName();

            _tariffcomponentrepository.Update(tariffComponent);

            await _tariffcomponentrepository.Save();

            baseViewModel.Data = (int)tariffComponent.TariffComponentId;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        #region Private method
        /// <summary>
        /// Method for validating Tariff Component data before saving the record. 
        /// </summary>
        /// <param name="tariffComponentViewModel"></param>
        /// <returns></returns>
        private async Task<BaseViewModel> ValidateTariffComponentData(TariffComponentViewModel tariffComponentViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            int iCount = await _tariffcomponentrepository.CheckTariffComponentCodeExistance(tariffComponentViewModel.Tariffcomponentid, tariffComponentViewModel.Tariffcomponentsyscode);
            if (iCount > 0)
            {
                baseViewModel.Data = (int)tariffComponentViewModel.Tariffcomponentid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.TariffComponent.GetDescription().ToString());
            }

            if (tariffComponentViewModel.IsTODApply && (!tariffComponentViewModel.TODSetupId.HasValue || tariffComponentViewModel.TODSetupId == 0))
            {
                baseViewModel.Data = (int)tariffComponentViewModel.Tariffcomponentid;
                baseViewModel.StatusMessage = _localizer["RequiredFieldMissingFormat"];
            }

            if (tariffComponentViewModel.IsTODApply && tariffComponentViewModel.TODSetupId > 0 && tariffComponentViewModel.UOMId > 0)
            {
                var todCount = await _tariffcomponentrepository.CheckTariffComponentTODMapping(tariffComponentViewModel.Tariffcomponentid, tariffComponentViewModel.TODSetupId.Value, tariffComponentViewModel.UOMId.Value);
                if (todCount > 0)
                {
                    baseViewModel.Data = (int)tariffComponentViewModel.Tariffcomponentid;
                    baseViewModel.StatusMessage = _localizer["TariffComponentTODMappingExists"];
                }
            }
            return baseViewModel;
        }

        #endregion
    }
}