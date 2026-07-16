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
    public class RebateConsumerMappingService : IRebateConsumerMappingService
    {
        private readonly ILogger<RebateConsumerMappingService> _logger;
        private IRebateConsumerMappingRepository _rebateConsumerMappingRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public RebateConsumerMappingService(IRebateConsumerMappingRepository rebateConsumerMappingRepository, ILogger<RebateConsumerMappingService> logger, ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> localizer)
        {
            _logger = logger;
            _rebateConsumerMappingRepository = rebateConsumerMappingRepository;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
        }

        public async Task<BaseViewModel> SaveRebateConsumerMapping(List<RebateConsumerMappingViewModel> lstrebatemasterviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            if (lstrebatemasterviewmodel != null && lstrebatemasterviewmodel.Count > 0)
            {
                foreach (RebateConsumerMappingViewModel item in lstrebatemasterviewmodel)
                {
                    RebateConsumerMapping rebateConMapping = new RebateConsumerMapping();
                    rebateConMapping.RebateConsumerMappingId = item.RebateConsumerMappingId;
                    rebateConMapping.RebateId = item.RebateId;
                    rebateConMapping.ConsumerId = item.ConsumerId;
                    rebateConMapping.RebateStartMonthId = item.RebateStartMonthId;
                    rebateConMapping.RebateEndMonthId = item.RebateEndMonthId;
                    // rebateConMapping.finye = item.FinancialYearDetailId;
                    rebateConMapping.IsActive = true;
                    rebateConMapping.IsDeleted = false;

                    if (item.RebateConsumerMappingId > 0)
                    {
                        rebateConMapping.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        rebateConMapping.Updatedby = _signedInUserService.CurrentUserName();
                    }
                    else
                    {
                        rebateConMapping.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        rebateConMapping.Createdby = _signedInUserService.CurrentUserName();
                    }

                    if (item.RebateConsumerMappingId > 0)
                        _rebateConsumerMappingRepository.Update(rebateConMapping);
                    else
                        _rebateConsumerMappingRepository.Add(rebateConMapping);
                    await _rebateConsumerMappingRepository.Save();
                }

            }

            baseViewModel.Data = (int)1;
            baseViewModel.StatusMessage =  _localizer["SaveSuccess"];    // "Save Successfull";
            return baseViewModel;
        }

        public async Task<RebateConsumerMappingViewModel> GetRebateConsumerMappingById(int id)
        {
            return _rebateConsumerMappingRepository.GetRebateConsumerMappingById(id);
        }

        public async Task<IList<RebateConsumerMappingViewModel>> GetAllRebateConsumerMapping(BaseSearchShortParams paramsObj)
        {
            return _rebateConsumerMappingRepository.GetAllRebateConsumerMapping(paramsObj);
        }

        public async Task<BaseViewModel> DeleteRebateConsumerMapping(long rebateConId)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            RebateConsumerMappingViewModel objrebateCommap = new RebateConsumerMappingViewModel();
            objrebateCommap = _rebateConsumerMappingRepository.GetRebateConsumerMappingById(rebateConId);
            if (objrebateCommap != null)
            {
                RebateConsumerMapping objrebate = new RebateConsumerMapping();
                objrebate.RebateConsumerMappingId = objrebateCommap.RebateConsumerMappingId;
                objrebate.RebateId = objrebateCommap.RebateId;
                objrebate.ConsumerId = objrebateCommap.ConsumerId;
                objrebate.RebateStartMonthId = objrebateCommap.RebateStartMonthId;
                objrebate.RebateEndMonthId = objrebateCommap.RebateStartMonthId;
                objrebate.IsActive = false;
                objrebate.IsDeleted = true;
                objrebate.Updatedby = _signedInUserService.CurrentUserName();
                objrebate.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                _rebateConsumerMappingRepository.Update(objrebate);

                await _rebateConsumerMappingRepository.Save();
            }

            baseViewModel.Data = (int)1;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

    }
}
