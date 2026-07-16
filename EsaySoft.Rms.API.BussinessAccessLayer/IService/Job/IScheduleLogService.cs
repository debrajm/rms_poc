using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;

namespace EsaySoft.Rms.API.Service.IService.Job
{
    public interface IScheduleLogService
    {
        Task<BaseViewModel> SaveSchedulerLog(string url);
        Task<IList<ScheduleLogViewModel>> GetUnScheduledTask();

        Task<bool> UpdateScheduleLogStatus(ScheduleLogProcessTypeViewModel logProcessTypeViewModel);
    }
}
