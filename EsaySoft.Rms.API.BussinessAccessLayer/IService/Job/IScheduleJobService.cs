using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Job
{
    public interface IScheduleJobService
    {
        Task<int?> CreateSchedulerJob(ScheduleJobViewModel scheduleJobViewModel);
        Task<ScheduleJobViewModelV2?> GetJobStatus(int jobId);
        Task<bool> UpdateSchedulerJob(ScheduleJobViewModel scheduleJobViewModel);
        Task<ScheduleJobViewModelV2?> GetJobStatus(BillGenerationRequestModel req);
        Task<ScheduleJobViewModel?> GetJobStatusV2(int jobId);
    }
}
