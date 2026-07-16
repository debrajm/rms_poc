using AutoMapper;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.Repository.IRepository.Job;
using EsaySoft.Rms.API.Service.IService.Job;

namespace EsaySoft.Rms.API.Service.Service.JobService
{
    public class ScheduleJobService : IScheduleJobService
    {
        private readonly IMapper _mapper;
        private readonly IScheduleJobRepository _scheduleJobRepository;

        public ScheduleJobService(IMapper mapper, IScheduleJobRepository scheduleJobRepository)
        {
            _mapper = mapper;
            _scheduleJobRepository = scheduleJobRepository;
        }
        public async Task<int?> CreateSchedulerJob(ScheduleJobViewModel scheduleJobViewModel)
        {
            scheduleJobViewModel.CreatedOn = scheduleJobViewModel.CreatedOn ?? DateTime.UtcNow;
            var job = _mapper.Map<ScheduleJob>(scheduleJobViewModel);
            _scheduleJobRepository.Add(job);
            await _scheduleJobRepository.Save();
            return job.JobId;
        }

        public async Task<ScheduleJobViewModelV2?> GetJobStatus(int jobId)
        {
            var job = await _scheduleJobRepository.GetById(jobId);

            if (job == null)
                return null;

            var result = _mapper.Map<ScheduleJobViewModelV2?>(job);

            if (result != null && !string.IsNullOrWhiteSpace(job.OutputPath))
            {
                var paths = job.OutputPath
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => p.Trim())
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .ToList();

                //Single file
                if (paths.Count == 1)
                    result.FileName = System.IO.Path.GetFileName(result.OutputPath);

                // Multiple files
                if (paths.Count > 1)
                {
                    foreach (var path in paths)
                    {
                        var fileName = System.IO.Path.GetFileName(path);
                        if (!string.IsNullOrWhiteSpace(fileName))
                        {
                            result.Files[fileName] = path;
                        }
                    }
                }
            }

            return result;
        }

        public async Task<ScheduleJobViewModel?> GetJobStatusV2(int jobId)
        {
            var job = await _scheduleJobRepository.GetById(jobId);

            if (job == null)
                return null;

            var result = _mapper.Map<ScheduleJobViewModel?>(job);
            return result;
        }

        public async Task<bool> UpdateSchedulerJob(ScheduleJobViewModel scheduleJobViewModel)
        {
            var job = await _scheduleJobRepository.GetById(scheduleJobViewModel.JobId);
            if (job == null)
                return false;

            // Update only if provided
            if (!string.IsNullOrWhiteSpace(scheduleJobViewModel.Status))
                job.Status = scheduleJobViewModel.Status;

            if (scheduleJobViewModel.StartedOn.HasValue)
                job.StartedOn = scheduleJobViewModel.StartedOn;

            if (scheduleJobViewModel.CompletedOn.HasValue)
                job.CompletedOn = scheduleJobViewModel.CompletedOn;

            if (scheduleJobViewModel.ProcessedItems.HasValue)
                job.ProcessedItems = scheduleJobViewModel.ProcessedItems.Value;

            if (!string.IsNullOrWhiteSpace(scheduleJobViewModel.ErrorMessage))
                job.ErrorMessage = scheduleJobViewModel.ErrorMessage;

            if (!string.IsNullOrWhiteSpace(scheduleJobViewModel.OutputPath))
                job.OutputPath = scheduleJobViewModel.OutputPath;

            if (scheduleJobViewModel.TotalItems.HasValue)
                job.TotalItems = scheduleJobViewModel.TotalItems.Value;

            _scheduleJobRepository.Update(job);
            await _scheduleJobRepository.Save();

            return true;
        }

        public async Task<ScheduleJobViewModelV2?> GetJobStatus(BillGenerationRequestModel req)
        {
            var job = await _scheduleJobRepository.GetJobsByParametersAsync(req);

            if (job == null)
                return null;

            var result = _mapper.Map<ScheduleJobViewModelV2>(job);

            if (result != null)
            {
                result.FileName = string.IsNullOrWhiteSpace(job.OutputPath)
                ? string.Empty
                : System.IO.Path.GetFileName(job.OutputPath);
            }

            return result;
        }
    }
}
