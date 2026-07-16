using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IUtilityService
    {
        Task<IList<UtilityViewModel>> GetAllUtility(BaseSearchShortParams paramsObj);
        Task<UtilityViewModel> GetUtilityById(int utilityId);
    }
}
