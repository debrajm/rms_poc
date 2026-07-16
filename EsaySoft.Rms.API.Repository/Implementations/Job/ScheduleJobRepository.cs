using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Job;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EsaySoft.Rms.API.Repository.Implementations.Job
{
    public class ScheduleJobRepository : Repository<ScheduleJob>, IScheduleJobRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        public ScheduleJobRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ScheduleJob?> GetById(int jobId)
        {
            return await _dbContext.ScheduleJobs.FirstOrDefaultAsync(j => j.JobId == jobId);
        }

        public async Task<ScheduleJob?> GetJobsByParametersAsync(BillGenerationRequestModel req)
        {
            var allJobs = await _dbContext.ScheduleJobs
                .Where(j => j.JobType == req.JobType && j.IsActive == true && j.Createdby == req.Createdby)
                .ToListAsync();

            var matchedJob = allJobs
                .Select(j =>
                {
                    try
                    {
                        var param = JsonSerializer.Deserialize<BillJobParameters>(j.ParametersJson ?? string.Empty);
                        return new { Job = j, Param = param };
                    }
                    catch
                    {
                        return null;
                    }
                })
                .Where(x => x != null
                            && x.Param?.BillGroupId == req.BillGroupId
                            && x.Param?.FinYearId == req.FinYearId
                            && x.Param?.FinYearDetailId == req.FinYearDetailId
                            && x.Param?.AdminHierarchyId == req.AdminHierarchyId)
                .Select(x => x?.Job)
                .OrderByDescending(j => j?.CreatedOn)
                .FirstOrDefault();

            return matchedJob;
        }
    }
}
