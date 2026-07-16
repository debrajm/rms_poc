using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class UtilityService : IUtilityService
    {
        private readonly ILogger<UtilityService> _logger;
        private readonly IUtilityRepository _utilityrepository;
        private readonly ISignedInUserService _signedInUserService;
        public UtilityService(ILogger<UtilityService> logger, IUtilityRepository utilityrepository, ISignedInUserService signedInUserService)
        {
            _logger = logger;
            _utilityrepository = utilityrepository;
            _signedInUserService = signedInUserService;
        }
        public async Task<IList<UtilityViewModel>> GetAllUtility(BaseSearchShortParams paramsObj)
        {
            return _utilityrepository.GetAllUtility(paramsObj);
        }

        public async Task<UtilityViewModel> GetUtilityById(int utilityid)
        {
            return _utilityrepository.GetUtilityById(utilityid);
        }
    }
}
