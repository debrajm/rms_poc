using EsaySoft.Rms.API.Service.Service.BackgroundService;

namespace EsaySoft.Rms.API.Service.IService.BackgroundService
{
    public interface IProcessReadingService
    {
        ValueTask EnqueueAsync(int jobId, string jobName);
        ValueTask<BackgroundJob> DequeueAsync(CancellationToken cancellationToken);
    }
}
