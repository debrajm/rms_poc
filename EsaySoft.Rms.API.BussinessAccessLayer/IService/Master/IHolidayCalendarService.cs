using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IHolidayCalendarService
    {
        Task<BaseViewModel> SaveHolidayMaster(List<HolyDayViewModel> lstHolyDayViewModel);
        Task<IList<HolyDayViewModel>> GetHolidayListYearWise(HolidayArguments paramsObj);
        Task<BaseViewModel> SaveWeekEnd(WeekEndViewModel objweekend);
        Task<BaseViewModel> DaleteWeekEnd(HolidayArguments objweekend);
        Task<BaseViewModel> DaleteHolidayById(int Id);

        Task<HolyDayViewModel> GetHolidayById(int Id);
        Task<IList<HolyDayViewModel>> GetDistinctWeekendYearWise(int id);
    }
}
