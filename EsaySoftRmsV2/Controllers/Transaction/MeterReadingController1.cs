//using EsaySoft.Rms.API.DataAccessLayer.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
//using System.Net;
//using System.Text;
////using Meter = EsaySoft.Rms.API.DataAccessLayer.Models.Meter;
//using EsaySoft.Rms.API.DataAccessLayer.Arguments;
//using EsaySoft.Rms.API.DataAccessLayer.Database;
//using EsaySoft.RMS.Api.ViewModel;
//using EsaySoft.Rms.API.DataAccessLayer.ViewModels;
//using EsaySoft.Rms.API.DataAccessLayer.ViewModel;
//using EsaySoft.Rms.API.Controllers;
//using EsaySoft.Rms.API.Service.Service.IService;

//namespace EsaySoft.RMS.Api.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class MeterReadingController : ControllerBase
//    {
//        private readonly EsaysoftRmsContext _context;
//        private readonly ILogger<MeterReadingController> _logger;
//        private readonly IManualMeterReadingService _manualMeterReadingService;
//        private readonly IPostSinglePhaseMeterReadingService _postSinglePhaseMeterReadingService;

//        //public MeterReadingController(EsaysoftRmsContext context,
//        //           ILogger<MeterReadingController> logger)
//        //{
//        //    _context = context;
//        //    _logger = logger;
//        //}
//        public MeterReadingController(EsaysoftRmsContext context, IManualMeterReadingService manualMeterReadingService, IPostSinglePhaseMeterReadingService postSinglePhaseMeterReadingService, ILogger<MeterReadingController> logger)
//        {
//            _manualMeterReadingService = manualMeterReadingService;
//            _postSinglePhaseMeterReadingService = postSinglePhaseMeterReadingService;
//            _logger = logger;
//            _context = context;
//        }
//        /// <summary>
//        /// Save Single Phase Meter Reading record
//        /// </summary>
//        /// <param name="sfMeterreadingViewModels"></param>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("PostSinglePhaseMeterReading")]
//        public async Task<IActionResult> PostSinglePhaseMeterReading(SPMeterReading spMeterreadings)
//        {
//            try
//            {
//                return Ok(await _postSinglePhaseMeterReadingService.PostSinglePhaseMeterReading(spMeterreadings));

//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "PostSPMeterReading");
//                return BadRequest(new
//                {
//                    //Data = Enumerable.Empty<SinglePhaseMeterReadingViewModel>(),
//                    StatusCode = HttpStatusCode.BadRequest,
//                    StatusMessage = ex.Message
//                });
//            }
//        }
//        //public async Task<IActionResult> PostSinglePhaseMeterReading(SPMeterReading spMeterreadings)
//        //{
//        //    try
//        //    {
//        //        var jsonString = JsonConvert.SerializeObject(spMeterreadings);
//        //        var mtrPhase = 1;
//        //        Meterdataparser meterdataparser = new Meterdataparser();
//        //        meterdataparser.Jsondatastring = jsonString;
//        //        meterdataparser.Meterphasetype = mtrPhase;
//        //        meterdataparser.Parsestatus = "Inserted";

//        //        _context.Meterdataparsers.Add(meterdataparser);
//        //        await _context.SaveChangesAsync();

//        //        return Ok(new
//        //        {
//        //            Data = "Data Saved Successfully",
//        //            StatusCode = HttpStatusCode.OK,
//        //            StatusMessage = HttpStatusCode.OK.ToString()
//        //        });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "PostSPMeterReading");
//        //        return BadRequest(new
//        //        {
//        //            Data = Enumerable.Empty<SinglePhaseMeterReadingViewModel>(),
//        //            StatusCode = HttpStatusCode.BadRequest,
//        //            StatusMessage = ex.Message
//        //        });
//        //    }
//        //}


//        /// <summary>
//        /// Save Three Phase Meter Reading record
//        /// </summary>
//        /// <param name="tfMeterreadingViewModels"></param>
//        /// <returns></returns>
//        //[HttpPost]
//        //[Route("PostThreePhaseMeterReading")]
//        //public async Task<IActionResult> PostThreePhaseMeterReading(TPMeterReading tpMeterreadings)
//        //{
//        //    try
//        //    {
//        //        //JObject jsonTPMR = JObject.Parse(tpMeterreadings);

//        //        //var jsonString = JsonConvert.SerializeObject(jsonTPMR);
//        //        var jsonString = JsonConvert.SerializeObject(tpMeterreadings);
//        //        var mtrPhase = 3;
//        //        // var jsonDataString = JsonConvert.DeserializeObject(jsonString);
//        //        Meterdataparser meterdataparser = new Meterdataparser();
//        //        meterdataparser.Jsondatastring = jsonString;
//        //        meterdataparser.Meterphasetype = mtrPhase;
//        //        meterdataparser.Parsestatus = "Inserted";

//        //        _context.Meterdataparsers.Add(meterdataparser);
//        //        await _context.SaveChangesAsync();

//        //        return Ok(new
//        //        {
//        //            Data = "Data Saved Successfully",
//        //            StatusCode = HttpStatusCode.OK,
//        //            StatusMessage = HttpStatusCode.OK.ToString()
//        //        });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "PostTPMeterReading");
//        //        return BadRequest(new
//        //        {
//        //            Data = Enumerable.Empty<ThreePhaseMeterReadingViewModel>(),
//        //            StatusCode = HttpStatusCode.BadRequest,
//        //            StatusMessage = ex.Message
//        //        });
//        //    }
//        //}

//        /// <summary>
//        /// Save Meter Reading record
//        /// </summary>
//        /// <param name="meterreadingViewModels"></param>
//        /// <returns></returns>
//        //[HttpPost]
//        //[Route("SaveMeterReading")]

//        //public async Task<IActionResult> SaveMeterReading(MeterReading meterreadingViewModels)
//        //{
//        //    try
//        //    {
//        //        int? meterId;
//        //        foreach (var mtr in meterreadingViewModels.MeterReadingViewModels)
//        //        {
//        //            // get last saved meterid
//        //            meterId = _context.Meters.Where(m => m.Meterserialno == mtr.mtrslno).Select(x => x.Meterid).FirstOrDefault();

//        //            // check meter id exist or not
//        //            if (meterId != null && meterId > 0)
//        //            {
//        //                Meterreading meterReading = new();
//        //                // insert meter reading table
//        //                meterReading.Meterid = meterId;
//        //                meterReading.Meterreadingmonth = mtr.mtrreadmn;
//        //                meterReading.Meterreadingyear = mtr.mtrreadyr;
//        //                meterReading.Meterpastreading = mtr.pastmtrunit;
//        //                meterReading.Metercurrreading = mtr.curmtrunit;
//        //                meterReading.Meterconsumeunits = mtr.diffmtrunit;
//        //                meterReading.Meterpastreadingdate = mtr.pastmtrdt;
//        //                meterReading.Metercurrentreadingddate = mtr.curmtrdt;
//        //                //meterReading.Meterreadingprocessdate = meterreadingViewModels.meterreadingprocessdate;
//        //                meterReading.Kwhvalueactualpwr = mtr.kwhval;
//        //                meterReading.Kvahvalueapparentpwr = mtr.kvahval;
//        //                meterReading.Powerfactorrefvalue = mtr.pf;
//        //                meterReading.Isactive = true;

//        //                _context.Meterreadings.Add(meterReading);
//        //                await _context.SaveChangesAsync();
//        //            }
//        //            else
//        //            {
//        //                // insert meter table
//        //                Meter meter = new();
//        //                meter.Meteraltid = Guid.NewGuid();
//        //                //meter.Metersyscode = mtr.mtrcode;
//        //                //meter.Metershortdesc = mtr.mtrshortdesc;
//        //                //meter.Meterlongdesc = mtr.mtrlongdesc;
//        //                //meter.Meterinstallationdate = mtr.mtrinstdt;
//        //                //meter.Metermanufactureno = mtr.mtrmfacno;
//        //                //meter.Deviceno = mtr.deviceno;
//        //                meter.Meterserialno = mtr.mtrslno;
//        //                meter.Metertype = mtr.mtrtype;
//        //                meter.Createdby = 1; //meterreadingViewModels.createdby;
//        //                meter.Isactive = true;
//        //                meter.Meterreadings.Add(new Meterreading
//        //                {
//        //                    // insert meter reading table
//        //                    //Meterid = meterreadingViewModels.meterid,
//        //                    Meterreadingmonth = mtr.mtrreadmn,
//        //                    Meterreadingyear = mtr.mtrreadyr,
//        //                    Meterpastreading = mtr.pastmtrunit,
//        //                    Metercurrreading = mtr.curmtrunit,
//        //                    Meterconsumeunits = mtr.diffmtrunit,
//        //                    Meterpastreadingdate = mtr.pastmtrdt,
//        //                    Metercurrentreadingddate = mtr.curmtrdt,
//        //                    //Meterreadingprocessdate = mtr.mtrprocessdt,
//        //                    Kwhvalueactualpwr = mtr.kwhval,
//        //                    Kvahvalueapparentpwr = mtr.kvahval,
//        //                    Powerfactorrefvalue = mtr.pf,
//        //                    Createdby = 1, // meterreadingViewModels.createdby;
//        //                    Isactive = true
//        //                });
//        //                _context.Meters.Add(meter);
//        //                await _context.SaveChangesAsync();
//        //            }
//        //        }

//        //        // get last saved meterid
//        //        //var meterId = _context.Meters
//        //        //    .OrderByDescending(m => m.Meterid)
//        //        //    .Select(m => m.Meterid)
//        //        //    .FirstOrDefault();

//        //        //// insert meter reading table
//        //        //Meterreading meterReading = new();
//        //        //meterReading.Meterid = meterreadingViewModels.meterid;
//        //        //meterReading.Meterreadingmonth = meterreadingViewModels.meterreadingmonth;
//        //        //meterReading.Meterreadingyear = meterreadingViewModels.meterreadingyear;
//        //        //meterReading.Meterpastreading = meterreadingViewModels.meterpastreading;

//        //        //meterReading.Metercurrreading = meterreadingViewModels.metercurrreading;
//        //        //meterReading.Meterconsumeunits = meterreadingViewModels.meterconsumeunits;
//        //        //meterReading.Meterpastreadingdate = meterreadingViewModels.meterpastreadingdate;
//        //        //meterReading.Metercurrentreadingddate = meterreadingViewModels.metercurrentreadingddate;

//        //        //meterReading.Meterreadingprocessdate = meterreadingViewModels.meterreadingprocessdate;
//        //        //meterReading.Kwhvalueactualpwr = meterreadingViewModels.kwhvalueactualpwr;
//        //        //meterReading.Kvahvalueapparentpwr = meterreadingViewModels.kvahvalueapparentpwr;
//        //        //meterReading.Powerfactor = meterreadingViewModels.pf;

//        //        //meterReading.Createdby = 1; // meterreadingViewModels.createdby;
//        //        //meterReading.Isactive = true;

//        //        //_context.Meterreadings.Add(meterReading);
//        //        //await _context.SaveChangesAsync();

//        //        return Ok(new
//        //        {
//        //            Data = "Data Saved Successfully",
//        //            StatusCode = HttpStatusCode.OK,
//        //            StatusMessage = HttpStatusCode.OK.ToString()
//        //        });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "SaveMeterReading");
//        //        return BadRequest(new
//        //        {
//        //            Data = Enumerable.Empty<MeterReadingViewModel>(),
//        //            StatusCode = HttpStatusCode.BadRequest,
//        //            StatusMessage = ex.Message
//        //        });
//        //    }

//        //}

//        /// <summary>
//        /// Save Meter Reading record
//        /// </summary>
//        /// <param name="manualMeterReadingViewModel"></param>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("SaveManualMeterReadingOld")]
//        public async Task<IActionResult> SaveManualMeterReadingOld(ManualMeterReadingViewModel manualMeterReadingViewModell)
//        {
//            try
//            {
//                return Ok(await _manualMeterReadingService.SaveManualMeterReadingOld(manualMeterReadingViewModell));

//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "SaveManualMeterReading");
//                return BadRequest(new
//                {
//                    Data = Enumerable.Empty<ManualMeterReadingViewModel>(),
//                    StatusCode = HttpStatusCode.BadRequest,
//                    StatusMessage = ex.Message
//                });
//            }
//        }
//        //public async Task<IActionResult> SaveManualMeterReadingOld(ManualMeterReadingViewModel manualMeterReadingViewModel)
//        //{
//        //    try
//        //    {
//        //        // get last saved meterid
//        //        bool isMeterRead = _context.Meterreadings
//        //                    .Count(m => m.Meterid == manualMeterReadingViewModel.MeterId
//        //&& m.Meterreadingyear == manualMeterReadingViewModel.MeterReadingYear
//        //&& m.Meterreadingmonth == manualMeterReadingViewModel.MeterReadingMonth) > 0;

//        //        // check meter id exist or not
//        //        if (!isMeterRead)
//        //        {
//        //            var prvMonthMeterRead = _context.Meterreadings
//        //                   .Where(m => m.Meterid == manualMeterReadingViewModel.MeterId
//        //&& m.Meterreadingyear == manualMeterReadingViewModel.MeterReadingYear
//        //&& m.Meterreadingmonth == manualMeterReadingViewModel.MeterReadingMonth - 1);

//        //            bool isMeterReadPrv = prvMonthMeterRead.Count() > 0;
//        //            //.Count(m => m.Meterid == manualMeterReadingViewModel.MeterId
//        //            //            && m.Meterreadingyear == manualMeterReadingViewModel.MeterReadingYear
//        //            //            && m.Meterreadingmonth == manualMeterReadingViewModel.MeterReadingMonth - 1) > 0;
//        //            Meterreading meterReading = new();
//        //            // insert meter reading table
//        //            meterReading.Meterid = manualMeterReadingViewModel.MeterId;
//        //            meterReading.Meterreadingmonth = manualMeterReadingViewModel.MeterReadingMonth ?? DateTime.Now.Month;
//        //            meterReading.Meterreadingyear = manualMeterReadingViewModel.MeterReadingYear ?? DateTime.Now.Year;

//        //            if (manualMeterReadingViewModel.Status == "HLK")
//        //            {
//        //                // Last Recorded Consumption, If LRC is not available, go with LF (Load Factor) based billing
//        //                if (isMeterReadPrv)
//        //                {
//        //                    meterReading.Meterpastreading = manualMeterReadingViewModel.MeterPastReading;
//        //                    meterReading.Metercurrreading = manualMeterReadingViewModel.MeterPastReading;
//        //                    meterReading.Meterconsumeunits = manualMeterReadingViewModel.MeterConsumeUnits;
//        //                }
//        //                else
//        //                {   // LF based calculation(Contract Demand in KW X 24 Hours X Billing Days X Load Factor%)
//        //                    var consumerContract = await (from con in _context.Consumers
//        //                                                  join ctcompst in _context.Consumertariffcompsupplytypes on con.Consumerid equals ctcompst.Consumerid
//        //                                                  join t in _context.Tariffcategories on ctcompst.Tariffcategoryid equals t.Tariffcategoryid
//        //                                                  where con.Meterid == manualMeterReadingViewModel.MeterId
//        //                                                  select new { ContractDemand = con.Sanctionload, LoadFactor = t.Loadfactorpercentage }
//        //                                          ).FirstOrDefaultAsync();

//        //                    var lfConsumption = consumerContract.ContractDemand * 24 * 30 * (consumerContract.LoadFactor / 100);
//        //                    meterReading.Meterpastreading = manualMeterReadingViewModel.MeterPastReading;
//        //                    meterReading.Metercurrreading = lfConsumption;
//        //                    meterReading.Meterconsumeunits = lfConsumption;
//        //                    //- manualMeterReadingViewModel.MeterConsumeUnits;
//        //                }
//        //            }
//        //            else if (manualMeterReadingViewModel.Status == "Defective")
//        //            {
//        //                // Consider last three ok bill month's average consumption
//        //                var prv3MonthsMeterConsumtion = _context.Meterreadings
//        //                   .Where(m => m.Meterid == manualMeterReadingViewModel.MeterId
//        //&& m.Status == "OK").OrderByDescending(m => m.Meterreadingmonth).AsNoTracking()
//        //                               .Select(s => s.Meterconsumeunits).Take(3).Sum();
//        //                var prv3MonthsAvgMeterConsumtion = (prv3MonthsMeterConsumtion / 3);
//        //                meterReading.Meterpastreading = prv3MonthsAvgMeterConsumtion;
//        //                meterReading.Metercurrreading = prv3MonthsAvgMeterConsumtion;
//        //                meterReading.Meterconsumeunits = prv3MonthsAvgMeterConsumtion;
//        //            }
//        //            else
//        //            {
//        //                // Ok reading
//        //                meterReading.Meterpastreading = manualMeterReadingViewModel.MeterPastReading ?? 0;
//        //                meterReading.Metercurrreading = manualMeterReadingViewModel.MeterCurrReading ?? 0;
//        //                meterReading.Meterconsumeunits = (manualMeterReadingViewModel.MeterCurrReading ?? 0) - (manualMeterReadingViewModel.MeterPastReading ?? 0);

//        //            }
//        //            if (isMeterReadPrv)
//        //                meterReading.Meterpastreadingdate = DateTime.SpecifyKind(new DateTime(manualMeterReadingViewModel.MeterReadingYear ?? 0, manualMeterReadingViewModel.MeterReadingMonth ?? 0, 18), DateTimeKind.Utc);
//        //            else
//        //                meterReading.Meterpastreadingdate = DateTime.SpecifyKind(manualMeterReadingViewModel.MeterInitReadingDate ?? DateTime.Now, DateTimeKind.Utc);
//        //            meterReading.Metercurrentreadingddate = manualMeterReadingViewModel.MeterCurrentReadingdDate ?? DateTime.Now;
//        //            meterReading.Meterreadingprocessdate = manualMeterReadingViewModel.MeterReadingProcessDate ?? DateTime.Now;
//        //            meterReading.Kwhvalueactualpwr = 0;
//        //            meterReading.Kvahvalueapparentpwr = 0;
//        //            meterReading.Powerfactorrefvalue = 0;
//        //            meterReading.Meterphasetype = manualMeterReadingViewModel.MeterPhaseType;
//        //            meterReading.Createdby = 1;
//        //            meterReading.Isactive = true;

//        //            meterReading.Rkvah = manualMeterReadingViewModel.Rkvah;
//        //            meterReading.Status = manualMeterReadingViewModel.Status;
//        //            meterReading.Mdkva = manualMeterReadingViewModel.Mdkva;
//        //            meterReading.Reliabilityindex = manualMeterReadingViewModel.Reliabilityindex;

//        //            _context.Meterreadings.Add(meterReading);
//        //            await _context.SaveChangesAsync();

//        //            #region Consumer Table update


//        //            var parsrDtls = _context1.Consumers.Where(mdp => mdp.Meterid == manualMeterReadingViewModel.MeterId).FirstOrDefault();

//        //            //update ispicked flag, parserstatus;
//        //            _context1.Entry(parsrDtls).State = EntityState.Modified;
//        //            _context1.Entry(parsrDtls).Property(x => x.Consumerid).IsModified = false;
//        //            parsrDtls.Initialmeterunits = manualMeterReadingViewModel.MeterCurrReading ?? 0;
//        //            //update consumer table
//        //            _context1.SaveChanges();
//        //            #endregion

//        //            return Ok(new
//        //            {
//        //                Data = "Data Saved Successfully",
//        //                StatusCode = HttpStatusCode.OK,
//        //                StatusMessage = HttpStatusCode.OK.ToString()
//        //            });
//        //        }
//        //        else
//        //        {
//        //            return Ok(new
//        //            {
//        //                Data = "Duplicate Meter Reading data",
//        //                StatusCode = HttpStatusCode.OK,
//        //                StatusMessage = HttpStatusCode.OK.ToString()
//        //            });
//        //        }


//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "SaveManualMeterReading");
//        //        return BadRequest(new
//        //        {
//        //            Data = Enumerable.Empty<ManualMeterReadingViewModel>(),
//        //            StatusCode = HttpStatusCode.BadRequest,
//        //            StatusMessage = ex.Message
//        //        });
//        //    }
//        //}

//        /// <summary>
//        /// Save Meter Reading record
//        /// </summary>
//        /// <param name="manualMeterReadingViewModel"></param>
//        /// <returns></returns>
//        //[HttpPost]
//        //[Route("SaveManualMeterReading")]

//        //[HttpPost]
//        //public async Task<IActionResult> SaveManualMeterReading(ManualMeterReadingViewModel manualMeterReadingViewModel)
//        //{
//        //    try
//        //    {
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "SaveManualMeterReading");
//        //        return BadRequest(new
//        //        {
//        //            Data = Enumerable.Empty<ManualMeterReadingViewModel>(),
//        //            StatusCode = HttpStatusCode.BadRequest,
//        //            StatusMessage = ex.Message
//        //        });
//        //    }
//        //}

//        //[HttpGet]
//        //[Route("GetManualMeterReding")]
//        //public async Task<IActionResult> GetManualMeterReding(bool isConsumer, string searchNumber, int meterReadingYear, int meterReadingMonth)
//        //{
//        //    try
//        //    {
//        //        MeterReadingDTO meterReadingDTO = new();
//        //        ConfigurationViewModel configurationViewModel = new ConfigurationViewModel
//        //        {
//        //            BillMonth = meterReadingMonth,
//        //            BillYear = meterReadingYear,
//        //            BillPeriodFrom = new DateTime(meterReadingYear, meterReadingMonth, 1),
//        //            BillPeriodTo = new DateTime(meterReadingYear, meterReadingMonth, DateTime.DaysInMonth(meterReadingYear, meterReadingMonth)),
//        //            ReadingDate = new DateTime(meterReadingYear, meterReadingMonth, DateTime.DaysInMonth(meterReadingYear, meterReadingMonth)),
//        //            BillGenerationDate = new DateTime(meterReadingYear, meterReadingMonth + 1, 1),
//        //            BillPrintingDate = new DateTime(meterReadingYear, meterReadingMonth + 1, 2),
//        //            PaymentDueDate = new DateTime(meterReadingYear, meterReadingMonth + 1, 17),
//        //            CutOffDate = new DateTime(meterReadingYear, meterReadingMonth + 1, DateTime.DaysInMonth(meterReadingYear, meterReadingMonth + 1)),
//        //        };
//        //        meterReadingDTO.ConfigurationVM = configurationViewModel;

//        //        int conNo = isConsumer ? Convert.ToInt32(searchNumber) : 0;

//        //        ConsumerDetailsViewModel consumerDetailsViewModel = null;

//        //        if (conNo > 0)
//        //        {
//        //            consumerDetailsViewModel = await (from c in _context.Consumers
//        //                                              join m in _context.Meters on c.Meterid equals m.Meterid
//        //                                              join d in _context.Divisions on c.Divisionid equals d.Divisionid
//        //                                              join s in _context.Subdivisions on c.Subdivisionid equals s.Subdivisionid
//        //                                              join cs in _context.Consumertariffcompsupplytypes on c.Consumerid equals cs.Consumerid
//        //                                              join st in _context.Supplytypes on cs.Supplytypeid equals st.Supplytypeid
//        //                                              where c.Consumerid == conNo
//        //                                              select new ConsumerDetailsViewModel
//        //                                              {
//        //                                                  ConsumerNo = c.Consumerid.ToString(),
//        //                                                  ConsumerMSN = m.Meterserialno,
//        //                                                  ConsumerName = c.Firstname,
//        //                                                  Division = d.Divisionshortdesc,
//        //                                                  SubDivision = s.Subdivisionshortdesc,
//        //                                                  SupplyType = st.Supplytypesyscode,
//        //                                                  MeterPhaseType = m.Metertype,
//        //                                                  LastReadingKwh = c.Initialmeterunits ?? 0,
//        //                                                  Meterinstallationdate = m.Meterinstallationdate,
//        //                                                  MeterId = m.Meterid ?? 0
//        //                                              }).FirstOrDefaultAsync();
//        //        }
//        //        else
//        //        {
//        //            consumerDetailsViewModel = await (from c in _context.Consumers
//        //                                              join m in _context.Meters on c.Meterid equals m.Meterid
//        //                                              join d in _context.Divisions on c.Divisionid equals d.Divisionid
//        //                                              join s in _context.Subdivisions on c.Subdivisionid equals s.Subdivisionid
//        //                                              where m.Meterserialno == searchNumber
//        //                                              select new ConsumerDetailsViewModel
//        //                                              {
//        //                                                  ConsumerNo = c.Consumerid.ToString(),
//        //                                                  ConsumerMSN = m.Meterserialno,
//        //                                                  ConsumerName = c.Firstname,
//        //                                                  Division = d.Divisionshortdesc,
//        //                                                  SubDivision = s.Subdivisionshortdesc,
//        //                                                  MeterPhaseType = m.Metertype,
//        //                                                  LastReadingKwh = c.Initialmeterunits ?? 0,
//        //                                                  Meterinstallationdate = m.Meterinstallationdate,
//        //                                                  MeterId = m.Meterid ?? 0
//        //                                              }).FirstOrDefaultAsync();
//        //        }

//        //        if (consumerDetailsViewModel != null)
//        //        {
//        //            meterReadingDTO.ConsumerDetailsVM = consumerDetailsViewModel;
//        //        }

//        //        if (conNo == 0)
//        //            conNo = await (from c in _context.Consumers
//        //                           join m in _context.Meters on c.Meterid equals m.Meterid
//        //                           where m.Meterserialno == searchNumber
//        //                           select c.Consumerid).FirstOrDefaultAsync();

//        //        //int meterReadingYear = DateTime.Now.Month == 1 ? DateTime.Now.Year - 1 : DateTime.Now.Year;

//        //        var meterReadingDetailViewModel = await (from mr in _context.Meterreadings
//        //                                                 join c in _context.Consumers on mr.Meterid equals c.Meterid
//        //                                                 join m in _context.Meters on c.Meterid equals m.Meterid
//        //                                                 where c.Consumerid == conNo && mr.Meterreadingyear == meterReadingYear && mr.Meterreadingmonth == meterReadingMonth - 1
//        //                                                 select new MeterReadingDetailViewModel
//        //                                                 {
//        //                                                     //LastReadingKwh = mr.Kwhvalueactualpwr ?? 0,
//        //                                                     LastReadingKvah = mr.Kvahvalueapparentpwr ?? 0,
//        //                                                     LastReadingRKvah = mr.Rkvah ?? 0,
//        //                                                     LastReadingKwh = c.Initialmeterunits ?? 0,
//        //                                                     MeterPhaseType = m.Metertype
//        //                                                 }).FirstOrDefaultAsync();

//        //        if (meterReadingDetailViewModel != null)
//        //        {
//        //            meterReadingDTO.MeterReadingDetailVM = meterReadingDetailViewModel;
//        //        }
//        //        else
//        //        {
//        //            meterReadingDTO.MeterReadingDetailVM = new MeterReadingDetailViewModel();
//        //            meterReadingDTO.MeterReadingDetailVM.LastReadingKvah = 0;
//        //            meterReadingDTO.MeterReadingDetailVM.LastReadingRKvah = 0;
//        //            meterReadingDTO.MeterReadingDetailVM.LastReadingKwh = (consumerDetailsViewModel == null ? 0 : consumerDetailsViewModel.LastReadingKwh);
//        //            meterReadingDTO.MeterReadingDetailVM.MeterPhaseType = (consumerDetailsViewModel == null ? "Single Phase" : consumerDetailsViewModel.MeterPhaseType);
//        //        }

//        //        return Ok(new
//        //        {
//        //            Data = meterReadingDTO,
//        //            StatusCode = HttpStatusCode.OK,
//        //            StatusMessage = HttpStatusCode.OK.ToString()
//        //        });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "GetManualMeterReding");
//        //        return BadRequest(new
//        //        {
//        //            Data = Enumerable.Empty<MeterReadingDTO>(),
//        //            StatusCode = HttpStatusCode.BadRequest,
//        //            StatusMessage = ex.Message
//        //        });
//        //    }
//        //}

//        //private async Task GetStatusOnConsumption(int consumerId)
//        //{
//        //    var result = await _context.Meterreadings
//        //        .Join(_context.Consumers,
//        //            m => m.Meterid,
//        //            c => c.Meterid,
//        //            (m, c) => new { m, c })
//        //        .Where(mc =>
//        //            //mc.c.Consumerid == 25 &&
//        //            (DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month == mc.m.Meterreadingmonth ||
//        //            DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 1 == mc.m.Meterreadingmonth ||
//        //            DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 2 == mc.m.Meterreadingmonth ||
//        //            DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 3 == mc.m.Meterreadingmonth))
//        //        .OrderBy(mc => mc.c.Consumerid)
//        //        .ThenBy(mc => mc.m.Meterreadingyear)
//        //        .ThenBy(mc => mc.m.Meterreadingmonth)
//        //        .Select(mc => new
//        //        {
//        //            mc.c.Consumerid,
//        //            mc.m.Meterreadingyear,
//        //            mc.m.Meterreadingmonth,
//        //            mc.m.Meterconsumeunits
//        //        }).ToListAsync();

//        //    var consumers = await _context.Meterreadings
//        //        .Join(_context.Consumers,
//        //            m => m.Meterid,
//        //            c => c.Meterid,
//        //            (m, c) => new { m, c })
//        //        .Where(mc =>
//        //            (DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month == mc.m.Meterreadingmonth ||
//        //            DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 1 == mc.m.Meterreadingmonth ||
//        //            DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 2 == mc.m.Meterreadingmonth ||
//        //            DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 3 == mc.m.Meterreadingmonth))
//        //        .OrderBy(mc => mc.c.Consumerid)
//        //        .ThenBy(mc => mc.m.Meterreadingyear)
//        //        .ThenBy(mc => mc.m.Meterreadingmonth)
//        //        .Select(mc => new
//        //        {
//        //            mc.c.Consumerid
//        //        }).Distinct().ToListAsync();

//        //    foreach (var consumer in consumers)
//        //    {
//        //        foreach (var mr in result)
//        //        {

//        //        }
//        //    }
//        //}

//        [HttpGet]
//        [Route("GetManualMeterReding")]
//        public async Task<IActionResult> GetManualMeterReding(bool isConsumer, string searchNumber, int meterReadingYear, int meterReadingMonth)
//        {
//            try
//            {
//                MeterReadingDTO meterReadingDTO = new();
//                ConfigurationViewModel configurationViewModel = new ConfigurationViewModel
//                {
//                    BillMonth = meterReadingMonth,
//                    BillYear = meterReadingYear,
//                    BillPeriodFrom = new DateTime(meterReadingYear, meterReadingMonth, 1),
//                    BillPeriodTo = new DateTime(meterReadingYear, meterReadingMonth, DateTime.DaysInMonth(meterReadingYear, meterReadingMonth)),
//                    ReadingDate = new DateTime(meterReadingYear, meterReadingMonth, DateTime.DaysInMonth(meterReadingYear, meterReadingMonth)),
//                    BillGenerationDate = new DateTime(meterReadingYear, meterReadingMonth + 1, 1),
//                    BillPrintingDate = new DateTime(meterReadingYear, meterReadingMonth + 1, 2),
//                    PaymentDueDate = new DateTime(meterReadingYear, meterReadingMonth + 1, 17),
//                    CutOffDate = new DateTime(meterReadingYear, meterReadingMonth + 1, DateTime.DaysInMonth(meterReadingYear, meterReadingMonth + 1)),
//                };
//                meterReadingDTO.ConfigurationVM = configurationViewModel;

//                int conNo = isConsumer ? Convert.ToInt32(searchNumber) : 0;

//                ConsumerDetailsViewModel consumerDetailsViewModel = null;

//                if (conNo > 0)
//                {
//                    consumerDetailsViewModel = await (from c in _context.Consumers
//                                                      join m in _context.Meters on c.Meterid equals m.Meterid
//                                                      join d in _context.Divisions on c.Divisionid equals d.Divisionid
//                                                      join s in _context.Subdivisions on c.Subdivisionid equals s.Subdivisionid
//                                                      join cs in _context.Consumertariffcategorysupplytypes on c.Consumerid equals cs.Consumerid
//                                                      join st in _context.Supplytypes on cs.Supplytypeid equals st.Supplytypeid
//                                                      where c.Consumerid == conNo
//                                                      select new ConsumerDetailsViewModel
//                                                      {
//                                                          ConsumerNo = c.Consumerid.ToString(),
//                                                          ConsumerMSN = m.Meterserialno,
//                                                          ConsumerName = c.Firstname,
//                                                          Division = d.Divisionshortdesc,
//                                                          SubDivision = s.Subdivisionshortdesc,
//                                                          SupplyType = st.Supplytypesyscode,
//                                                          MeterPhaseType = m.Metertype ?? 0,
//                                                          LastReadingKwh = c.Initialmeterunits ?? 0,
//                                                          Meterinstallationdate = m.Meterinstallationdate,
//                                                          MeterId = m.Meterid
//                                                      }).FirstOrDefaultAsync();
//                }
//                else
//                {
//                    consumerDetailsViewModel = await (from c in _context.Consumers
//                                                      join m in _context.Meters on c.Meterid equals m.Meterid
//                                                      join d in _context.Divisions on c.Divisionid equals d.Divisionid
//                                                      join s in _context.Subdivisions on c.Subdivisionid equals s.Subdivisionid
//                                                      where m.Meterserialno == searchNumber
//                                                      select new ConsumerDetailsViewModel
//                                                      {
//                                                          ConsumerNo = c.Consumerid.ToString(),
//                                                          ConsumerMSN = m.Meterserialno,
//                                                          ConsumerName = c.Firstname,
//                                                          Division = d.Divisionshortdesc,
//                                                          SubDivision = s.Subdivisionshortdesc,
//                                                          MeterPhaseType = m.Metertype ?? 0,
//                                                          LastReadingKwh = c.Initialmeterunits ?? 0,
//                                                          Meterinstallationdate = m.Meterinstallationdate,
//                                                          MeterId = m.Meterid
//                                                      }).FirstOrDefaultAsync();
//                }

//                if (consumerDetailsViewModel != null)
//                {
//                    meterReadingDTO.ConsumerDetailsVM = consumerDetailsViewModel;
//                }

//                if (conNo == 0)
//                    conNo = await (from c in _context.Consumers
//                                   join m in _context.Meters on c.Meterid equals m.Meterid
//                                   where m.Meterserialno == searchNumber
//                                   select c.Consumerid).FirstOrDefaultAsync();

//                //int meterReadingYear = DateTime.Now.Month == 1 ? DateTime.Now.Year - 1 : DateTime.Now.Year;

//                var meterReadingDetailViewModel = await (from mr in _context.Meterreadings
//                                                         join c in _context.Consumers on mr.Meterid equals c.Meterid
//                                                         join m in _context.Meters on c.Meterid equals m.Meterid
//                                                         where c.Consumerid == conNo && mr.Meterreadingyear == meterReadingYear && mr.Meterreadingmonth == meterReadingMonth - 1
//                                                         select new MeterReadingDetailViewModel
//                                                         {
//                                                             //LastReadingKwh = mr.Kwhvalueactualpwr ?? 0,
//                                                             LastReadingKvah = mr.Kvahvalueapparentpwr ?? 0,
//                                                             LastReadingRKvah = mr.Rkvah ?? 0,
//                                                             LastReadingKwh = c.Initialmeterunits ?? 0,
//                                                             MeterPhaseType = m.Metertype ?? 0
//                                                         }).FirstOrDefaultAsync();

//                if (meterReadingDetailViewModel != null)
//                {
//                    meterReadingDTO.MeterReadingDetailVM = meterReadingDetailViewModel;
//                }
//                else
//                {
//                    meterReadingDTO.MeterReadingDetailVM = new MeterReadingDetailViewModel();
//                    meterReadingDTO.MeterReadingDetailVM.LastReadingKvah = 0;
//                    meterReadingDTO.MeterReadingDetailVM.LastReadingRKvah = 0;
//                    meterReadingDTO.MeterReadingDetailVM.LastReadingKwh = (consumerDetailsViewModel == null ? 0 : consumerDetailsViewModel.LastReadingKwh);
//                    meterReadingDTO.MeterReadingDetailVM.MeterPhaseType = (consumerDetailsViewModel == null ? 351 : consumerDetailsViewModel.MeterPhaseType);
//                }

//                return Ok(new
//                {
//                    Data = meterReadingDTO,
//                    StatusCode = HttpStatusCode.OK,
//                    StatusMessage = HttpStatusCode.OK.ToString()
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "GetManualMeterReding");
//                return BadRequest(new
//                {
//                    Data = Enumerable.Empty<MeterReadingDTO>(),
//                    StatusCode = HttpStatusCode.BadRequest,
//                    StatusMessage = ex.Message
//                });
//            }
//        }

//        private async Task GetStatusOnConsumption(int consumerId)
//        {
//            var result = await _context.Meterreadings
//                .Join(_context.Consumers,
//                    m => m.Meterid,
//                    c => c.Meterid,
//                    (m, c) => new { m, c })
//                .Where(mc =>
//                    //mc.c.Consumerid == 25 &&
//                    (DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month == mc.m.Meterreadingmonth ||
//                    DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 1 == mc.m.Meterreadingmonth ||
//                    DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 2 == mc.m.Meterreadingmonth ||
//                    DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 3 == mc.m.Meterreadingmonth))
//                .OrderBy(mc => mc.c.Consumerid)
//                .ThenBy(mc => mc.m.Meterreadingyear)
//                .ThenBy(mc => mc.m.Meterreadingmonth)
//                .Select(mc => new
//                {
//                    mc.c.Consumerid,
//                    mc.m.Meterreadingyear,
//                    mc.m.Meterreadingmonth,
//                    mc.m.Meterconsumeunits
//                }).ToListAsync();

//            var consumers = await _context.Meterreadings
//                .Join(_context.Consumers,
//                    m => m.Meterid,
//                    c => c.Meterid,
//                    (m, c) => new { m, c })
//                .Where(mc =>
//                    (DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month == mc.m.Meterreadingmonth ||
//                    DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 1 == mc.m.Meterreadingmonth ||
//                    DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 2 == mc.m.Meterreadingmonth ||
//                    DateTime.Now.Year == mc.m.Meterreadingyear && DateTime.Now.Month - 3 == mc.m.Meterreadingmonth))
//                .OrderBy(mc => mc.c.Consumerid)
//                .ThenBy(mc => mc.m.Meterreadingyear)
//                .ThenBy(mc => mc.m.Meterreadingmonth)
//                .Select(mc => new
//                {
//                    mc.c.Consumerid
//                }).Distinct().ToListAsync();

//            foreach (var consumer in consumers)
//            {
//                foreach (var mr in result)
//                {

//                }
//            }
//        }

//        /// <summary>
//        /// Upload Single Phase CSV File
//        /// </summary>
//        /// <param name="file"></param>
//        /// <returns></returns>
//        //[HttpPost]
//        //[Route("UploadFileSinglePhaseCSV"), DisableRequestSizeLimit]
//        //[HasPermission(Permissions.StudentMiscStatus.Create)]
//        //public async Task<IActionResult> UploadFileSinglePhaseCSV([FromForm] FileInputModel file)
//        //{
//        //    try
//        //    {
//        //        var stream = file.UploadFile.OpenReadStream();
//        //        var csv = new List<string[]>();
//        //        MemoryStream ms = new MemoryStream();
//        //        await stream.CopyToAsync(ms);
//        //        stream.Close();
//        //        var outputFileString = System.Text.Encoding.UTF8.GetString(ms.ToArray());

//        //        int i = 0;
//        //        foreach (var item in outputFileString.Split(Environment.NewLine))
//        //        {
//        //            Meterreadingsinglephase objData = new Meterreadingsinglephase();

//        //            if (i > 0)
//        //            {
//        //                if (item != null)
//        //                {
//        //                    if (item.ToString().Contains(','))
//        //                    {
//        //                        #region Single phase meter
//        //                        string[] str = item.ToString().Split(',');
//        //                        //msn,ts,pf,kwhimp,kwhimp1,kwhimp2,kwhimp3,kwhimp4,kwhimp5,kwhimp6,kwhimp7,kwhimp8,kvahimp,kvahimp1,kvahimp2,kvahimp3,kvahimp4,kvahimp5,kvahimp6,kvahimp7,kvahimp8,
//        //                        //mdkwimp,mdkwimpts,mdkvaimp,mdkvaimpts,pwrondur,kwhexp,kvahexp,mdkwexp,mdkwexpts,mdkvaexp,mdkvaexpts,phase
//        //                        objData.Meterserialno = str[0];
//        //                        objData.Ts = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc);
//        //                        objData.Pf = Convert.ToDecimal(str[2]);
//        //                        if (str[3] != "" && str[3].ToLower() != "null")
//        //                            objData.Kwhimp = Convert.ToDecimal(str[3]);
//        //                        if (str[4] != "" && str[4].ToLower() != "null")
//        //                            objData.Kwhimp1 = Convert.ToDecimal(str[4]);
//        //                        if (str[5] != "" && str[5].ToLower() != "null")
//        //                            objData.Kwhimp2 = Convert.ToDecimal(str[5]);
//        //                        if (str[6] != "" && str[6].ToLower() != "null")
//        //                            objData.Kwhimp3 = Convert.ToDecimal(str[6]);
//        //                        if (str[7] != "" && str[7].ToLower() != "null")
//        //                            objData.Kwhimp4 = Convert.ToDecimal(str[7]);
//        //                        if (str[8] != "" && str[8].ToLower() != "null")
//        //                            objData.Kwhimp5 = Convert.ToDecimal(str[8]);
//        //                        if (str[9] != "" && str[9].ToLower() != "null")
//        //                            objData.Kwhimp6 = Convert.ToDecimal(str[9]);
//        //                        if (str[10] != "" && str[10].ToLower() != "null")
//        //                            objData.Kwhimp7 = Convert.ToDecimal(str[10]);
//        //                        if (str[11] != "" && str[11].ToLower() != "null")
//        //                            objData.Kwhimp8 = Convert.ToDecimal(str[11]);
//        //                        if (str[12] != "" && str[12].ToLower() != "null")
//        //                            objData.Kvahimp = Convert.ToDecimal(str[12]);
//        //                        if (str[13] != "" && str[13].ToLower() != "null")
//        //                            objData.Kvahimp1 = Convert.ToDecimal(str[13]);
//        //                        if (str[14] != "" && str[14].ToLower() != "null")
//        //                            objData.Kvahimp2 = Convert.ToDecimal(str[14]);
//        //                        if (str[15] != "" && str[15].ToLower() != "null")
//        //                            objData.Kvahimp3 = Convert.ToDecimal(str[15]);
//        //                        if (str[16] != "" && str[16].ToLower() != "null")
//        //                            objData.Kvahimp4 = Convert.ToDecimal(str[16]);
//        //                        if (str[17] != "" && str[17].ToLower() != "null")
//        //                            objData.Kvahimp5 = Convert.ToDecimal(str[17]);
//        //                        if (str[18] != "" && str[18].ToLower() != "null")
//        //                            objData.Kvahimp6 = Convert.ToDecimal(str[18]);
//        //                        if (str[19] != "" && str[19].ToLower() != "null")
//        //                            objData.Kvahimp7 = Convert.ToDecimal(str[19]);
//        //                        if (str[20] != "" && str[20].ToLower() != "null")
//        //                            objData.Kvahimp8 = Convert.ToDecimal(str[20]);
//        //                        if (str[21] != "" && str[21].ToLower() != "null")
//        //                            objData.Mdkwimp = Convert.ToDecimal(str[21]);
//        //                        if (str[22] != "" && str[22] != "0" && str[22].ToLower() != "null")
//        //                            objData.Mdkwimpts = DateTime.SpecifyKind(Convert.ToDateTime(str[22]), DateTimeKind.Utc);
//        //                        if (str[23] != "" && str[23].ToLower() != "null")
//        //                            objData.Mdkvaimp = Convert.ToDecimal(str[23]);
//        //                        if (str[24] != "" && str[24] != "0" && str[24].ToLower() != "null")
//        //                            objData.Mdkvaimpts = DateTime.SpecifyKind(Convert.ToDateTime(str[24]), DateTimeKind.Utc);
//        //                        if (str[25] != "" && str[25].ToLower() != "null")
//        //                            objData.Pwrondur = Convert.ToInt32(str[25]);
//        //                        if (str[26] != "" && str[26].ToLower() != "null")
//        //                            objData.Kwhexp = Convert.ToDecimal(str[26]);
//        //                        if (str[27] != "" && str[27].ToLower() != "null")
//        //                            objData.Kvahexp = Convert.ToDecimal(str[27]);
//        //                        if (str[28] != "" && str[28].ToLower() != "null")
//        //                            objData.Mdkwexp = Convert.ToDecimal(str[28]);
//        //                        if (str[29] != "" && str[29] != "0" && str[29].ToLower() != "null")
//        //                            objData.Mdkwexpts = DateTime.SpecifyKind(Convert.ToDateTime(str[29]), DateTimeKind.Utc);
//        //                        if (str[30] != "" && str[30].ToLower() != "null")
//        //                            objData.Mdkvaexp = Convert.ToDecimal(str[30]);
//        //                        if (str[31] != "" && str[31] != "0" && str[31].ToLower() != "null")
//        //                            objData.Mdkvaexpts = DateTime.SpecifyKind(Convert.ToDateTime(str[31]), DateTimeKind.Utc);
//        //                        if (str[32] != "" && str[32].ToLower() != "null")
//        //                            objData.Phase = Convert.ToInt32(str[32]);


//        //                        _context.Meterreadingsinglephases.Add(objData);
//        //                        await _context.SaveChangesAsync();

//        //                        #endregion

//        //                        #region Save in Meter Reading Data

//        //                        // Fetch consumer data by meter id
//        //                        var conDtls = await (from c in _context.Consumers
//        //                                             where c.Meterid == Convert.ToInt32(str[0])
//        //                                             select new { Initialmeterunits = c.Initialmeterunits, Consumerid = c.Consumerid }).FirstOrDefaultAsync();

//        //                        Meterreading meterReading = new();
//        //                        // insert meter reading table
//        //                        meterReading.Meterid = Convert.ToInt32(str[0]);
//        //                        meterReading.Meterreadingmonth = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc).Month; // get year month
//        //                        meterReading.Meterreadingyear = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc).Year; //// get year year
//        //                        if (conDtls != null)
//        //                            meterReading.Meterpastreading = conDtls.Initialmeterunits;
//        //                        if (str[3] != "" && str[3].ToLower() != "null")
//        //                        {
//        //                            meterReading.Metercurrreading = Convert.ToDecimal(str[3]);
//        //                            if (conDtls != null)
//        //                                meterReading.Meterconsumeunits = Convert.ToDecimal(str[3]) - conDtls.Initialmeterunits;
//        //                        }
//        //                        meterReading.Meterpastreadingdate = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc).AddDays(-30);
//        //                        meterReading.Metercurrentreadingddate = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc);
//        //                        meterReading.Meterreadingprocessdate = DateTime.SpecifyKind(Convert.ToDateTime(str[1]), DateTimeKind.Utc);
//        //                        //meterReading.Kwhvalueactualpwr = null;
//        //                        //meterReading.Kvahvalueapparentpwr = null;
//        //                        meterReading.Powerfactorrefvalue = Convert.ToDecimal(str[2]);
//        //                        meterReading.Meterphasetype = str[32];
//        //                        meterReading.Createdby = 1;
//        //                        meterReading.Isactive = true;
//        //                        if (str[21] != "" && str[21].ToLower() != "null")
//        //                            meterReading.Mdkw = Convert.ToDecimal(str[21]);
//        //                        if (str[22] != "" && str[22] != "0" && str[22].ToLower() != "null")
//        //                            meterReading.Mdkwts = DateTime.SpecifyKind(Convert.ToDateTime(str[22]), DateTimeKind.Utc);
//        //                        if (str[23] != "" && str[23].ToLower() != "null")
//        //                            meterReading.Mdkva = Convert.ToDecimal(str[23]);
//        //                        if (str[24] != "" && str[24] != "0" && str[24].ToLower() != "null")
//        //                            meterReading.Mdkvats = DateTime.SpecifyKind(Convert.ToDateTime(str[24]), DateTimeKind.Utc);
//        //                        if (str[25] != "" && str[25].ToLower() != "null")
//        //                            meterReading.Pwrondur = Convert.ToInt32(str[25]);
//        //                        meterReading.Status = "OK";

//        //                        _context.Meterreadings.Add(meterReading);
//        //                        await _context.SaveChangesAsync();
//        //                        #endregion

//        //                        #region Consumer Table update


//        //                        var parsrDtls = _context1.Consumers.Where(mdp => mdp.Consumerid == conDtls.Consumerid).FirstOrDefault();

//        //                        //update ispicked flag, parserstatus;
//        //                        _context1.Entry(parsrDtls).State = EntityState.Modified;
//        //                        _context1.Entry(parsrDtls).Property(x => x.Consumerid).IsModified = false;
//        //                        parsrDtls.Initialmeterunits = Convert.ToDecimal(str[3]);

//        //                        //update consumer table
//        //                        _context1.SaveChanges();
//        //                        #endregion

//        //                    }
//        //                    else
//        //                    {
//        //                        break;
//        //                    }
//        //                }
//        //            }
//        //            i++;

//        //        }

//        //        return Ok(new
//        //        {
//        //            Data = 1,
//        //            StatusCode = HttpStatusCode.OK,
//        //            StatusMessage = HttpStatusCode.OK.ToString()
//        //        });

//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "UploadFileSinglePhaseCSV");
//        //        return BadRequest(new
//        //        {
//        //            Data = Enumerable.Empty<ConsumerInfoViewModel>(),
//        //            StatusCode = HttpStatusCode.BadRequest,
//        //            StatusMessage = ex.Message
//        //        });
//        //    }
//        //}

//        /// <summary>
//        /// Get All Meter Reading Data
//        /// </summary>
//        /// <param name="billGrpId"></param>
//        /// <returns></returns>

//        //[HttpGet, Route("GetAllMeterReadingDataByMonth")]
//        //public async Task<IActionResult> GetAllMeterReadingDataByMonth(int byMonth, int byYear)
//        //{
//        //    try
//        //    {
//        //        if (byMonth > 0)
//        //        {
//        //            var meterReadingInfo = await (from m in _context.Meterreadings
//        //                                          where m.Meterreadingmonth == byMonth && m.Meterreadingyear == byYear
//        //                                          orderby m.Meterid
//        //                                          select new MeterReadingDataViewModel
//        //                                          {
//        //                                              Id = m.Meterreadingid,
//        //                                              Meterid = m.Meterid,
//        //                                              Meterreadingmonth = m.Meterreadingmonth,
//        //                                              Meterreadingyear = m.Meterreadingyear,
//        //                                              Meterpastreading = m.Meterpastreading,
//        //                                              Metercurrreading = m.Metercurrreading,
//        //                                              Meterconsumeunits = m.Meterconsumeunits,
//        //                                              Meterpastreadingdate = m.Meterpastreadingdate,
//        //                                              Metercurrentreadingddate = m.Metercurrentreadingddate,
//        //                                              Meterreadingprocessdate = m.Meterreadingprocessdate,
//        //                                              //Createdby = m.Createdby,
//        //                                              //Createddate = m.Createddate,
//        //                                              //Updatedby = m.Updatedby,
//        //                                              //Updateddate = m.Updateddate,
//        //                                              //Isactive = m.Isactive,
//        //                                              //Isdeleted = m.Isdeleted,
//        //                                              //Kwhvalueactualpwr = m.Kwhvalueactualpwr,
//        //                                              //Kvahvalueapparentpwr = m.Kvahvalueapparentpwr,
//        //                                              Powerfactorrefvalue = m.Powerfactorrefvalue,
//        //                                              Meterphasetype = m.Meterphasetype
//        //                                              //Rkvah = m.Rkvah,
//        //                                              //Status = m.Status,
//        //                                              //Mdkva = m.Mdkva,
//        //                                              //Reliabilityindex = m.Reliabilityindex

//        //                                          }).ToListAsync();
//        //            if (meterReadingInfo == null || meterReadingInfo.Count == 0)
//        //            {
//        //                return NotFound(new
//        //                {
//        //                    Data = Enumerable.Empty<MeterReadingDataViewModel>(),
//        //                    StatusCode = HttpStatusCode.NotFound,
//        //                    StatusMessage = HttpStatusCode.NotFound.ToString()
//        //                });
//        //            }
//        //            return Ok(new
//        //            {
//        //                Data = meterReadingInfo,
//        //                StatusCode = HttpStatusCode.OK,
//        //                StatusMessage = HttpStatusCode.OK.ToString()
//        //            });
//        //        }
//        //        else
//        //        {
//        //            return Ok(new
//        //            {
//        //                Data = "Please select Month",
//        //                StatusCode = HttpStatusCode.OK,
//        //                StatusMessage = HttpStatusCode.OK.ToString()
//        //            });
//        //        }



//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "GetAllMeterReadingDataByMonth");
//        //        return BadRequest(new
//        //        {
//        //            Data = Enumerable.Empty<MeterReadingDataViewModel>(),
//        //            StatusCode = HttpStatusCode.BadRequest,
//        //            StatusMessage = ex.Message
//        //        });
//        //    }
//        //}
//    }
//}
