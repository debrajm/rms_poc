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
    public interface IRebateTariffMappingService
    {
        Task<BaseViewModel> SaveRebateTariffMapping(List<RebateTariffMappingViewModel> lstrebatemasterviewmodel);
        Task<RebateTariffMappingViewModel> GetRebateTariffMappingById(int id);
        Task<IList<RebateTariffMappingViewModel>> GetAllRebateTariffMapping(BaseSearchShortParams paramsObj);
        Task<BaseViewModel> DeleteRebateTariffMapping(long rebateConId);
    }
}
