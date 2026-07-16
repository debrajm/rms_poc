using CsvHelper;
using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Service.IService.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Helper;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;

namespace EsaySoft.Rms.API.Service.Service.TransactionService
{
    public class MeterReadingService : IMeterReadingService
    {
        private readonly ILogger<MeterReadingService> _logger;
        private readonly IMeterReadingRepository _meterReadingRepository;
        private readonly IErrorLogInfoRepository _errorLogInfoRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly EsaysoftRmsContext _context;
        private readonly IConfiguration _configuration;
        private readonly string _fileStoragePath;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IFinancialYearService _financialYearService;
        private readonly IRepository<MeterReadingFailed> _meterReadingFailedRepository;
        private readonly IMeterRepository _meterRepository;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConsumerSupplyInfoRepository _consumerSupplyInfoRepository;

        public MeterReadingService(IConfiguration configuration, ILogger<MeterReadingService> logger, ISignedInUserService signedInUserService,
                                   IMeterReadingRepository meterReadingRepository, EsaysoftRmsContext context, IStringLocalizer<SharedResource> localizer,
                                   IFinancialYearService financialYearService, IRepository<MeterReadingFailed> meterReadingFailedRepository,
                                   IMeterRepository meterRepository, IServiceProvider serviceProvider,
                                   IConsumerSupplyInfoRepository consumerSupplyInfoRepository)
        {
            _logger = logger;
            _signedInUserService = signedInUserService;
            _meterReadingRepository = meterReadingRepository;
            _context = context;
            _configuration = configuration;
            _fileStoragePath = configuration["FileStorage:Path"];
            _localizer = localizer;
            _financialYearService = financialYearService;
            _meterReadingFailedRepository = meterReadingFailedRepository;
            _meterRepository = meterRepository;
            _serviceProvider = serviceProvider;
            _consumerSupplyInfoRepository = consumerSupplyInfoRepository;
        }

        public async Task<(bool Success, string Message)> MeterRadingDataPosting()
        {
            //Task<BaseViewModel>
            //var baseViewModel = new BaseViewModel();
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            //Get the absolute path from DB
            var fileDetail = await _context.Meterdataparsers
                            .Where(f => f.Ispicked == false && f.Isparsed == false && f.UtilityType.ToUpper() == utilityType).FirstOrDefaultAsync();
            if (fileDetail == null)
                return (false, _localizer["NotFound"] ?? "Record(s) not found.");

            // Build absolute path (adjust base path according to your storage location)
            string normalizedPath = (fileDetail.FilePath ?? "").Replace("/", Path.DirectorySeparatorChar.ToString());
            string absolutePath = Path.Combine(_fileStoragePath, normalizedPath);

            using var stream = new FileStream(absolutePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            //stream.Close();

            // update file detail status
            fileDetail.Ispicked = true;
            _context.Update(fileDetail);
            await _context.SaveChangesAsync();

            var outputFileString = Encoding.UTF8.GetString(ms.ToArray());

            if (string.IsNullOrWhiteSpace(outputFileString))
                return (false, string.Format(_localizer["FileEmpty"], "CSV"));

            int batchSize = Convert.ToInt32(_configuration["Settings:BatchDataLimit"] ?? "10000");
            long totalInserted = 0;
            //int batchNumber = 0;
            var messageBuilder = new StringBuilder();
            ms.Position = 0; // Important: reset stream position to beginning

            // Parse CSV to list of objects
            List<MeterReadingDataDto> meterReadings;
            List<int> finyearDetailIds = new List<int>();
            var finyearDetailIdsSet = new HashSet<int>();
            //using (var stream = csvFile.OpenReadStream())
            using (var reader = new StreamReader(ms))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                meterReadings = csv.GetRecords<MeterReadingDataDto>().ToList();
            }

            if (meterReadings == null || meterReadings.Count == 0)
            {
                return (false, _localizer["NotFound"] ?? "Record(s) not found.");
            }

            // Collect all meterIds for batch queries
            var meterIds = meterReadings.Select(m => m.MSN).Distinct().ToList();

            // Preload required data in bulk (avoid N+1 queries)
            var consumers = await _context.Consumers
                .Where(c => (meterIds.Contains(c.Meterid) || meterIds.Contains(c.Prvconsumerid)) && c.IsActive == true)
                .ToDictionaryAsync(c => c.Meterid);

            var existingReadings = await _context.Meterreadings
                .Where(m => meterIds.Contains(m.Meterid))
                .ToListAsync();

            var finYears = await _context.FinancialYears.ToListAsync();
            var finYearDetails = await _context.FinancialYearDetails.ToListAsync();

            // Prepare new readings + consumer updates
            var newReadings = new List<Meterreading>();
            var updatedConsumers = new List<Consumer>();

            foreach (var obj in meterReadings)
            {
                var meterId = obj.MSN;
                var rtc = DateTime.SpecifyKind(obj.RTC, DateTimeKind.Utc);
                int month = rtc.Month, year = rtc.Year;

                var conDtls = consumers.GetValueOrDefault(meterId);
                if (conDtls == null) continue;

                var existingReading = existingReadings
                    .FirstOrDefault(m => m.Meterid == meterId && m.Meterreadingmonth == month && m.Meterreadingyear == year);

                var prevReading = existingReadings
                    .FirstOrDefault(m => m.Meterid == meterId && m.Meterreadingmonth == month - 1 && m.Meterreadingyear == year);

                decimal? pastReading = existingReading?.Meterpastreading ??
                                        prevReading?.Metercurrreading ??
                                        conDtls.Initialmeterunits;

                DateTime? pastReadingDate = existingReading?.Meterpastreadingdate ??
                                            prevReading?.Metercurrentreadingddate;

                int finYearId = finYears.FirstOrDefault(f => f.Finyearname == year.ToString())?.Id ?? 0;
                int finYearDetailId = finYearDetails.FirstOrDefault(f => f.Finyearid == finYearId && f.Monthno == month)?.Id ?? 0;
                if (finYearDetailId > 0 && finyearDetailIdsSet.Add(finYearDetailId))
                {
                    finyearDetailIds.Add(finYearDetailId);
                }

                var newReading = new Meterreading
                {
                    Meterid = meterId ?? string.Empty,
                    Meterreadingmonth = month,
                    Meterreadingyear = year,
                    Finyearid = finYearId,
                    Finyeardetailid = finYearDetailId,
                    Meterpastreading = pastReading,
                    Metercurrreading = obj.TotalVB,
                    Meterconsumeunits = obj.TotalVB - pastReading,
                    Meterpastreadingdate = pastReadingDate,
                    Metercurrentreadingddate = rtc,
                    Meterreadingprocessdate = rtc,
                    Minthresholdlimit = pastReading,
                    Maxthresholdlimit = 99999,
                    cf = 1.15M,
                    Createdby = _signedInUserService.CurrentUserName(), // replace with signedInUser
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    Status = MeterReadingStatus.OK.ToString(),
                    Validationstatus = 0,
                    Servicetype = _signedInUserService.CurrentUtilityName().ToUpper(),
                    ReadingObservation = obj.ReadingObservation,
                    MDMId = obj.MDMId
                };

                if (existingReading != null &&
                    (existingReading.Validationstatus == 0 || existingReading.Validationstatus == (int)MeterValidationTypeEnum.Warning))
                {
                    newReading.Meterreadingid = existingReading.Meterreadingid;
                }

                newReadings.Add(newReading);

                // update consumer
                conDtls.Initialmeterunits = obj.TotalVB;
                conDtls.IsActive = true;
                updatedConsumers.Add(conDtls);
                totalInserted = totalInserted + 1;
                //}
                //else
                //{
                //    _logger.LogError("Total VB less than previous reading for MSN {MSN}", obj?.MSN);
                //}
            }

            // BULK INSERT / UPDATE (fast)
            await _context.BulkInsertOrUpdateAsync(newReadings, new BulkConfig { BatchSize = batchSize });
            await _context.BulkUpdateAsync(updatedConsumers, new BulkConfig { BatchSize = batchSize });

            messageBuilder.AppendLine($"Successfully processed {newReadings.Count} readings.");
            fileDetail.Messages = messageBuilder.ToString();

            // Update the file detail record in DB
            //fileDetail.Ispicked = true;
            fileDetail.Isparsed = true;
            fileDetail.Parsestatus = Parsestatus.Success.ToString();
            fileDetail.TotalInserted = totalInserted;
            fileDetail.Messages = messageBuilder.ToString();

            _context.Update(fileDetail);
            await _context.SaveChangesAsync();


            _ = Task.Run(async () =>
            {
                using var scope = _serviceProvider.CreateScope();
                var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                await financialYearService.UpdateFinyearMonthStatus(false, finyearDetailIds, null);
            });
            return (true, _localizer["FileUpload"]);
        }

        public async Task<ApiResponse<long>> SaveManualMeterReading(ManualMeterReadingGASViewModel manualMeterReadingGasViewModel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            var monthInfo = _context.FinancialYears.Where(c => c.Id == manualMeterReadingGasViewModel.Finyearid).FirstOrDefault();

            //Check meter reading for the month is already saved or not
            bool IsMeterReadingExist = _context.Meterreadings
                                         .Count(mr => mr.Meterid == manualMeterReadingGasViewModel.Meterid
                                          && mr.Finyearid == manualMeterReadingGasViewModel.Finyearid
                                          && mr.Finyeardetailid == manualMeterReadingGasViewModel.Finyeardetailid
                                         && mr.IsActive == true && mr.IsDeleted == false) > 0;

            Meterreading meterReading = new();
            // check meter reading id exist or not
            if (!IsMeterReadingExist)
            {
                //Check meter reading greater than past reading
                if (manualMeterReadingGasViewModel.Metercurrreading < manualMeterReadingGasViewModel.Meterpastreading)
                {
                    return ApiResponse<long>.ErrorResponse("Meter reading can not be less than previous month");
                }
                //Check previous month reading
                Meterreading? prvMonthMeterRead = await _meterReadingRepository.GetLatestMeterReadingByMeterId(manualMeterReadingGasViewModel.Meterid);
                //Check if count of previous month reading > 0
                bool isMeterReadPrv = prvMonthMeterRead != null;

                var consumerContract = await (from con in _context.Consumers
                                              join cwm in _context.ConsumerWiseMeters on con.Consumerid equals cwm.ConsumerId
                                              join ctcompst in _context.Consumertariffcategorysupplytypes on con.Consumerid equals ctcompst.Consumerid
                                              join cs in _context.ConsumerSupplyInfos on con.Consumerid equals cs.ConsumerId
                                              join t in _context.Tariffcategories on ctcompst.Tariffcategoryid equals t.TariffCategoryId
                                              where con.Meterid == manualMeterReadingGasViewModel.Meterid
                                              select new { ContractDemand = cwm.Sanctionload, LoadFactor = t.LoadFactorPercentage, ServiceStartDate = cs.ServiceStartDate }
                                              ).FirstOrDefaultAsync();

                meterReading.Meterreadingid = manualMeterReadingGasViewModel.Meterreadingid;
                meterReading.Meterid = manualMeterReadingGasViewModel.Meterid;
                meterReading.Meterreadingmonth = monthInfo.Startdate.Month;
                meterReading.Meterreadingyear = monthInfo.Startdate.Year;
                meterReading.cf = manualMeterReadingGasViewModel.mf ?? 0;

                if (manualMeterReadingGasViewModel.Status == "HLK")
                {
                    if (isMeterReadPrv)
                    {
                        meterReading.Meterpastreading = manualMeterReadingGasViewModel.Meterpastreading ?? 0;
                        meterReading.Metercurrreading = manualMeterReadingGasViewModel.Meterpastreading ?? 0;
                        meterReading.Meterconsumeunits = manualMeterReadingGasViewModel.Meterconsumeunits ?? 0;
                    }
                    else
                    {
                        var lfConsumption = consumerContract.ContractDemand * 24 * 30 * (consumerContract.LoadFactor / 100);
                        meterReading.Meterpastreading = manualMeterReadingGasViewModel.Meterpastreading ?? 0;
                        meterReading.Metercurrreading = lfConsumption ?? 0;
                        meterReading.Meterconsumeunits = lfConsumption ?? 0;
                    }
                }

                else if (manualMeterReadingGasViewModel.Status == "Defective")
                {
                    // Consider last three ok bill month's average consumption
                    var prv3MonthsMeterConsumtion = _context.Meterreadings
                       .Where(m => m.Meterid == manualMeterReadingGasViewModel.Meterid && m.Status == "OK").OrderByDescending(m => m.Meterreadingmonth).AsNoTracking()
                                   .Select(s => s.Meterconsumeunits).Take(3).Sum();
                    var prv3MonthsAvgMeterConsumtion = prv3MonthsMeterConsumtion / 3;
                    meterReading.Meterpastreading = prv3MonthsAvgMeterConsumtion ?? 0;
                    meterReading.Metercurrreading = prv3MonthsAvgMeterConsumtion ?? 0;
                    meterReading.Meterconsumeunits = prv3MonthsAvgMeterConsumtion ?? 0;
                }
                else
                {
                    // Ok reading
                    meterReading.Meterpastreading = manualMeterReadingGasViewModel.Meterpastreading ?? 0;
                    meterReading.Metercurrreading = manualMeterReadingGasViewModel.Metercurrreading ?? 0;
                    meterReading.Meterconsumeunits = (manualMeterReadingGasViewModel.Metercurrreading ?? 0) - (manualMeterReadingGasViewModel.Meterpastreading ?? 0);
                }

                if (isMeterReadPrv)
                {
                    var _finyear = await _context.FinancialYearDetails.Where(f => f.Id == manualMeterReadingGasViewModel.Finyeardetailid).FirstOrDefaultAsync();
                    meterReading.Meterpastreadingdate = prvMonthMeterRead!.Metercurrentreadingddate;
                }
                else
                {
                    var meter = await _context.Meters.Where(x => x.Meterid == manualMeterReadingGasViewModel.Meterid).AsNoTracking().FirstOrDefaultAsync();
                    meterReading.Meterpastreadingdate = consumerContract.ServiceStartDate;
                }
                meterReading.Metercurrentreadingddate = manualMeterReadingGasViewModel.Metercurrentreadingddate ?? null;
                meterReading.Meterreadingprocessdate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                meterReading.Meterphasetype = manualMeterReadingGasViewModel?.Meterphasetype ?? 0;
                meterReading.Status = manualMeterReadingGasViewModel.Status ?? null;
                meterReading.Reliabilityindex = manualMeterReadingGasViewModel.Reliabilityindex;
                meterReading.Avgmeterreading = manualMeterReadingGasViewModel?.Avgmeterreading ?? 0;
                meterReading.Validationstatus = manualMeterReadingGasViewModel?.Validationstatus ?? 0;
                meterReading.ValidationMessage = manualMeterReadingGasViewModel.ValidationMessage;
                meterReading.IsAccept = manualMeterReadingGasViewModel?.IsAccept ?? false;
                meterReading.IsModification = manualMeterReadingGasViewModel.IsModification ?? false;
                meterReading.IsAssessment = manualMeterReadingGasViewModel?.IsAssessment ?? false;
                meterReading.ValidationDate = manualMeterReadingGasViewModel.ValidationDate;
                meterReading.cf = manualMeterReadingGasViewModel.mf ?? 0;
                meterReading.Servicetype = _signedInUserService.CurrentUtilityName().ToUpper();
                meterReading.Minthresholdlimit = manualMeterReadingGasViewModel.Minthresholdlimit;
                meterReading.Maxthresholdlimit = manualMeterReadingGasViewModel.Maxthresholdlimit;
                meterReading.Finyeardetailid = manualMeterReadingGasViewModel.Finyeardetailid;
                meterReading.Finyearid = manualMeterReadingGasViewModel.Finyearid;
                meterReading.Createdby = _signedInUserService.CurrentUserName();
                meterReading.Updatedby = _signedInUserService.CurrentUserName();
                meterReading.IsActive = true;
                meterReading.IsDeleted = false;
                meterReading.ReadingObservation = manualMeterReadingGasViewModel.ReadingObservation;
                meterReading.IsManualEntry = true;
                meterReading.Remarks = manualMeterReadingGasViewModel.Remarks;
                _meterReadingRepository.Add(meterReading);

                await _meterReadingRepository.Save();

                _ = Task.Run(async () =>
                {
                    using var scope = _serviceProvider.CreateScope();
                    var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                    await financialYearService.UpdateFinyearMonthStatus(false, new List<int> { (int)manualMeterReadingGasViewModel.Finyeardetailid }, null);
                });
                #region Consumer Table update


                var parsrDtls = _context.Consumers.Where(mdp => mdp.Meterid == manualMeterReadingGasViewModel.Meterid).FirstOrDefault();

                //update ispicked flag, parserstatus;
                _context.Entry(parsrDtls).State = EntityState.Modified;
                _context.Entry(parsrDtls).Property(x => x.Consumerid).IsModified = false;
                parsrDtls.Initialmeterunits = manualMeterReadingGasViewModel.Metercurrreading ?? 0;
                //update consumer table
                _context.SaveChanges();
                #endregion

                return ApiResponse<long>.SuccessResponse(manualMeterReadingGasViewModel.Meterreadingid, string.Format(_localizer["SavedSuccessFormat"], FileCategory.MeterReading.ToString()));

            }
            else
            {
                return ApiResponse<long>.SuccessResponse(0, _localizer["MtrReadingMonthExist"]);
            }


        }

        public async Task<MeterReadingDTO> GetManualMeterReding(bool isConsumer, string searchNumber, int finyearid, int finyeardetailid)
        {
            string serviceType = _signedInUserService.CurrentUtilityName();
            return await _meterReadingRepository.GetManualMeterReding(isConsumer, searchNumber, finyearid, finyeardetailid, serviceType);
        }

        public async Task<TransTConsumptionMonthlyModelResult> SaveMeterReadingsAsync(List<TransTConsumptionMonthlyModel> data)
        {
            var resultSummary = new TransTConsumptionMonthlyModelResult();

            if (data == null || data.Count == 0)
            {
                _logger.LogWarning("SaveMeterReadingsAsync called with empty data.");
                resultSummary.Message = "Input data is empty";
                return resultSummary;
            }

            // Remove duplicates + chronological order
            data = data.DistinctBy(x => new { x.MSN, x.RTC })
                       .OrderBy(x => x.RTC)
                       .ToList();

            int batchSize = GetBatchSize();
            int threads = Math.Max(1, GetThreadsPerJob());
            var masterData = await LoadMasterDataAsync(); // load once

            int batchNumber = 0;

            foreach (var chunk in BatchHelper.Batch(data, batchSize))
            {
                batchNumber++;

                // --- Meter IDs for this batch
                var batchMeterIds = chunk
                    .Where(x => !string.IsNullOrWhiteSpace(x?.MSN))
                    .Select(x => x.MSN!.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (!batchMeterIds.Any())
                {
                    _logger.LogWarning("Batch {Batch} has no valid meter IDs.", batchNumber);
                    continue;
                }

                // Get consumer
                var consumersTask = await _meterReadingRepository.GetConsumersByMeterIdsAsync(batchMeterIds);
                var consumers = consumersTask?
                    .GroupBy(x => x.Meterid)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase)
                    ?? new Dictionary<string, Consumer>(StringComparer.OrdinalIgnoreCase);

                // --- Prepare meter-wise reading dates from chunk
                var meterReadingDates = chunk
                    .GroupBy(x => x.MSN!)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.RTC).ToList()
                    );

                // --- Get meter-wise readings: previous 2 + batch readings
                var meterWiseReadings = await _meterReadingRepository.GetMeterWiseReadingsAsync(meterReadingDates);

                var inserts = new ConcurrentBag<Meterreading>();
                var updates = new ConcurrentBag<Meterreading>();
                var failures = new ConcurrentBag<MeterReadingFailed>();

                var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = threads };

                // --- Process all records in the batch in parallel
                await Parallel.ForEachAsync(chunk, parallelOptions, async (record, _) =>
                {
                    try
                    {
                        // --- Use meterWiseReadings instead of loading per record
                        meterWiseReadings.TryGetValue(record.MSN!, out var existingReadings);

                        var meterReading = await ProcessSingleReadingAsync(
                            record,
                            masterData,
                            (Consumers: consumers, ExistingReadings: new Dictionary<string, List<Meterreading>> { { record.MSN!, existingReadings ?? new List<Meterreading>() } })
                        );

                        if (meterReading == null)
                            return;

                        if (meterReading.Meterreadingid > 0)
                            updates.Add(meterReading);
                        else
                            inserts.Add(meterReading);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Failed processing meter reading for MSN {MSN}",
                            record?.MSN);

                        failures.Add(
                            ProcessMeterReadingFailedInfo(
                                record!,
                                ex.Message,
                                batchNumber));
                    }
                });

                // --- Bulk insert/update
                if (inserts.Count > 0)
                    await _meterReadingRepository.BulkInsertAsync(inserts.ToList(), batchSize);

                if (updates.Count > 0)
                {
                    var bulkConfig = new BulkConfig
                    {
                        BatchSize = batchSize,
                        UpdateByProperties = new List<string> { "Meterid", "Metercurrentreadingddate" },
                        PropertiesToExclude = new List<string> { "Meterreadingid" }
                    };
                    await _meterReadingRepository.BulkUpdateAsync(updates.ToList(), bulkConfig);
                }

                if (failures.Count > 0)
                    await _meterReadingFailedRepository.BulkInsertAsync(failures.ToList(), batchSize);

                // --- Update summary
                resultSummary.TotalInserted += inserts.Count;
                resultSummary.TotalUpdated += updates.Count;
                resultSummary.TotalFailed += failures.Count;
                resultSummary.TotalProcessed += inserts.Count + updates.Count + failures.Count;
                if (failures.Count > 0)
                    resultSummary.Failures.AddRange(failures);

                _logger.LogInformation(
                    "Batch {Batch}: Inserted={Inserted}, Updated={Updated}, Failed={Failed}",
                    batchNumber,
                    inserts.Count,
                    updates.Count,
                    failures.Count);
            }

            resultSummary.Message = resultSummary.IsSuccess
                ? "Meter readings saved successfully"
                : "Meter readings saved with partial failures";

            return resultSummary;
        }

        private int GetBatchSize()
        {
            return int.TryParse(_configuration["Settings:BatchDataLimit"], out var parsedBatch)
                ? Math.Max(parsedBatch, 100)
                : 1000;
        }

        private async Task<(Dictionary<string, int> FinancialYears, Dictionary<(int, int), int> FinancialYearDetails)> LoadMasterDataAsync()
        {
            var fyTask = await _meterReadingRepository.GetAllFinancialYearsAsync();
            var fyDetailsTask = await _meterReadingRepository.GetAllFinancialYearDetailsAsync();

            var financialYears = fyTask?
                .ToDictionary(x => x.Finyearname, x => x.Id, StringComparer.OrdinalIgnoreCase)
                ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            var financialYearDetails = fyDetailsTask?
                .ToDictionary(x => (x.Finyearid, x.Monthno), x => x.Id)
                ?? new Dictionary<(int, int), int>();

            return (financialYears, financialYearDetails);
        }

        private async Task<Meterreading?> ProcessSingleReadingAsync(TransTConsumptionMonthlyModel record,
                         (Dictionary<string, int> FinancialYears, Dictionary<(int, int), int> FinancialYearDetails) masterData,
                         (Dictionary<string, Consumer> Consumers, Dictionary<string, List<Meterreading>> ExistingReadings) meterData)
        {
            // ───────────────────────────────
            // 1️⃣ Guard clauses (fail fast)
            // ───────────────────────────────
            if (record is null || string.IsNullOrWhiteSpace(record.MSN))
                return null;

            Consumer? consumer = null;
            if (meterData.Consumers != null)
                meterData.Consumers.TryGetValue(record.MSN, out consumer);

            var rtc = DateTime.SpecifyKind(record.RTC, DateTimeKind.Utc);
            int month = rtc.Month;
            int year = rtc.Year;

            // ───────────────────────────────
            // 2️⃣ Financial year validation
            // ───────────────────────────────
            if (!masterData.FinancialYears.TryGetValue(year.ToString(), out int fyId))
                return null;

            if (!masterData.FinancialYearDetails.TryGetValue((fyId, month), out int fyDetailId))
                return null;

            // ───────────────────────────────
            // 3️⃣ Get meter history safely
            // ───────────────────────────────
            meterData.ExistingReadings.TryGetValue(record.MSN, out var history);

            var orderedHistory = history?
                .OrderBy(h => h.Metercurrentreadingddate)
                .ToList()
                ?? new List<Meterreading>();

            Meterreading? currentReading = null;
            Meterreading? previousReading = null;

            if (orderedHistory.Count > 0)
            {
                // Exact month/year match
                currentReading = orderedHistory.FirstOrDefault(h =>
                    h.Meterreadingmonth == month &&
                    h.Meterreadingyear == year &&
                    h.Meterid == record.MSN);

                // Latest reading before current RTC
                previousReading = orderedHistory
                    .Where(h => h.Metercurrentreadingddate < rtc)
                    .OrderByDescending(h => h.Metercurrentreadingddate)
                    .FirstOrDefault();
            }

            // ───────────────────────────────
            // 4️⃣ Resolve past reading
            // ───────────────────────────────
            decimal? pastReading =
                currentReading?.Meterpastreading
                ?? previousReading?.Metercurrreading;

            DateTime? pastReadingDate =
                currentReading?.Meterpastreadingdate
                ?? previousReading?.Metercurrentreadingddate;

            // ───────────────────────────────
            // 5️⃣ Meter installation fallback
            // ───────────────────────────────
            bool isFirstBilling = !orderedHistory.Any() && pastReadingDate == null;

            if (isFirstBilling && consumer?.Consumerid > 0)
            {
                var consumerSupplyInfo = await _consumerSupplyInfoRepository
                    .GetByConsumerId(consumer.Consumerid);

                pastReadingDate = consumerSupplyInfo?.ServiceStartDate;

                pastReading = consumer.Initialmeterunits ?? 0M;
            }

            // ───────────────────────────────
            // 6️⃣ Calculate consumption safely
            // ───────────────────────────────
            decimal totalVB = Math.Max(0, record.TotalVB);
            decimal consumeUnits = Math.Max(0, totalVB - (pastReading ?? 0m));
            var now = DateTime.UtcNow;

            // ───────────────────────────────
            // 7️⃣ Build entity (idempotent)
            // ───────────────────────────────
            var entity = new Meterreading
            {
                Meterreadingid = currentReading?.Meterreadingid ?? 0, // update vs insert
                Meterid = record.MSN,

                Meterreadingmonth = month,
                Meterreadingyear = year,
                Finyearid = fyId,
                Finyeardetailid = fyDetailId,

                Meterpastreading = pastReading,
                Metercurrreading = totalVB,
                Meterconsumeunits = consumeUnits,

                Meterpastreadingdate = pastReadingDate,
                Metercurrentreadingddate = rtc,
                Meterreadingprocessdate = now,

                Minthresholdlimit = 0,
                Maxthresholdlimit = 99999,
                cf = 1.15M,

                Createdby = _signedInUserService.CurrentUserName(),
                CreatedOn = now,
                IsActive = true,

                Status = MeterReadingStatus.OK.ToString(),
                Validationstatus = 0,
                ValidationDate = now,

                IsAccept = false,
                IsModification = false,
                IsAssessment = false,
                Servicetype = ServiceType.GAS.ToString(),

                MDMId = record.MDMId
            };

            return entity;
        }

        private int GetThreadsPerJob(int concurrentJobs = 50, double targetCpu = 0.7)
        {
            var totalCores = Environment.ProcessorCount;
            return Math.Max(1, (int)((totalCores * targetCpu) / concurrentJobs));
        }

        private MeterReadingFailed ProcessMeterReadingFailedInfo(TransTConsumptionMonthlyModel record, string errorMessage, int? batchNumber = null)
        {
            return new MeterReadingFailed
            {
                MSN = record.MSN,
                ErrorMessage = errorMessage,
                PayloadJson = Newtonsoft.Json.JsonConvert.SerializeObject(record),
                JobName = "SaveMeterReadingsAsync",
                IsProcessed = false,
                RetryCount = 0,
                CreatedOn = DateTime.UtcNow,
                Createdby = _signedInUserService.CurrentUserName(),
                BatchNumber = batchNumber
            };
        }
    }
}
