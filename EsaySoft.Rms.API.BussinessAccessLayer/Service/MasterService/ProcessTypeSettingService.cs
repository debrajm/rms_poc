using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ProcessTypeSettingService 
    {

        private readonly ILogger<ProcessTypeSettingService> _logger;
        private IProcessTypeSettingRepository _processCreationDetailRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public ProcessTypeSettingService(ILogger<ProcessTypeSettingService> logger, IProcessTypeSettingRepository processCreationDetailRepository, IStringLocalizer<SharedResource> localizer)
        {
            _logger = logger;
            _processCreationDetailRepository = processCreationDetailRepository;
            _localizer = localizer;
        }
        public async Task<List<Processtype>> GetAllProcesstypes1()
        {
            return null; // await _processCreationDetailRepository.GetAllProcesstypes();
        }

        public async Task<BaseViewModel> SaveProcessCreationData(ProcessTypeSettingViewModel processCreationDetailViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            baseViewModel.Data = 1;
            baseViewModel.StatusMessage =  _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<List<ProcessTypeSettingViewModel>> GetProcessSettings()
        {
            return null; // await _processCreationDetailRepository.GetProcessSettings();
        }

        public async Task<ProcessTypeSettingViewModel> GetProcesstypesetting(int id)
        {
            return  null; // _processCreationDetailRepository.GetProcesstypesetting(id);
        }

        public async Task<BaseViewModel> DeleteProcesstypesetting(int processTypeSetting, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            baseViewModel.Data = 1;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];    //"Delete Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
