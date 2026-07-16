using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HolydayCalenderController : BaseApiController
    {
        private readonly IHolidayCalendarService _holidayCalendarService;
        public HolydayCalenderController(IHolidayCalendarService holidayCalendarService, ILogger<HolydayCalenderController> logger, IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions) : base(httpContextAccessor, tokenOptions)
        {
            _holidayCalendarService = holidayCalendarService;
        }

        /// <summary>
        /// Get Weekend Dates
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="dayOfWeek"></param>
        /// <returns></returns>
        static public List<HolidayList> GetWeekendDates(DateTime startDate, DateTime endDate, string dayOfWeek)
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
        /// Get Weekend Dates List
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="dayOfWeek"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetWeekendDatesList")]
        public async Task<IActionResult> GetWeekendDatesList(DateTime startDate, DateTime endDate, string dayOfWeek)
        {
            return Ok(GetWeekendDates(startDate, endDate, dayOfWeek));
        }

        /// <summary>
        /// Get Holiday List Year Wise
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetHolidayListYearWise")]
        public async Task<IActionResult> GetHolidayListYearWise(HolidayArguments paramsObj)
        {
            return Ok(await _holidayCalendarService.GetHolidayListYearWise(paramsObj));
        }

        [HttpPost]
        [Route("SaveHolidayMaster")]
        public async Task<IActionResult> SaveHolidayMaster(List<HolyDayViewModel> lstHolyDayViewModel)
        {
            return Ok(await _holidayCalendarService.SaveHolidayMaster(lstHolyDayViewModel));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objweekend"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveWeekEnd")]
        public async Task<IActionResult> SaveWeekEnd(WeekEndViewModel objweekend)
        {
            return Ok(await _holidayCalendarService.SaveWeekEnd(objweekend));
        }

        [HttpPost]
        [Route("DaleteWeekEnd")]
        public async Task<IActionResult> DaleteWeekEnd(HolidayArguments paramsObj)
        {
            return Ok(await _holidayCalendarService.DaleteWeekEnd(paramsObj));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DaleteHolidayById")]
        public async Task<IActionResult> DaleteHolidayById(int Id)
        {
            return Ok(await _holidayCalendarService.DaleteHolidayById(Id));
        }

        /// <summary>
        /// Get Holiday By Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetHolidayById")]
        public async Task<IActionResult> GetHolidayById(int Id)
        {
            return Ok(await _holidayCalendarService.GetHolidayById(Id));
        }

        /// <summary>
        /// Get Distinct Weekend List
        /// </summary>
        /// <param name="YearId"></param>        
        /// <returns></returns>
        [HttpGet]
        [Route("GetDistinctWeekendYearWise")]
        public async Task<IActionResult> GetDistinctWeekendYearWise(int YearId)
        {
            return Ok(await _holidayCalendarService.GetDistinctWeekendYearWise(YearId));
        }
    }
}
