using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Localization;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class HolidayCalendarService : IHolidayCalendarService
    {
        private IHolidayCalendarRepository _holidayCalendarRepository;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public HolidayCalendarService(IHolidayCalendarRepository holidayCalendarRepository, IStringLocalizer<SharedResource> localizer)
        {
            _holidayCalendarRepository = holidayCalendarRepository;
            _localizer = localizer;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lstHolyDayViewModel"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveHolidayMaster(List<HolyDayViewModel> lstHolyDayViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            int id = 0;

            if (lstHolyDayViewModel != null && lstHolyDayViewModel.Count > 0)
            {
                foreach (var holyDayViewModel in lstHolyDayViewModel)
                {
                    IList<int> exists = _holidayCalendarRepository.GetHolidaycalendarIdByDate(DateTime.SpecifyKind(holyDayViewModel.Holidaycalendardate, DateTimeKind.Utc));

                    if (exists.Any() == true && ((holyDayViewModel.Holidaycalendarid > default(int) && !exists.Contains(holyDayViewModel.Holidaycalendarid)) || holyDayViewModel.Holidaycalendarid == default(int)))
                    {
                        return new BaseViewModel
                        {
                            Data = 0,
                            StatusCode = ((int)HttpStatusCode.BadRequest).ToString(),
                            StatusMessage = "Holiday already exists for this date"
                        };
                    }

                    id = holyDayViewModel.Holidaycalendarid;
                    Holidaycalendar holidaycalendar = new();
                    holidaycalendar.Holidaycalendaraltid = Guid.NewGuid();
                    holidaycalendar.Holidaycalendarsyscode = holyDayViewModel.Holidaycalendarsyscode;
                    holidaycalendar.Holidaycalendarshortdesc = holyDayViewModel.Holidaycalendarshortdesc;
                    holidaycalendar.Holidaycalendarlongdesc = holyDayViewModel.Holidaycalendarlongdesc;
                    holidaycalendar.Holidaycalendartype = holyDayViewModel.Holidaycalendartype;
                    holidaycalendar.Holidaycalendaryear = holyDayViewModel.Holidaycalendaryear;
                    holidaycalendar.Holidaycalendarmonth = holyDayViewModel.Holidaycalendarmonth;
                    // holidaycalendar.Holidaycalendarday = holyDayViewModel.Holidaycalendarday;
                    holidaycalendar.Holidaycalendardate = DateTime.SpecifyKind(holyDayViewModel.Holidaycalendardate, DateTimeKind.Utc);
                    holidaycalendar.Serviceid = holyDayViewModel.Serviceid == 0 ? 1 : holyDayViewModel.Serviceid;

                    holidaycalendar.IsActive = holyDayViewModel.Isactive;
                    holidaycalendar.IsDeleted = holyDayViewModel.Isdelete;

                    if (id > 0)
                    {
                        holidaycalendar.Holidaycalendarid = id;
                        _holidayCalendarRepository.Update(holidaycalendar);
                    }
                    else
                    {
                        _holidayCalendarRepository.Add(holidaycalendar);
                    }

                }
                await _holidayCalendarRepository.Save();
            }

            baseViewModel.Data = id;
            baseViewModel.StatusMessage =  _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<HolyDayViewModel>> GetHolidayListYearWise(HolidayArguments paramsObj)
        {
            return _holidayCalendarRepository.GetHolidayListYearWise(paramsObj);
        }

        /// <summary>
        /// Get Weekend Dates
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="dayOfWeek"></param>
        /// <returns></returns>
        private List<HolidayList> GetWeekendDates(DateTime startDate, DateTime endDate, string dayOfWeek)
        {
            List<HolidayList> weekendList = new List<HolidayList>();
            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (date.DayOfWeek.ToString().ToLower() == dayOfWeek.ToLower())
                    weekendList.Add(new HolidayList { WeekenDate = date, HolidayType = 425, HolidayName = date.DayOfWeek.ToString().ToLower() });
            }

            return weekendList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objweekend"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveWeekEnd(WeekEndViewModel objweekend)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            int id = 0;

            List<HolidayList> weekendList = new List<HolidayList>();
            weekendList = GetWeekendDates(objweekend.StartDate, objweekend.EndDate, objweekend.dayOfWeek);
            foreach (var item in weekendList)
            {
                Holidaycalendar holidaycalendar = new();
                holidaycalendar.Holidaycalendaraltid = Guid.NewGuid();
                holidaycalendar.Holidaycalendarsyscode = item.HolidayName;
                holidaycalendar.Holidaycalendarshortdesc = item.HolidayName;
                holidaycalendar.Holidaycalendarlongdesc = item.HolidayName;
                holidaycalendar.Holidaycalendartype = item.HolidayType;
                holidaycalendar.Holidaycalendaryear = item.WeekenDate.Year;
                holidaycalendar.Holidaycalendarmonth = item.WeekenDate.Month;
                holidaycalendar.Holidaycalendardate = DateTime.SpecifyKind(item.WeekenDate, DateTimeKind.Utc);
                holidaycalendar.Serviceid = objweekend.Serviceid == 0 ? 1 : objweekend.Serviceid;

                _holidayCalendarRepository.Add(holidaycalendar);
            }
            await _holidayCalendarRepository.Save();
            //}

            baseViewModel.Data = id;
            baseViewModel.StatusMessage =  _localizer["SaveSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objweekend"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> DaleteWeekEnd(HolidayArguments paramsObj)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            int id = 0;

            IList<HolyDayViewModel> weekendList = new List<HolyDayViewModel>();
            weekendList = _holidayCalendarRepository.GetWeekEndByParam(paramsObj);
            foreach (var item in weekendList)
            {
                Holidaycalendar holidaycalendar = new();
                holidaycalendar.Holidaycalendarid = item.Holidaycalendarid;
                holidaycalendar.Holidaycalendaraltid = item.Holidaycalendaraltid;
                holidaycalendar.Holidaycalendarsyscode = item.Holidaycalendarsyscode;
                holidaycalendar.Holidaycalendarshortdesc = item.Holidaycalendarshortdesc;
                holidaycalendar.Holidaycalendarlongdesc = item.Holidaycalendarlongdesc;
                holidaycalendar.Holidaycalendartype = item.Holidaycalendartype;
                holidaycalendar.Holidaycalendaryear = item.Holidaycalendaryear;
                holidaycalendar.Holidaycalendarmonth = item.Holidaycalendarmonth;
                holidaycalendar.Holidaycalendardate = DateTime.SpecifyKind(item.Holidaycalendardate, DateTimeKind.Utc);
                holidaycalendar.Serviceid = item.Serviceid == 0 ? 1 : item.Serviceid;
                holidaycalendar.IsActive = false;
                holidaycalendar.IsDeleted = true;
                holidaycalendar.Createdby = item.Createdby;
                holidaycalendar.CreatedOn = DateTime.SpecifyKind((DateTime)item.Createddate, DateTimeKind.Utc);

                _holidayCalendarRepository.Update(holidaycalendar);
            }
            await _holidayCalendarRepository.Save();

            baseViewModel.Data = id;
            baseViewModel.StatusMessage =  _localizer["DeleteSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<BaseViewModel> DaleteHolidayById(int Id)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            int id = 0;

            HolyDayViewModel holiday = new HolyDayViewModel();
            holiday = _holidayCalendarRepository.GetHolidayById(Id);
            if (holiday != null)
            {

                Holidaycalendar holidaycalendar = new();
                holidaycalendar.Holidaycalendarid = holiday.Holidaycalendarid;
                holidaycalendar.Holidaycalendaraltid = holiday.Holidaycalendaraltid;
                holidaycalendar.Holidaycalendarsyscode = holiday.Holidaycalendarsyscode;
                holidaycalendar.Holidaycalendarshortdesc = holiday.Holidaycalendarshortdesc;
                holidaycalendar.Holidaycalendarlongdesc = holiday.Holidaycalendarlongdesc;
                holidaycalendar.Holidaycalendartype = holiday.Holidaycalendartype;
                holidaycalendar.Holidaycalendaryear = holiday.Holidaycalendaryear;
                holidaycalendar.Holidaycalendarmonth = holiday.Holidaycalendarmonth;
                holidaycalendar.Holidaycalendardate = DateTime.SpecifyKind(holiday.Holidaycalendardate, DateTimeKind.Utc);
                holidaycalendar.Serviceid = holiday.Serviceid == 0 ? 1 : holiday.Serviceid;
                holidaycalendar.IsActive = false;
                holidaycalendar.IsDeleted = true;
                holidaycalendar.Createdby = holiday.Createdby;
                holidaycalendar.CreatedOn = DateTime.SpecifyKind((DateTime)holiday.Createddate, DateTimeKind.Utc);

                _holidayCalendarRepository.Update(holidaycalendar);

                _holidayCalendarRepository.Save();
            }

            baseViewModel.Data = id;
            baseViewModel.StatusMessage =  _localizer["DeleteSuccess"];    // "Save Successfull";
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<HolyDayViewModel> GetHolidayById(int Id)
        {
            return _holidayCalendarRepository.GetHolidayById(Id);
        }

        public async Task<IList<HolyDayViewModel>> GetDistinctWeekendYearWise(int YearId)
        {
            return _holidayCalendarRepository.GetDistinctWeekendYearWise(YearId);
        }
    }
}
