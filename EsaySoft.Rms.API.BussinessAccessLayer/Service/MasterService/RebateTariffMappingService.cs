using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class RebateTariffMappingService : IRebateTariffMappingService
    {
        private readonly ILogger<RebateTariffMappingService> _logger;
        private IRebateTariffMappingRepository _rebateTariffMappingRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public RebateTariffMappingService(IRebateTariffMappingRepository rebateTariffMappingRepository, ILogger<RebateTariffMappingService> logger, ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> localizer)
        {
            _logger = logger;
            _rebateTariffMappingRepository = rebateTariffMappingRepository;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }

        public async Task<BaseViewModel> SaveRebateTariffMapping(List<RebateTariffMappingViewModel> lstrebatemasterviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            if (lstrebatemasterviewmodel != null && lstrebatemasterviewmodel.Count > 0)
            {
                foreach (RebateTariffMappingViewModel item in lstrebatemasterviewmodel)
                {
                    RebateTariffMapping rebatetarMapping = new RebateTariffMapping();
                    rebatetarMapping.RebateTariffMappingId = item.RebateTariffMappingId;
                    rebatetarMapping.RebateId = item.RebateId;
                    rebatetarMapping.TariffComponentId = item.TariffComponentId;
                    rebatetarMapping.RebateStartMonthId = item.RebateStartMonthId;
                    rebatetarMapping.RebateEndMonthId = item.RebateEndMonthId;
                    // rebateConMapping.finye = item.FinancialYearDetailId;
                    rebatetarMapping.IsActive = true;
                    rebatetarMapping.IsDeleted = false;

                    if (item.RebateTariffMappingId > 0)
                    {
                        rebatetarMapping.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        rebatetarMapping.Updatedby = _signedInUserService.CurrentUserName();
                    }
                    else
                    {
                        rebatetarMapping.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        rebatetarMapping.Createdby = _signedInUserService.CurrentUserName();
                    }

                    if (item.RebateTariffMappingId > 0)
                        _rebateTariffMappingRepository.Update(rebatetarMapping);
                    else
                        _rebateTariffMappingRepository.Add(rebatetarMapping);
                    await _rebateTariffMappingRepository.Save();
                }
            }

            baseViewModel.Data = (int)1;
            baseViewModel.StatusMessage =  _localizer["SaveSuccess"];    // "Save Successfull";
            return baseViewModel;
        }

        public async Task<RebateTariffMappingViewModel> GetRebateTariffMappingById(int id)
        {
            return await _rebateTariffMappingRepository.GetRebateTariffMappingById(id);
        }

        public async Task<IList<RebateTariffMappingViewModel>> GetAllRebateTariffMapping(BaseSearchShortParams paramsObj)
        {
            return await _rebateTariffMappingRepository.GetAllRebateTariffMapping(paramsObj);
        }

        public async Task<BaseViewModel> DeleteRebateTariffMapping(long rebateConId)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            RebateTariffMappingViewModel objrebateCommap = new RebateTariffMappingViewModel();
            objrebateCommap = await _rebateTariffMappingRepository.GetRebateTariffMappingById(rebateConId);
            if (objrebateCommap != null)
            {
                RebateTariffMapping objrebate = new RebateTariffMapping();
                objrebate.RebateTariffMappingId = objrebateCommap.RebateTariffMappingId;
                objrebate.RebateId = objrebateCommap.RebateId;
                objrebate.TariffComponentId = objrebateCommap.TariffComponentId;
                objrebate.RebateStartMonthId = objrebateCommap.RebateStartMonthId;
                objrebate.RebateEndMonthId = objrebateCommap.RebateStartMonthId;
                objrebate.IsActive = false;
                objrebate.IsDeleted = true;
                objrebate.Createdby = _signedInUserService.CurrentUserName();
                objrebate.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                objrebate.Updatedby = _signedInUserService.CurrentUserName();
                objrebate.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                _rebateTariffMappingRepository.Update(objrebate);

                await _rebateTariffMappingRepository.Save();
            }

            baseViewModel.Data = (int)1;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
