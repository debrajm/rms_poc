using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Job
{
    public interface IScheduleJobRepository : IRepository<ScheduleJob>
    {
        Task<ScheduleJob?> GetJobsByParametersAsync(BillGenerationRequestModel req);

        Task<ScheduleJob?> GetById(int jobId);
    }
}
