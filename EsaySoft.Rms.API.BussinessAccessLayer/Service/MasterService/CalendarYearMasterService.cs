using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class CalendarYearMasterService : ICalendarYearMasterService
    {
        private readonly ILogger<CalendarYearMasterService> _logger;
        private readonly ICalendarYearMasterRepository _calendarYearMasRepository;

        public CalendarYearMasterService(ICalendarYearMasterRepository calendarYearMasRepository, ILogger<CalendarYearMasterService> logger)
        {
            _calendarYearMasRepository = calendarYearMasRepository;
            _logger = logger;
        }

        public async Task<List<Calendaryearmaster>> GetCalendaryearmasters()
        {
            return await _calendarYearMasRepository.GetCalendaryearmasters();
        }
    }
}
