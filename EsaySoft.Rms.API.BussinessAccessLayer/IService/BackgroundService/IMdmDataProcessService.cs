using EsaySoft.Rms.API.Service.Service.BackgroundService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.BackgroundService
{
    public interface IMdmDataProcessService
    {
        ValueTask EnqueueAsync(int jobId, string jobName);
        ValueTask<BackgroundJob> DequeueAsync(CancellationToken cancellationToken);
    }
}
