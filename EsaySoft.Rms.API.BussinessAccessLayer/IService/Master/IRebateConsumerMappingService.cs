using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IRebateConsumerMappingService
    {
        Task<BaseViewModel> SaveRebateConsumerMapping(List<RebateConsumerMappingViewModel> lstrebatemasterviewmodel);
        Task<RebateConsumerMappingViewModel> GetRebateConsumerMappingById(int id);
        Task<IList<RebateConsumerMappingViewModel>> GetAllRebateConsumerMapping(BaseSearchShortParams paramsObj);
        Task<BaseViewModel> DeleteRebateConsumerMapping(long rebateConId);
    }
}
