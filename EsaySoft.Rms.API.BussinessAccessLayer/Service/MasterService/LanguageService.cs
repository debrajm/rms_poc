using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class LanguageService : ILanguageService
    {

        private readonly ILogger<LanguageService> _logger;
        private readonly ILanguageRepository _languageRepository;

        public LanguageService(ILanguageRepository languageRepository, ILogger<LanguageService> logger)
        {
            _languageRepository = languageRepository;
            _logger = logger;
        }

        public async Task<List<Language>> GetAllLanguagesAsync()
        {
            return await _languageRepository.GetAllLanguagesAsync();
        }
    }
}
