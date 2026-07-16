using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using System.Net;
using Meter = EsaySoft.Rms.API.DataAccessLayer.Models.Master.Meter;

namespace EsaySoft.Rms.API.Controllers.Transaction
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MeterReadingController : BaseApiController
    {
        private readonly EsaysoftRmsContext _context;
        private readonly EsaysoftRmsContext _context1;
        private readonly ILogger<MeterReadingController> _logger;
        private readonly IMeterReadingService _meterReadingService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ISignedInUserService _signedInUserService;
        public MeterReadingController(EsaysoftRmsContext context, ILogger<MeterReadingController> logger,
                                      IMeterReadingService meterReadingService, IStringLocalizer<SharedResource> localizer,
                                      IHttpContextAccessor httpContextAccessor, TokenOptions tokenOptions, ISignedInUserService signedInUserService) : base(httpContextAccessor, tokenOptions)
        {
            _context = context;
            _context1 = context;
            _logger = logger;
            _meterReadingService = meterReadingService;
            _localizer = localizer;
            _signedInUserService = signedInUserService;

        }

        /// <summary>
        /// Save Single Phase Meter Reading record
        /// </summary>
        /// <param name="sfMeterreadingViewModels"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("PostSinglePhaseMeterReading")]
        public async Task<IActionResult> PostSinglePhaseMeterReading(SPMeterReading spMeterreadings)
        {
            try
            {
                var jsonString = JsonConvert.SerializeObject(spMeterreadings);
                var mtrPhase = 1;
                Meterdataparser meterdataparser = new Meterdataparser();
                meterdataparser.Jsondatastring = jsonString;
                meterdataparser.Meterphasetype = mtrPhase;
                meterdataparser.Parsestatus = "Inserted";

                _context.Meterdataparsers.Add(meterdataparser);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Data = "Data Saved Successfully",
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PostSPMeterReading");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<SinglePhaseMeterReadingViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }


        /// <summary>
        /// Save Three Phase Meter Reading record
        /// </summary>
        /// <param name="tfMeterreadingViewModels"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("PostThreePhaseMeterReading")]
        public async Task<IActionResult> PostThreePhaseMeterReading(TPMeterReading tpMeterreadings)
        {
            try
            {
                var jsonString = JsonConvert.SerializeObject(tpMeterreadings);
                var mtrPhase = 3;
                Meterdataparser meterdataparser = new Meterdataparser();
                meterdataparser.Jsondatastring = jsonString;
                meterdataparser.Meterphasetype = mtrPhase;
                meterdataparser.Parsestatus = "Inserted";

                _context.Meterdataparsers.Add(meterdataparser);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Data = "Data Saved Successfully",
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PostTPMeterReading");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<ThreePhaseMeterReadingViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        ///// <summary>
        ///// Save Meter Reading record
        ///// </summary>
        ///// <param name="meterreadingViewModels"></param>
        ///// <returns></returns>
        [HttpPost]
        [Route("SaveMeterReading")]
        public async Task<IActionResult> SaveMeterReading(MeterReading meterreadingViewModels)
        {
            try
            {
                string meterId;
                foreach (var mtr in meterreadingViewModels.MeterReadingViewModels)
                {
                    // get last saved meterid
                    meterId = _context.Meters.Where(m => m.Meterserialno == mtr.mtrslno).Select(x => x.Meterid).FirstOrDefault();

                    // check meter id exist or not
                    if (meterId != null && meterId.Length > 0)
                    {
                        Meterreading meterReading = new();
                        // insert meter reading table
                        meterReading.Meterid = meterId;
                        meterReading.Finyeardetailid = mtr.Finyeardetailid;
                        meterReading.Finyearid = mtr.Finyearid;
                        meterReading.Meterpastreading = mtr.pastmtrunit;
                        meterReading.Metercurrreading = mtr.curmtrunit;
                        meterReading.Meterconsumeunits = mtr.diffmtrunit;
                        meterReading.Meterpastreadingdate = mtr.pastmtrdt;
                        meterReading.Metercurrentreadingddate = mtr.curmtrdt;
                        meterReading.Kwhvalueactualpwr = mtr.kwhval;
                        meterReading.Kvahvalueapparentpwr = mtr.kvahval;
                        meterReading.Powerfactorrefvalue = mtr.pf;
                        meterReading.IsActive = true;

                        _context.Meterreadings.Add(meterReading);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        // insert meter table
                        Meter meter = new();
                        meter.Meteraltid = Guid.NewGuid();
                        meter.Meterid = meterId;
                        meter.Meterserialno = mtr.mtrslno;
                        meter.Metertype = mtr.mtrtype;
                        meter.Createdby = _signedInUserService.CurrentUserName(); //meterreadingViewModels.createdby;
                        meter.IsActive = true;
                        _context.Meters.Add(meter);

                        var meterReading = new Meterreading
                        {
                            // insert meter reading table
                            Meterid = meter.Meterid,
                            Finyeardetailid = mtr.Finyeardetailid,
                            Finyearid = mtr.Finyearid,
                            Meterpastreading = mtr.pastmtrunit,
                            Metercurrreading = mtr.curmtrunit,
                            Meterconsumeunits = mtr.diffmtrunit,
                            Meterpastreadingdate = mtr.pastmtrdt,
                            Metercurrentreadingddate = mtr.curmtrdt,
                            Kwhvalueactualpwr = mtr.kwhval,
                            Kvahvalueapparentpwr = mtr.kvahval,
                            Powerfactorrefvalue = mtr.pf,
                            Createdby = _signedInUserService.CurrentUserName(), // meterreadingViewModels.createdby;
                            IsActive = true
                        };
                        _context.Meterreadings.Add(meterReading);
                        await _context.SaveChangesAsync();
                    }
                }

                return Ok(new
                {
                    Data = "Data Saved Successfully",
                    StatusCode = HttpStatusCode.OK,
                    StatusMessage = HttpStatusCode.OK.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveMeterReading");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<MeterReadingViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }

        }

        /// <summary>
        /// Save Meter Reading record for energy
        /// </summary>
        /// <param name="manualMeterReadingViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveManualMeterReadingOld")]
        public async Task<IActionResult> SaveManualMeterReadingOld(ManualMeterReadingViewModel manualMeterReadingViewModel)
        {
            try
            {
                // get last saved meterid
                bool isMeterRead = _context.Meterreadings
                            .Count(m => m.Meterid == manualMeterReadingViewModel.MeterId && m.Finyearid == manualMeterReadingViewModel.Finyearid && m.Finyeardetailid == manualMeterReadingViewModel.FinyeardetailId) > 0;

                // check meter id exist or not
                if (!isMeterRead)
                {
                    var prvMonthMeterRead = _context.Meterreadings
                           .Where(m => m.Meterid == manualMeterReadingViewModel.MeterId && m.Finyearid == manualMeterReadingViewModel.Finyearid && m.Finyeardetailid == manualMeterReadingViewModel.FinyeardetailId - 1);

                    bool isMeterReadPrv = prvMonthMeterRead.Count() > 0;
                    //.Count(m => m.Meterid == manualMeterReadingViewModel.MeterId
                    //            && m.Meterreadingyear == manualMeterReadingViewModel.MeterReadingYear
                    //            && m.Meterreadingmonth == manualMeterReadingViewModel.MeterReadingMonth - 1) > 0;
                    Meterreading meterReading = new();
                    // insert meter reading table
                    meterReading.Meterid = manualMeterReadingViewModel.MeterId;
                    meterReading.Finyeardetailid = manualMeterReadingViewModel.FinyeardetailId;
                    meterReading.Finyearid = manualMeterReadingViewModel.Finyearid;

                    if (manualMeterReadingViewModel.Status == "HLK")
                    {
                        // Last Recorded Consumption, If LRC is not available, go with LF (Load Factor) based billing
                        if (isMeterReadPrv)
                        {
                            meterReading.Meterpastreading = manualMeterReadingViewModel.MeterPastReading ?? 0;
                            meterReading.Metercurrreading = manualMeterReadingViewModel.MeterPastReading ?? 0;
                            meterReading.Meterconsumeunits = manualMeterReadingViewModel.MeterConsumeUnits ?? 0;
                            meterReading.Prvkvahimp = manualMeterReadingViewModel.Kvahimp ?? 0;
                        }
                        else
                        {   // LF based calculation(Contract Demand in KW X 24 Hours X Billing Days X Load Factor%)
                            var consumerContract = await (from con in _context.Consumers
                                                          join cwm in _context.ConsumerWiseMeters on con.Consumerid equals cwm.ConsumerId
                                                          join ctcompst in _context.Consumertariffcategorysupplytypes on con.Consumerid equals ctcompst.Consumerid
                                                          join t in _context.Tariffcategories on ctcompst.Tariffcategoryid equals t.TariffCategoryId
                                                          where con.Meterid == manualMeterReadingViewModel.MeterId
                                                          select new { ContractDemand = cwm.Sanctionload, LoadFactor = t.LoadFactorPercentage }
                                                  ).FirstOrDefaultAsync();

                            var lfConsumption = consumerContract.ContractDemand * 24 * 30 * (consumerContract.LoadFactor / 100);
                            meterReading.Meterpastreading = manualMeterReadingViewModel.MeterPastReading ?? 0;
                            meterReading.Metercurrreading = lfConsumption ?? 0;
                            meterReading.Meterconsumeunits = lfConsumption ?? 0;
                            //- manualMeterReadingViewModel.MeterConsumeUnits;
                        }
                    }
                    else if (manualMeterReadingViewModel.Status == "Defective")
                    {
                        // Consider last three ok bill month's average consumption
                        var prv3MonthsMeterConsumtion = _context.Meterreadings
                           .Where(m => m.Meterid == manualMeterReadingViewModel.MeterId && m.Status == "OK").OrderByDescending(m => m.Meterreadingmonth).AsNoTracking()
                                       .Select(s => s.Meterconsumeunits).Take(3).Sum();
                        var prv3MonthsAvgMeterConsumtion = prv3MonthsMeterConsumtion / 3;
                        meterReading.Meterpastreading = prv3MonthsAvgMeterConsumtion ?? 0;
                        meterReading.Metercurrreading = prv3MonthsAvgMeterConsumtion ?? 0;
                        meterReading.Meterconsumeunits = prv3MonthsAvgMeterConsumtion ?? 0;
                        meterReading.Prvkvahimp = manualMeterReadingViewModel.Kvahimp ?? 0;
                    }
                    else
                    {
                        // Ok reading
                        meterReading.Meterpastreading = manualMeterReadingViewModel.MeterPastReading ?? 0;
                        meterReading.Metercurrreading = manualMeterReadingViewModel.MeterCurrReading ?? 0;
                        meterReading.Meterconsumeunits = (manualMeterReadingViewModel.MeterCurrReading ?? 0) - (manualMeterReadingViewModel.MeterPastReading ?? 0);
                        meterReading.Prvkvahimp = manualMeterReadingViewModel.Kvahimp ?? 0;

                    }
                    if (isMeterReadPrv)
                    {
                        var _finyear = await _context.FinancialYearDetails.Where(f => f.Id == manualMeterReadingViewModel.FinyeardetailId).FirstOrDefaultAsync();
                        meterReading.Meterpastreadingdate = DateTime.SpecifyKind(new DateTime(_finyear.Startdate.Year, _finyear.Startdate.Month, 18), DateTimeKind.Utc);
                    }
                    else
                        meterReading.Meterpastreadingdate = DateTime.SpecifyKind(manualMeterReadingViewModel.MeterInitReadingDate ?? DateTime.Now, DateTimeKind.Utc);
                    meterReading.Metercurrentreadingddate = manualMeterReadingViewModel.MeterCurrentReadingdDate ?? DateTime.Now;
                    meterReading.Meterreadingprocessdate = manualMeterReadingViewModel.MeterReadingProcessDate ?? DateTime.Now;
                    meterReading.Kwhvalueactualpwr = 0;
                    meterReading.Kvahvalueapparentpwr = 0;
                    meterReading.Powerfactorrefvalue = manualMeterReadingViewModel.PowerFactorRefValue ?? 0;
                    meterReading.Meterphasetype = manualMeterReadingViewModel.MeterPhaseType;
                    meterReading.Createdby = _signedInUserService.CurrentUserName(); //manualMeterReadingViewModel.Createdby;
                    meterReading.IsActive = true;

                    meterReading.Rkvah = manualMeterReadingViewModel.Rkvah ?? 0;
                    meterReading.Status = manualMeterReadingViewModel.Status;
                    meterReading.Mdkva = manualMeterReadingViewModel.Mdkva ?? 0;
                    meterReading.Reliabilityindex = manualMeterReadingViewModel.Reliabilityindex ?? 0;

                    meterReading.Avgmeterreading = manualMeterReadingViewModel.Avgmeterreading ?? 0;
                    meterReading.Mdkw = manualMeterReadingViewModel.Mdkw ?? 0;
                    meterReading.Mdkwts = manualMeterReadingViewModel.Mdkwts;
                    meterReading.Mdkvats = manualMeterReadingViewModel.Mdkvats;
                    meterReading.Pwrondur = manualMeterReadingViewModel.Pwrondur ?? 0;

                    meterReading.Validationstatus = manualMeterReadingViewModel.Validationstatus;
                    meterReading.IsAccept = manualMeterReadingViewModel.IsAccept;
                    meterReading.IsModification = manualMeterReadingViewModel.IsModification;
                    meterReading.IsAssessment = manualMeterReadingViewModel.IsAssessment;

                    meterReading.Kvahimp = manualMeterReadingViewModel.Kvahimp ?? 0;
                    meterReading.Kvahimp1 = manualMeterReadingViewModel.Kvahimp1 ?? 0;
                    meterReading.Kvahimp2 = manualMeterReadingViewModel.Kwhimp2 ?? 0;
                    meterReading.Kvahimp3 = manualMeterReadingViewModel.Kvahimp3 ?? 0;
                    meterReading.Kvahimp4 = manualMeterReadingViewModel.Kvahimp4 ?? 0;
                    meterReading.Kvahimp5 = manualMeterReadingViewModel.Kvahimp5 ?? 0;
                    meterReading.Kvahimp6 = manualMeterReadingViewModel.Kvahimp6 ?? 0;
                    meterReading.Kvahimp7 = manualMeterReadingViewModel.Kvahimp7 ?? 0;
                    meterReading.Kvahimp8 = manualMeterReadingViewModel.Kvahimp8 ?? 0;

                    meterReading.Kwhimp1 = manualMeterReadingViewModel.Kwhimp1 ?? 0;
                    meterReading.Kwhimp2 = manualMeterReadingViewModel.Kwhimp2 ?? 0;
                    meterReading.Kwhimp3 = manualMeterReadingViewModel.Kwhimp3 ?? 0;
                    meterReading.Kwhimp4 = manualMeterReadingViewModel.Kwhimp4 ?? 0;
                    meterReading.Kwhimp5 = manualMeterReadingViewModel.Kwhimp5 ?? 0;
                    meterReading.Kwhimp6 = manualMeterReadingViewModel.Kwhimp6 ?? 0;
                    meterReading.Kwhimp7 = manualMeterReadingViewModel.Kwhimp7 ?? 0;
                    meterReading.Kwhimp8 = manualMeterReadingViewModel.Kwhimp8 ?? 0;
                    meterReading.pf = manualMeterReadingViewModel.pf ?? 0;

                    _context.Meterreadings.Add(meterReading);
                    await _context.SaveChangesAsync();

                    #region Consumer Table update


                    var parsrDtls = _context1.Consumers.Where(mdp => mdp.Meterid == manualMeterReadingViewModel.MeterId).FirstOrDefault();

                    //update ispicked flag, parserstatus;
                    _context1.Entry(parsrDtls).State = EntityState.Modified;
                    _context1.Entry(parsrDtls).Property(x => x.Consumerid).IsModified = false;
                    parsrDtls.Initialmeterunits = manualMeterReadingViewModel.MeterCurrReading ?? 0;
                    //update consumer table
                    _context1.SaveChanges();
                    #endregion

                    return Ok(new
                    {
                        Data = "Data Saved Successfully",
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = HttpStatusCode.OK.ToString()
                    });
                }
                else
                {
                    return Ok(new
                    {
                        Data = "Duplicate Meter Reading data",
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = HttpStatusCode.OK.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveManualMeterReading");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<ManualMeterReadingViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("GetManualMeterReding")]
        public async Task<IActionResult> GetManualMeterReding(bool isConsumer, string searchNumber, int finyearid, int finyeardetailid)
        {
            var result = await _meterReadingService.GetManualMeterReding(isConsumer, searchNumber, finyearid, finyeardetailid);
            return Ok(result);
        }


        [HttpGet, Route("GetAllMeterReadingDataByMonth")]
        public async Task<IActionResult> GetAllMeterReadingDataByMonth(int byMonth, int byYear)
        {
            try
            {
                if (byMonth > 0)
                {
                    var meterReadingInfo = await (from m in _context.Meterreadings
                                                  where m.Finyeardetailid == byMonth && m.Finyearid == byYear
                                                  orderby m.Meterid
                                                  select new MeterReadingDataViewModel
                                                  {
                                                      Id = m.Meterreadingid,
                                                      Meterid = m.Meterid,
                                                      Meterreadingmonth = m.Meterreadingmonth,
                                                      Meterreadingyear = m.Meterreadingyear,
                                                      Meterpastreading = m.Meterpastreading,
                                                      Metercurrreading = m.Metercurrreading,
                                                      Meterconsumeunits = m.Meterconsumeunits,
                                                      Meterpastreadingdate = m.Meterpastreadingdate,
                                                      Metercurrentreadingddate = m.Metercurrentreadingddate,
                                                      Meterreadingprocessdate = m.Meterreadingprocessdate,
                                                      Powerfactorrefvalue = m.Powerfactorrefvalue,
                                                      Meterphasetype = m.Meterphasetype,
                                                      Rkvah = m.Rkvah,
                                                      Status = m.Status,
                                                      Mdkva = m.Mdkva,
                                                      Reliabilityindex = m.Reliabilityindex,
                                                      Avgmeterreading = m.Avgmeterreading,
                                                      Mdkw = m.Mdkw,
                                                      Mdkwts = m.Mdkwts,
                                                      Mdkvats = m.Mdkvats,
                                                      Pwrondur = m.Pwrondur,
                                                      Validationstatus = m.Validationstatus,
                                                      isaccept = m.IsAccept ?? false,
                                                      ismodification = m.IsModification ?? false,
                                                      isassessment = m.IsAssessment ?? false

                                                  }).ToListAsync();
                    if (meterReadingInfo == null || meterReadingInfo.Count == 0)
                    {
                        return NotFound(new
                        {
                            Data = Enumerable.Empty<MeterReadingDataViewModel>(),
                            StatusCode = HttpStatusCode.NotFound,
                            StatusMessage = HttpStatusCode.NotFound.ToString()
                        });
                    }
                    return Ok(new
                    {
                        Data = meterReadingInfo,
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = HttpStatusCode.OK.ToString()
                    });
                }
                else
                {
                    return Ok(new
                    {
                        Data = "Please select Month",
                        StatusCode = HttpStatusCode.OK,
                        StatusMessage = HttpStatusCode.OK.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllMeterReadingDataByMonth");
                return BadRequest(new
                {
                    Data = Enumerable.Empty<MeterReadingDataViewModel>(),
                    StatusCode = HttpStatusCode.BadRequest,
                    StatusMessage = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("PostMeterReading")]
        public async Task<ActionResult> PostMeterReading()
        {
            var result = await _meterReadingService.MeterRadingDataPosting();
            if (result.Success)
                return Ok(ApiResponse<string>.SuccessResponse(null, result.Message));
            else
            {
                var errors = new List<string> { _localizer["CsvFileRequired"] ?? "CSV file is required." };
                return BadRequest(ApiResponse<string>.ErrorResponse(null, errors));
            }
        }

        [HttpPost, Route("SaveManualMeterReading")]
        public async Task<IActionResult> SaveManualMeterReading(ManualMeterReadingGASViewModel manualMeterReadingGASViewModel)
        {
            return Ok(await _meterReadingService.SaveManualMeterReading(manualMeterReadingGASViewModel));

        }
    }
}
