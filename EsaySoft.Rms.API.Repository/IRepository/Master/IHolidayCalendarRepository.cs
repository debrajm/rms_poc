using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IHolidayCalendarRepository : IRepository<Holidaycalendar>
    {
        IList<HolyDayViewModel> GetHolidayListYearWise(HolidayArguments paramsObj);
        IList<HolyDayViewModel> GetWeekEndByParam(HolidayArguments paramsObj);
        HolyDayViewModel GetHolidayById(int Id);
        IList<HolyDayViewModel> GetDistinctWeekendYearWise(int YearId);
        IList<int> GetHolidaycalendarIdByDate(DateTime date);
    }
}
