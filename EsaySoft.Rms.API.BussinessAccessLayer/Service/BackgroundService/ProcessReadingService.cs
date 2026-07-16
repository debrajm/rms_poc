using EsaySoft.Rms.API.Service.IService.BackgroundService;
using System.Threading.Channels;

namespace EsaySoft.Rms.API.Service.Service.BackgroundService
{
    public class BackgroundJob
    {
        public int JobId { get; set; }
        public string JobName { get; set; } = string.Empty;
    }
    public class ProcessReadingService : IProcessReadingService
    {
        private readonly Channel<BackgroundJob> _channel;

        public ProcessReadingService(int capacity = 100)
        {
            // Bounded channel with given capacity
            _channel = Channel.CreateBounded<BackgroundJob>(capacity);
        }

        // Enqueue job
        public async ValueTask EnqueueAsync(int jobId, string jobName)
        {
            var job = new BackgroundJob
            {
                JobId = jobId,
                JobName = jobName
            };

            await _channel.Writer.WriteAsync(job);
            Console.WriteLine($"✅ Job Enqueued: {job.JobId} - {job.JobName}");
        }

        // Dequeue job
        public async ValueTask<BackgroundJob> DequeueAsync(CancellationToken cancellationToken)
        {
            var job = await _channel.Reader.ReadAsync(cancellationToken);
            return job;
        }
    }
}
