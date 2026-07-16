using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.MappingWrapperService
{
    public interface IConsumerInfoMappingService
    {
        Task<ConsumerInfoNewViewModel> MapCustomerInfoAsync(ConsumerInfoNewViewModel vm);
    }
}
