using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IProcessTypeSettingService
    {
        Task<List<Processtype>> GetAllProcesstypes();

        Task<BaseViewModel> SaveProcessCreationData(ProcessTypeSettingViewModel processCreationDetailViewModel);

        Task<List<ProcessTypeSettingViewModel>> GetProcessSettings();

        Task<ProcessTypeSettingViewModel> GetProcesstypesetting(int id);

        Task<BaseViewModel> DeleteProcesstypesetting(int processTypeSetting, int loggedInUser);
    }
}
