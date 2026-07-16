using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class HolidayCalendarRepository : Repository<Holidaycalendar>, IHolidayCalendarRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public HolidayCalendarRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        public IList<HolyDayViewModel> GetHolidayListYearWise(HolidayArguments paramsObj)
        {
            List<HolyDayViewModel> holidays = new List<HolyDayViewModel>();

            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            iPageNo = paramsObj.PageNo;
            iPagesize = paramsObj.PageSize;
            //var holidays = "";
            if (paramsObj != null)
            {
                if (paramsObj.Year > 0 && paramsObj.Month > 0)
                {
                    holidays = (from hc in _dbContext.Holidaycalendars
                                join l in _dbContext.Lookups on hc.Holidaycalendartype equals l.Id
                                where hc.Holidaycalendaryear == paramsObj.Year && hc.Holidaycalendarmonth == paramsObj.Month && hc.IsActive == true
                                orderby hc.Holidaycalendarid descending
                                select new HolyDayViewModel()
                                {
                                    Holidaycalendarid = hc.Holidaycalendarid,
                                    Holidaycalendaraltid = hc.Holidaycalendaraltid,
                                    Holidaycalendaryear = hc.Holidaycalendaryear,
                                    Holidaycalendarmonth = hc.Holidaycalendarmonth,
                                    //  Holidaycalendarday = hc.Holidaycalendarday,
                                    Holidaycalendardate = (DateTime)hc.Holidaycalendardate,
                                    Holidaycalendarsyscode = hc.Holidaycalendarsyscode,
                                    Holidaycalendartype = hc.Holidaycalendartype,
                                    Holidaycalendarlongdesc = hc.Holidaycalendarlongdesc,
                                    Holidaycalendarshortdesc = hc.Holidaycalendarshortdesc,
                                    Isactive = hc.IsActive,
                                    Isdelete = hc.IsDeleted,
                                    Updatedby = hc.Updatedby ?? null,
                                    Createdby = hc.Createdby ?? null,
                                    Serviceid = hc.Serviceid ?? 0,
                                    DayOfWeek = hc.Holidaycalendardate.Value.DayOfWeek.ToString(),
                                    LookupName = l.Longdescription ?? ""

                                }).ToList();
                }
                if (paramsObj.Year > 0 && paramsObj.Month == 0)
                {
                    holidays = (from hc in _dbContext.Holidaycalendars
                                join l in _dbContext.Lookups on hc.Holidaycalendartype equals l.Id
                                where hc.Holidaycalendaryear == paramsObj.Year && hc.IsActive == true
                                orderby hc.Holidaycalendarid descending
                                select new HolyDayViewModel()
                                {
                                    Holidaycalendarid = hc.Holidaycalendarid,
                                    Holidaycalendaraltid = hc.Holidaycalendaraltid,
                                    Holidaycalendaryear = hc.Holidaycalendaryear,
                                    Holidaycalendarmonth = hc.Holidaycalendarmonth,
                                    // Holidaycalendarday = hc.Holidaycalendarday,
                                    Holidaycalendardate = (DateTime)hc.Holidaycalendardate,
                                    Holidaycalendarsyscode = hc.Holidaycalendarsyscode,
                                    Holidaycalendartype = hc.Holidaycalendartype,
                                    Holidaycalendarlongdesc = hc.Holidaycalendarlongdesc,
                                    Holidaycalendarshortdesc = hc.Holidaycalendarshortdesc,
                                    Isactive = hc.IsActive,
                                    Isdelete = hc.IsDeleted,
                                    Updatedby = hc.Updatedby ?? null,
                                    Createdby = hc.Createdby ?? null,
                                    Serviceid = hc.Serviceid ?? 0,
                                    DayOfWeek = hc.Holidaycalendardate.Value.DayOfWeek.ToString(),
                                    LookupName = l.Longdescription ?? ""

                                }).ToList();
                }
                if (holidays != null && holidays.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        holidays = _genericUtility.FilterListData(holidays, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    int totPage = holidays.Count();
                    totalnoRowCnt = holidays.Count();
                    holidays = _genericUtility.UsePagingSortingInData(holidays, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);
                    holidays.ForEach(o => { o.TotalRowNo = totPage; });

                }
                return holidays;
            }
            else
            {
                return null;
            }
        }

        public IList<HolyDayViewModel> GetWeekEndByParam(HolidayArguments paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            iPageNo = paramsObj.PageNo;
            iPagesize = paramsObj.PageSize;
            if (paramsObj != null && paramsObj.Year > 0)
            {
                var holidays = (from hc in _dbContext.Holidaycalendars
                                join l in _dbContext.Lookups on hc.Holidaycalendartype equals l.Id
                                where hc.Holidaycalendaryear == paramsObj.Year && hc.IsActive == true && hc.Holidaycalendarshortdesc.ToLower() == paramsObj.DayName.ToLower()
                                select new HolyDayViewModel()
                                {
                                    Holidaycalendarid = hc.Holidaycalendarid,
                                    Holidaycalendaraltid = hc.Holidaycalendaraltid,
                                    Holidaycalendaryear = hc.Holidaycalendaryear,
                                    Holidaycalendarmonth = hc.Holidaycalendarmonth,
                                    //  Holidaycalendarday = hc.Holidaycalendarday,
                                    Holidaycalendardate = (DateTime)hc.Holidaycalendardate,
                                    Holidaycalendarsyscode = hc.Holidaycalendarsyscode,
                                    Holidaycalendartype = hc.Holidaycalendartype,
                                    Holidaycalendarlongdesc = hc.Holidaycalendarlongdesc,
                                    Holidaycalendarshortdesc = hc.Holidaycalendarshortdesc,
                                    Isactive = hc.IsActive,
                                    Isdelete = hc.IsDeleted,
                                    Updateddate = hc.UpdatedOn,
                                    Updatedby = hc.Updatedby ?? null,
                                    Createdby = hc.Createdby ?? null,
                                    Createddate = hc.CreatedOn,
                                    Serviceid = hc.Serviceid ?? 0,
                                    DayOfWeek = hc.Holidaycalendardate.Value.DayOfWeek.ToString(),
                                    LookupName = l.Longdescription ?? ""

                                }).ToList();


                return holidays;
            }
            else
                return null;
        }

        public HolyDayViewModel GetHolidayById(int Id)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;

            if (Id > 0)
            {
                var holidays = (from hc in _dbContext.Holidaycalendars
                                where hc.Holidaycalendarid == Id
                                select new HolyDayViewModel()
                                {
                                    Holidaycalendarid = hc.Holidaycalendarid,
                                    Holidaycalendaraltid = hc.Holidaycalendaraltid,
                                    Holidaycalendaryear = hc.Holidaycalendaryear,
                                    Holidaycalendarmonth = hc.Holidaycalendarmonth,
                                    Holidaycalendardate = (DateTime)hc.Holidaycalendardate,
                                    Holidaycalendarsyscode = hc.Holidaycalendarsyscode,
                                    Holidaycalendartype = hc.Holidaycalendartype,
                                    Holidaycalendarlongdesc = hc.Holidaycalendarlongdesc,
                                    Holidaycalendarshortdesc = hc.Holidaycalendarshortdesc,
                                    Isactive = hc.IsActive,
                                    Isdelete = hc.IsDeleted,
                                    Updateddate = hc.UpdatedOn,
                                    Updatedby = hc.Updatedby ?? null,
                                    Createdby = hc.Createdby ?? null,
                                    Createddate = hc.CreatedOn,
                                    Serviceid = hc.Serviceid ?? 0,
                                    DayOfWeek = hc.Holidaycalendardate.Value.DayOfWeek.ToString(),


                                }).FirstOrDefault();


                return holidays;
            }

            else
                return null;
        }

        public IList<HolyDayViewModel> GetDistinctWeekendYearWise(int YearId)
        {
            List<HolyDayViewModel> objDistinctHolydayVM = new List<HolyDayViewModel>();

            DateTime? chkStartDate = null;
            DateTime? chkEndDate = null;

            var finalyearVM = (from dt in _dbContext.FinancialYears
                               where dt.IsActive == true && dt.IsDeleted == false
                               && dt.Id == YearId
                               select new
                               {
                                   startDate = dt.Startdate,
                                   endDate = dt.Enddate
                               }).FirstOrDefault();
            if (finalyearVM != null)
            {
                chkStartDate = finalyearVM.startDate;
                chkEndDate = finalyearVM.endDate;
            }

            objDistinctHolydayVM = (from hd in _dbContext.Holidaycalendars
                                    join lk in _dbContext.Lookups on hd.Holidaycalendartype equals lk.Id
                                    where lk.IsActive == true && lk.IsDeleted == false && lk.Id == 425
                                    && hd.IsActive == true && hd.IsDeleted == false
                                    && hd.Holidaycalendardate >= chkStartDate && hd.Holidaycalendardate <= chkEndDate
                                    select new HolyDayViewModel()
                                    {
                                        Holidaycalendarid = hd.Holidaycalendarid,
                                        Holidaycalendaraltid = hd.Holidaycalendaraltid,
                                        Holidaycalendaryear = hd.Holidaycalendaryear,
                                        Holidaycalendarmonth = hd.Holidaycalendarmonth,
                                        //  Holidaycalendarday = hc.Holidaycalendarday,
                                        Holidaycalendardate = (DateTime)hd.Holidaycalendardate,
                                        Holidaycalendarsyscode = hd.Holidaycalendarsyscode,
                                        Holidaycalendartype = hd.Holidaycalendartype,
                                        Holidaycalendarlongdesc = hd.Holidaycalendarlongdesc,
                                        Holidaycalendarshortdesc = hd.Holidaycalendarshortdesc,
                                        Isactive = hd.IsActive,
                                        Isdelete = hd.IsDeleted,
                                        Updatedby = hd.Updatedby ?? null,
                                        Createdby = hd.Createdby ?? null,
                                        Serviceid = hd.Serviceid ?? 0,
                                        DayOfWeek = hd.Holidaycalendardate.Value.DayOfWeek.ToString()
                                    }).ToList();

            objDistinctHolydayVM = objDistinctHolydayVM.DistinctBy(h => new { h.Holidaycalendarsyscode }).ToList();

            return objDistinctHolydayVM;
        }

        public IList<int> GetHolidaycalendarIdByDate(DateTime date)
        {
            return _dbContext.Holidaycalendars.Where(h => h.Holidaycalendardate == date && h.IsActive == true && h.IsDeleted == false).Select(h => h.Holidaycalendarid).ToList();
        }
    }
}
