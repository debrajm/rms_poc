using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class FinancialYearService : IFinancialYearService
    {
        private readonly ILogger<FinancialYearService> _logger;
        private readonly IFinancialYearRepository _financialyearrepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IMemoryCache _cache;
        private readonly IBillingHeaderRepository _billingHeaderRepository;
        private readonly ILocationWiseProcessSummaryService _locationWiseProcessSummaryService;

        public FinancialYearService(IFinancialYearRepository financialyearRepository, ISignedInUserService signedInUserService, ILogger<FinancialYearService> logger,
            IStringLocalizer<SharedResource> localizer, IMemoryCache cache, IBillingHeaderRepository billingHeaderRepository, ILocationWiseProcessSummaryService locationWiseProcessSummaryService)
        {
            _financialyearrepository = financialyearRepository;
            _logger = logger;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
            _cache = cache;
            _billingHeaderRepository = billingHeaderRepository;
            _locationWiseProcessSummaryService = locationWiseProcessSummaryService;
        }

        public async Task<BaseViewModel> SaveFinancialYear(FinancialYearViewModel financialYearviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            FinancialYear financialYear = new FinancialYear();
            List<FinancialYearDetail> financialYearDetails = new List<FinancialYearDetail>();
            int fyId = financialYearviewmodel.Id;
            int mon = 0, yr = 0, noofdays = 0;
            DateTime start_date, end_date;

            if (fyId > 0)
            {
                //financialYearviewmodel = _financialyearrepository.GetFinancialYearById(fyId);

                // update record in header
                financialYear.Id = fyId;
                financialYear.Companyid = financialYearviewmodel.Companyid;
                financialYear.Serviceid = financialYearviewmodel.Serviceid;
                financialYear.Finyearcode = financialYearviewmodel.Finyearcode;
                financialYear.Finyearname = financialYearviewmodel.Finyearname;
                financialYear.Startdate = financialYearviewmodel.Startdate;
                financialYear.Enddate = financialYearviewmodel.Enddate;
                financialYear.Createdby = financialYear.Createdby != null ? financialYear.Createdby : _signedInUserService.CurrentUserName();
                financialYear.IsActive = true;
                financialYear.IsDeleted = false;
                financialYear.CreatedOn = DateTime.SpecifyKind((DateTime)financialYearviewmodel.Createddate, DateTimeKind.Utc);

                financialYearviewmodel = _financialyearrepository.GetFinancialYearById(fyId);
                //update records in detail
                for (int i = 0; i < 12; i++)
                {
                    FinancialYearDetail financialyeardtl = new FinancialYearDetail();
                    start_date = financialYearviewmodel.Startdate.AddMonths(i);
                    mon = start_date.Month;
                    yr = start_date.Year;
                    noofdays = DateTime.DaysInMonth(yr, mon);
                    end_date = DateTime.SpecifyKind(new DateTime(yr, mon, noofdays), DateTimeKind.Utc);

                    financialyeardtl.Id = financialYearviewmodel.financialYearDetailVM[i].Id;
                    financialyeardtl.Finyearid = fyId;
                    financialyeardtl.Monthcode = start_date.ToString("MMM");
                    financialyeardtl.Monthname = start_date.ToString("MMMM", CultureInfo.InvariantCulture);
                    financialyeardtl.Startdate = start_date;
                    financialyeardtl.Enddate = end_date;
                    financialyeardtl.Monthno = mon;
                    financialyeardtl.Createdby = _signedInUserService.CurrentUserName();
                    financialyeardtl.Updatedby = _signedInUserService.CurrentUserName();
                    financialyeardtl.CreatedOn = DateTime.SpecifyKind((DateTime)financialYearviewmodel.Createddate, DateTimeKind.Utc);
                    financialyeardtl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    financialyeardtl.IsActive = true;
                    financialyeardtl.IsDeleted = false;

                    financialYearDetails.Add(financialyeardtl);
                }
                financialYear.Financialyeardetails = financialYearDetails;

                _financialyearrepository.Update(financialYear);
            }
            else
            {
                // insert record in header
                financialYear.Companyid = financialYearviewmodel.Companyid;
                financialYear.Serviceid = financialYearviewmodel.Serviceid;
                financialYear.Finyearcode = financialYearviewmodel.Finyearcode;
                financialYear.Finyearname = financialYearviewmodel.Finyearname;
                financialYear.Startdate = financialYearviewmodel.Startdate;
                financialYear.Enddate = financialYearviewmodel.Enddate;
                financialYear.Createdby = _signedInUserService.CurrentUserName();
                financialYear.IsActive = true;
                financialYear.IsDeleted = false;

                //insert records in detail
                for (int i = 0; i < 12; i++)
                {
                    FinancialYearDetail financialyeardtl = new FinancialYearDetail();
                    start_date = financialYearviewmodel.Startdate.AddMonths(i);
                    mon = start_date.Month;
                    yr = start_date.Year;
                    noofdays = DateTime.DaysInMonth(yr, mon);
                    end_date = DateTime.SpecifyKind(new DateTime(yr, mon, noofdays), DateTimeKind.Utc);

                    financialyeardtl.Finyearid = financialYear.Id;
                    financialyeardtl.Monthcode = start_date.ToString("MMM");
                    financialyeardtl.Monthname = start_date.ToString("MMMM", CultureInfo.InvariantCulture);
                    financialyeardtl.Startdate = start_date;
                    financialyeardtl.Enddate = end_date;
                    financialyeardtl.Monthno = mon;
                    financialyeardtl.Createdby = _signedInUserService.CurrentUserName();
                    financialyeardtl.IsActive = true;
                    financialyeardtl.IsDeleted = false;

                    financialYearDetails.Add(financialyeardtl);
                }
                financialYear.Financialyeardetails = financialYearDetails;

                _financialyearrepository.Add(financialYear);
            }
            await _financialyearrepository.Save();

            baseViewModel.Data = (int)financialYearviewmodel.Id;
            baseViewModel.StatusMessage = _localizer["SaveSuccess"];    // "Save Successfull";
            return baseViewModel;
        }

        public async Task<FinancialYearViewModel> GetFinancialYearById(int financialYearid)
        {
            return _financialyearrepository.GetFinancialYearById(financialYearid);
        }

        public async Task<IList<FinancialYearViewModel>> GetAllFinancialYear(BaseSearchShortParams paramsObj)
        {
            return _financialyearrepository.GetAllFinancialYear(paramsObj);
        }

        public async Task<BaseViewModel> DeleteFinancialYear(int finyearId, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            var finyear = await _financialyearrepository.GetById(finyearId);
            finyear.IsActive = false;
            finyear.IsDeleted = true;
            finyear.Updatedby = _signedInUserService.CurrentUserName();

            _financialyearrepository.Update(finyear);
            await _financialyearrepository.Save();

            baseViewModel.Data = finyearId;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<IList<FinancialYearViewModel>> GetAllFinancialYearByBillingGroup(long billinggroupid)
        {
            return _financialyearrepository.GetAllFinancialYearByBillingGroup(billinggroupid);
        }

        public async Task<FinancialYearDetailViewModel?> GetFinancialYearDetailById(int financialYearDetailId)
        {
            return await _financialyearrepository.GetFinancialYearDetailById(financialYearDetailId);
        }

        /// <summary>
        /// Method to get pending financial year months by consumer number
        /// </summary>
        /// <param name="yearId"></param>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<List<FinancialYearDetailViewModel>> GetPendngFinyearMonthsByConsumerNo(int yearId, string consumerNo)
        {
            return await _billingHeaderRepository.GetPendngFinyearMonthsByConsumerNo(yearId, consumerNo);
        }

        /// <summary>
        /// Method to get pending financial year months by meter number
        /// </summary>
        /// <param name="yearId"></param>
        /// <param name="meterNo"></param>
        /// <returns></returns>
        public async Task<List<FinancialYearDetailViewModel>> GetPendngFinyearMonthsByMeterNo(int yearId, string meterNo)
        {
            return await _billingHeaderRepository.GetPendngFinyearMonthsByMeterNo(yearId, meterNo);
        }

        /// <summary>
        /// Method to get current financial year info
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<FinancialYear> GetFinyearInfoByDate(DateTime date)
        {
            return await _financialyearrepository.GetFinyearInfoByDate(date);
        }

        /// <summary>
        /// Methods to update financial year month status
        /// </summary>
        /// <param name="isProcessed"></param>
        /// <param name="finyearMonthIds"></param>
        /// <param name="processDate"></param>
        /// <returns></returns>
        public async Task<bool> UpdateFinyearMonthStatus(bool isProcessed, List<int>? finyearMonthIds, DateTime? processDate)
        {
            if (processDate.HasValue && processDate != null)
                await _financialyearrepository.UpdateFinyearStatus((DateTime)processDate, isProcessed);
            else
                await _financialyearrepository.UpdateFinyearMonthStatus(finyearMonthIds, isProcessed);
            await _locationWiseProcessSummaryService.ExecuteCounterUpdateSummary();
            return true;
        }
    }
}
