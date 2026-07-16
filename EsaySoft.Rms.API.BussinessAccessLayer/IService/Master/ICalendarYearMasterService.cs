using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ICalendarYearMasterService
    {
        Task<List<Calendaryearmaster>> GetCalendaryearmasters();

    }
}
