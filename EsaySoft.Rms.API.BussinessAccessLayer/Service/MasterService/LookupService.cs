using AutoMapper;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class LookupService : ILookupService
    {
        private readonly ILogger<LookupService> _logger;
        private readonly ILookupRepository _lookupRepository;
        private readonly IMapper _mapper;
        private readonly ISignedInUserService _signedInService;

        public LookupService(ILookupRepository lookupRepository, ILogger<LookupService> logger, IMapper mapper, ISignedInUserService signedInUserService)
        {
            _lookupRepository = lookupRepository;
            _logger = logger;
            _mapper = mapper;
            _signedInService = signedInUserService;
        }

        /// <summary>
        /// Method for get lookup by category
        /// </summary>
        /// <param name="lookupCategory"></param>
        /// <returns></returns>
        public async Task<List<LookupViewModel>> GetByLookupCategory(string lookupCategory)
        {
            var _data = await _lookupRepository.GetByLookupCategory(lookupCategory, _signedInService.CurrentUtilityName());
            if (_data == null || !_data.Any())
            {
                _data = await _lookupRepository.GetByLookupCategory(lookupCategory, string.Empty);
            }

            return _data.ToList();
        }

        /// <summary>
        /// Method to get lookup by syscode
        /// </summary>
        /// <param name="SysCode"></param>
        /// <returns></returns>
        public async Task<LookupViewModel> GetByLookupSysCode(string SysCode)
        {
            var _data = await _lookupRepository.GetByLookupCategory("APPLICATION_STATUS", _signedInService.CurrentUtilityName());
            if (_data == null || !_data.Any())
            {
                _data = await _lookupRepository.GetByLookupCategory("APPLICATION_STATUS", string.Empty);
            }
            var result = _data.FirstOrDefault(s => s.Syscode != null && s.Syscode.ToUpper() == SysCode.ToUpper());

            return result;
        }

        /// <summary>
        /// Method to get lookup by category
        /// </summary>
        /// <param name="LookupCategory"></param>
        /// <returns></returns>
        public async Task<IList<LookupViewModelV2>> GetLookupbyLookupCategory(string LookupCategory)
        {
            var LookupList = await _lookupRepository.GetLookupbyLookupCategory(LookupCategory, _signedInService.CurrentUtilityName());
            if (LookupList == null || !LookupList.Any())
            {
                LookupList = await _lookupRepository.GetLookupbyLookupCategory(LookupCategory, string.Empty);
            }
            var result = _mapper.Map<IList<LookupViewModelV2>>(LookupList);
            return result;
        }

        /// <summary>
        /// Method to get lookup category list
        /// </summary>
        /// <param name="lookupCategory"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<List<Lookup>> GetLookupCategoryList(string lookupCategory)
        {
            var _data = await _lookupRepository.GetLookupCategoryList(lookupCategory, _signedInService.CurrentUtilityName());

            if (_data == null || !_data.Any())
            {
                _data = await _lookupRepository.GetLookupCategoryList(lookupCategory, string.Empty);
            }
            return _data.ToList();
        }
    }
}
