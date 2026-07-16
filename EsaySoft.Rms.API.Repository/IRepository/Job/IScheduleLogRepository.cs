using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Job
{
    public interface IScheduleLogRepository : IRepository<ScheduleLog>
    {
        IList<ScheduleLogViewModel> GetTodaysScheduledTask();
        IList<ScheduleLogViewModel> GetUnScheduledTask();

        Task<ScheduleLog> GetScheduleLog(long id);
        int GetDuplicateScheduleLog(long processDetailId, DateTime dateTime);
    }
}
