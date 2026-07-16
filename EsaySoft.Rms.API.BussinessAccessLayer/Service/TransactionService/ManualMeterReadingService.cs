using AutoMapper;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class ManualMeterReadingService : IManualMeterReadingService
    {
        private readonly ILogger<ManualMeterReadingService> _logger;
        private readonly IManualMeterReadingRepository _manualmeterreadingrepository;
        private readonly IDataCounterRepository _dataCounterRepository;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly EsaysoftRmsContext _dbContext;
        private readonly EsaysoftRmsContext _dbContext1;
        private readonly ISignedInUserService _signedInUserService;

        public ManualMeterReadingService(EsaysoftRmsContext dbContext, EsaysoftRmsContext dbContext1, ILogger<ManualMeterReadingService> logger, IManualMeterReadingRepository manualmeterreadingrepository,
            IDataCounterRepository dataCounterRepository, IMapper mapper, IStringLocalizer<SharedResource> localizer, ISignedInUserService signedInUserService)
        {
            _logger = logger;
            _dbContext = dbContext;
            _dbContext1 = dbContext1;
            _manualmeterreadingrepository = manualmeterreadingrepository;
            _dataCounterRepository = dataCounterRepository;
            _mapper = mapper;
            _localizer = localizer;
            _signedInUserService = signedInUserService;
        }

        public async Task<BaseViewModel> SaveManualMeterReadingOld(ManualMeterReadingViewModel manualmeterreadingviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            try
            {
                MeterReading manualmeterreading = new();
                //*********************************************************
                // get last saved meterid
                bool isMeterRead = _dbContext.Meterreadings
                            .Count(m => m.Meterid == manualmeterreadingviewmodel.MeterId
                                    && m.Finyearid == manualmeterreadingviewmodel.Finyearid
                                    && m.Finyeardetailid == manualmeterreadingviewmodel.FinyeardetailId) > 0;

                // check meter id exist or not
                if (!isMeterRead)
                {
                    var prvMonthMeterRead = _dbContext.Meterreadings
                           .Where(m => m.Meterid == manualmeterreadingviewmodel.MeterId
                                        && m.Finyearid == manualmeterreadingviewmodel.Finyearid
                                        && m.Finyeardetailid == manualmeterreadingviewmodel.FinyeardetailId - 1);

                    bool isMeterReadPrv = prvMonthMeterRead.Count() > 0;
                    //.Count(m => m.Meterid == manualMeterReadingViewModel.MeterId
                    //            && m.Meterreadingyear == manualMeterReadingViewModel.Finyearid
                    //            && m.Meterreadingmonth == manualMeterReadingViewModel.Finyeardetailid - 1) > 0;
                    Meterreading meterReading = new();
                    // insert meter reading table
                    meterReading.Meterid = manualmeterreadingviewmodel.MeterId;
                    meterReading.Finyearid = manualmeterreadingviewmodel.Finyearid;
                    meterReading.Finyeardetailid = manualmeterreadingviewmodel.FinyeardetailId;
                    if (manualmeterreadingviewmodel.Servicetype != "GAS")
                    {
                        if (manualmeterreadingviewmodel.Status == "HLK")
                        {
                            // Last Recorded Consumption, If LRC is not available, go with LF (Load Factor) based billing
                            if (isMeterReadPrv)
                            {
                                meterReading.Meterpastreading = manualmeterreadingviewmodel.MeterPastReading;
                                meterReading.Metercurrreading = manualmeterreadingviewmodel.MeterPastReading;
                                meterReading.Meterconsumeunits = manualmeterreadingviewmodel.MeterConsumeUnits;
                            }
                            else
                            {   // LF based calculation(Contract Demand in KW X 24 Hours X Billing Days X Load Factor%)
                                var consumerContract = (from con in _dbContext.Consumers
                                                        join cwm in _dbContext.ConsumerWiseMeters on con.Consumerid equals cwm.ConsumerId
                                                        join ctcatst in _dbContext.Consumertariffcategorysupplytypes on con.Consumerid equals ctcatst.Consumerid
                                                        join t in _dbContext.Tariffcategories on ctcatst.Tariffcategoryid equals t.TariffCategoryId
                                                        where con.Meterid == manualmeterreadingviewmodel.MeterId
                                                        select new { ContractDemand = cwm.Sanctionload, LoadFactor = t.LoadFactorPercentage }
                                                      ).FirstOrDefault();

                                var lfConsumption = consumerContract != null ? consumerContract.ContractDemand * 24 * 30 * (consumerContract.LoadFactor / 100) : 0;
                                meterReading.Meterpastreading = manualmeterreadingviewmodel.MeterPastReading;
                                meterReading.Metercurrreading = lfConsumption;
                                meterReading.Meterconsumeunits = lfConsumption;
                                //- manualMeterReadingViewModel.MeterConsumeUnits;
                            }
                        }
                        else if (manualmeterreadingviewmodel.Status == "Defective")
                        {
                            // Consider last three ok bill month's average consumption
                            var prv3MonthsMeterConsumtion = _dbContext.Meterreadings
                               .Where(m => m.Meterid == manualmeterreadingviewmodel.MeterId
                                            && m.Status == "OK").OrderByDescending(m => m.Meterreadingmonth).AsNoTracking()
                                           .Select(s => s.Meterconsumeunits).Take(3).Sum();
                            var prv3MonthsAvgMeterConsumtion = prv3MonthsMeterConsumtion / 3;
                            meterReading.Meterpastreading = prv3MonthsAvgMeterConsumtion;
                            meterReading.Metercurrreading = prv3MonthsAvgMeterConsumtion;
                            meterReading.Meterconsumeunits = prv3MonthsAvgMeterConsumtion;
                        }
                        else
                        {
                            // Ok reading
                            meterReading.Meterpastreading = manualmeterreadingviewmodel.MeterPastReading ?? 0;
                            meterReading.Metercurrreading = manualmeterreadingviewmodel.MeterCurrReading ?? 0;
                            meterReading.Meterconsumeunits = (manualmeterreadingviewmodel.MeterCurrReading ?? 0) - (manualmeterreadingviewmodel.MeterPastReading ?? 0);

                        }
                    }
                    else
                    {
                        // Ok reading
                        meterReading.Meterpastreading = manualmeterreadingviewmodel.MeterPastReading ?? 0;
                        meterReading.Metercurrreading = manualmeterreadingviewmodel.MeterCurrReading ?? 0;
                        meterReading.Meterconsumeunits = (manualmeterreadingviewmodel.MeterCurrReading ?? 0) - (manualmeterreadingviewmodel.MeterPastReading ?? 0);

                    }
                    if (isMeterReadPrv)
                    {
                        var _finyeardetails = _dbContext.FinancialYearDetails.Where(m => m.Id == manualmeterreadingviewmodel.FinyeardetailId).FirstOrDefault();
                        meterReading.Meterpastreadingdate = DateTime.SpecifyKind(new DateTime(_finyeardetails.Startdate.Year, _finyeardetails.Startdate.Month, 18), DateTimeKind.Utc);
                    }

                    else
                        meterReading.Meterpastreadingdate = DateTime.SpecifyKind(manualmeterreadingviewmodel.MeterInitReadingDate ?? DateTime.Now, DateTimeKind.Utc);
                    meterReading.Metercurrentreadingddate = manualmeterreadingviewmodel.MeterCurrentReadingdDate ?? DateTime.UtcNow;
                    meterReading.Meterreadingprocessdate = manualmeterreadingviewmodel.MeterReadingProcessDate ?? DateTime.UtcNow;
                    meterReading.Kwhvalueactualpwr = 0;
                    meterReading.Kvahvalueapparentpwr = 0;
                    meterReading.Powerfactorrefvalue = 0;
                    meterReading.Meterphasetype = manualmeterreadingviewmodel.MeterPhaseType;
                    meterReading.Createdby = _signedInUserService.CurrentUserName();
                    meterReading.IsActive = true;
                    meterReading.IsAccept = false;
                    meterReading.IsModification = false;
                    meterReading.IsAssessment = false;

                    meterReading.Rkvah = manualmeterreadingviewmodel.Rkvah;
                    meterReading.Status = manualmeterreadingviewmodel.Status;
                    meterReading.Mdkva = manualmeterreadingviewmodel.Mdkva;
                    meterReading.Reliabilityindex = manualmeterreadingviewmodel.Reliabilityindex;
                    meterReading.Validationstatus = manualmeterreadingviewmodel.Validationstatus;

                    meterReading.IsAccept = manualmeterreadingviewmodel.IsAccept;
                    meterReading.IsModification = manualmeterreadingviewmodel.IsModification;
                    meterReading.IsAssessment = manualmeterreadingviewmodel.IsAssessment;
                    meterReading.ValidationDate = DateTime.UtcNow;

                    _manualmeterreadingrepository.Add(meterReading);
                    await _manualmeterreadingrepository.Save();

                    #region Consumer Table update


                    var parsrDtls = _dbContext1.Consumers.Where(mdp => mdp.Meterid == manualmeterreadingviewmodel.MeterId).FirstOrDefault();

                    //update ispicked flag, parserstatus;
                    _dbContext1.Entry(parsrDtls).State = EntityState.Modified;
                    _dbContext1.Entry(parsrDtls).Property(x => x.Consumerid).IsModified = false;
                    parsrDtls.Initialmeterunits = manualmeterreadingviewmodel.MeterCurrReading ?? 0;
                    //update consumer table
                    _dbContext1.SaveChanges();
                    #endregion

                    //return Ok(new
                    //{
                    //    Data = "Data Saved Successfully",
                    //    StatusCode = HttpStatusCode.OK,
                    //    StatusMessage = HttpStatusCode.OK.ToString()
                    //});
                }
                else
                {
                    //return Ok(new
                    //{
                    //    Data = "Duplicate Meter Reading data",
                    //    StatusCode = HttpStatusCode.OK,
                    //    StatusMessage = HttpStatusCode.OK.ToString()
                    //});
                }

                //*********************************************************
            }
            catch (Exception ex)
            {
                throw ex;
            }
            //baseViewModel.Data = (int)tariffcomponentviewmodel.Tariffcomponentid;
            baseViewModel.StatusMessage =  _localizer["SaveSuccess"];    // "Save Successfull";
            return baseViewModel;
        }
        public async Task<DataCounterModel?> GetMeterDataCounter(string profile)
        {
            var dataCounter = await _dataCounterRepository.GetDataCounter(profile);
            var dataCounterModel = _mapper.Map<DataCounterModel>(dataCounter);
            return dataCounterModel;
        }
        public async Task<bool> SaveMeterDataCounter(DataCounterModel meterDataCounterModel)
        {
            meterDataCounterModel.Table = "meterreading";
            var model = _mapper.Map<DataCounter>(meterDataCounterModel);
            _dataCounterRepository.Add(model);
            await _dataCounterRepository.Save();
            return true;
        }
    }
}