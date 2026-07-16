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
    public class UtilityCompanyService : IUtilityCompanyService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly IUtilityCompanyRepository _utilityCompanyRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public UtilityCompanyService(ISignedInUserService signedInUserService, IUtilityCompanyRepository utilityCompanyRepository, IStringLocalizer<SharedResource> localizer)
        {
            _signedInUserService = signedInUserService;
            _utilityCompanyRepository = utilityCompanyRepository;
            _localizer = localizer;
        }

        /// <summary>
        /// Method to get all utility company
        /// </summary>
        /// <returns></returns>
        public async Task<List<UtilityCompanyViewModel>> GetAllUtilityCompany()
        {
            return await _utilityCompanyRepository.GetAllUtilityCompany();
        }

        /// <summary>
        /// Method to save utility company information
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<BaseViewModel> SaveUtilityCompanyInfo(UtilityCompanyViewModel model)
        {
            BaseViewModel baseViewModel = await ValidateUtilityCompanyData(model);
            if (string.IsNullOrEmpty(baseViewModel.StatusMessage) == false)
            {
                return baseViewModel;
            }
            if (model.Id > 0)
            {
                var utilityCompany = await _utilityCompanyRepository.GetById(model.Id);
                if (utilityCompany == null)
                {
                    baseViewModel.StatusMessage = _localizer["NotFound"];
                    baseViewModel.StatusCode = HttpStatusCode.NotFound.ToString();
                    return baseViewModel;
                }
                utilityCompany.Code = model.Code;
                utilityCompany.Name = model.Name;
                utilityCompany.Updatedby = _signedInUserService.CurrentUserName();
                utilityCompany.UpdatedOn = DateTime.UtcNow;
                _utilityCompanyRepository.Update(utilityCompany);
                await _utilityCompanyRepository.Save();
                baseViewModel.Data = model.Id;
            }
            else
            {
                var _utilityComapny = new UtilityCompany()
                {
                    Id = model.Id,
                    Code = model.Code,
                    Name = model.Name,
                    IsActive = true,
                    Createdby = _signedInUserService.CurrentUserName(),
                    CreatedOn = DateTime.UtcNow
                };
                _utilityCompanyRepository.Add(_utilityComapny);
                await _utilityCompanyRepository.Save();
                baseViewModel.Data = _utilityComapny.Id;
            }
            if (model.Id > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;

        }

        #region Private method
        /// <summary>
        /// Method to validate utility company information before saving
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<BaseViewModel> ValidateUtilityCompanyData(UtilityCompanyViewModel model)
        {
            BaseViewModel baseViewModel = new();

            if (string.IsNullOrWhiteSpace(model.Code))
            {
                baseViewModel.StatusMessage = _localizer["CodeRequired"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                baseViewModel.StatusMessage = _localizer["NameRequired"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            var isDuplicateCode = await _utilityCompanyRepository.IsDuplicateCode(model.Code, model.Id);
            if (isDuplicateCode)
            {
                baseViewModel.StatusMessage = _localizer["DuplicateCode"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            var isDuplicateName = await _utilityCompanyRepository.IsDuplicateName(model.Name, model.Id);
            if (isDuplicateName)
            {
                baseViewModel.StatusMessage = _localizer["DuplicateName"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            return baseViewModel;
        }
        #endregion
    }
}
