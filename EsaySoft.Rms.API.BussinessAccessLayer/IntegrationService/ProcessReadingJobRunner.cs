using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.BackgroundService;
using EsaySoft.Rms.API.Service.IService.Job;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Configuration;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.Helper;
using EsaySoft.Rms.API.Utilities.Templates;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;

namespace EsaySoft.Rms.API.Service.IntegrationService
{
    public class ProcessReadingJobRunner : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ProcessReadingJobRunner> _logger;
        private readonly IProcessReadingService _queue;
        private readonly IConfiguration _configuration;
        private readonly IOptions<LocalStorageOptions> _localStorageOptions;

        private readonly string _baseFileStoragePath;

        public ProcessReadingJobRunner(ILogger<ProcessReadingJobRunner> logger, IServiceScopeFactory scopeFactory,
            IProcessReadingService queue, IConfiguration configuration, IOptions<LocalStorageOptions> localStorageOptions)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _queue = queue;
            _configuration = configuration;
            _localStorageOptions = localStorageOptions;
        }
        public async Task RunJobAsync(int jobId, string jobName)
        {
            if (!Enum.TryParse<JobName>(jobName, true, out var parsedJob))
                throw new ArgumentException($"Invalid job name: {jobName}");

            switch (parsedJob)
            {
                case JobName.GasBillGenerationJob:
                    await RunGasBillGenerationJob(jobId);
                    break;

                case JobName.GasBillGenerationBulkJob:
                    await RunGasBillGenerationBulkJob(jobId);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(jobName), $"Unhandled job: {jobName}");
            }
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("Background job processor started...");
            while (!stoppingToken.IsCancellationRequested)
            {
                var job = await _queue.DequeueAsync(stoppingToken);
                if (job is null) continue;

                await RunJobAsync(job.JobId, job.JobName);
            }
        }

        #region Main Job Processors
        public async Task RunGasBillGenerationBulkJob(int jobId)
        {
            ScheduleJobViewModel job = null;

            try
            {
                // Initialize job state safely
                var (param, loadedJob) = await InitializeJob(jobId);
                job = loadedJob;

                using var scope = _scopeFactory.CreateScope();
                if (job != null)
                {
                    //Update Bill_date, Bill_due_date in billing_header table and update Bill_date in billing_arear_detail table when bill print
                    await UpdateBillingHeadersNArearBulk(param);
                    await ProcessGasBillJobAsync(param, job, scope);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FATAL ERROR: Job {jobId} crashed.", jobId);

                if (job != null)
                {
                    await MarkJobFailed(job, ex.Message);
                }
            }
        }
        public async Task RunGasBillGenerationJob(int jobId)
        {
            ScheduleJobViewModel job = null;

            try
            {
                var (param, loadedJob) = await InitializeJob(jobId);
                job = loadedJob;

                using var scope = _scopeFactory.CreateScope();
                if (job != null)
                {
                    //Update Bill_date, Bill_due_date in billing_header table and update Bill_date in billing_arear_detail table when bill print
                    await UpdateBillingHeadersNArearBulk(param);
                    await ProcessGasBillIndividualJobAsync(param, job, scope);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FATAL ERROR: Individual Job {jobId} crashed", jobId);

                if (job != null)
                    await MarkJobFailed(job, ex.Message);
            }
        }

        #endregion

        #region Helper Methods
        private async Task MarkJobFailed(ScheduleJobViewModel job, string error)
        {
            using var scope = _scopeFactory.CreateScope();
            var scheduleJobService = scope.ServiceProvider.GetRequiredService<IScheduleJobService>();

            job.Status = JobStatus.Failed.ToString();
            job.ErrorMessage = error;
            job.CompletedOn = DateTime.UtcNow;
            job.IsActive = false;

            await scheduleJobService.UpdateSchedulerJob(job);
        }
        private async Task MarkJobSuccess(ScheduleJobViewModel job, string filePath, int processed, int? failed = default(int))
        {
            using var scope = _scopeFactory.CreateScope();
            var scheduleJobService = scope.ServiceProvider
                .GetRequiredService<IScheduleJobService>();

            job.Status = JobStatus.Completed.ToString();
            if (failed.HasValue && failed.Value > 0)
                job.Status = JobStatus.CompletedWithErrors.ToString();

            job.OutputPath = filePath;
            job.ProcessedItems = processed;
            job.FailedItems = failed;
            job.CompletedOn = DateTime.UtcNow;
            job.IsActive = false;

            await scheduleJobService.UpdateSchedulerJob(job);
        }

        private async Task ProcessGasBillJobAsync(
            BillJobParameters param,
            ScheduleJobViewModel job,
            IServiceScope scope)
        {
            var pdfService = scope.ServiceProvider.GetRequiredService<IPdfGeneratorService>();
            var scheduleJobService = scope.ServiceProvider.GetRequiredService<IScheduleJobService>();
            var billingHeaderRepo = scope.ServiceProvider.GetRequiredService<IBillingHeaderRepository>();

            int threads = GetThreadsPerJob();
            int processed = 0;
            int failed = 0;

            int companyId = int.TryParse(_configuration["CompanySettings:CompanyId"], out var cId) ? cId : 1;
            int batchSize = int.TryParse(_configuration["Settings:BatchMeterBillLimit"], out var bs) ? bs : 1000;
            int maxRecordsPerPdf = int.TryParse(_configuration["Settings:MaxMeterBillPerPdf"], out var mrp) ? mrp : 50_000;

            var companyInfo = await GetCompanySettings(companyId);
            var billingModels = await PrepareBillingModels(param, companyInfo);

            if (!billingModels.Any())
                throw new InvalidOperationException("No billing headers found.");

            job.TotalItems = billingModels.Count;
            await scheduleJobService.UpdateSchedulerJob(job);

            // 📁 RELATIVE ROOT (stored in DB)
            var (physicalFolderPath, relativeFolderPath, finYearCode, billingGroup) = await BuildBillingFolderPathAsync(param);

            var outputRelativePaths = new List<string>();
            int fileIndex = 1;

            // Cache date string for the whole job
            var jobDate = DateTime.UtcNow.ToString("yyyyMMdd");

            foreach (var pdfChunk in BatchHelper.Batch(billingModels, maxRecordsPerPdf))
            {
                using var mergedPdf = new PdfDocument();
                var allUpdates = new ConcurrentBag<BillingHeaderViewModelv3>();

                foreach (var batch in BatchHelper.Batch(pdfChunk, batchSize))
                {
                    var tempPdfs = new ConcurrentBag<byte[]>();

                    await Parallel.ForEachAsync(
                        batch,
                        new ParallelOptions { MaxDegreeOfParallelism = threads },
                        async (model, _) =>
                        {
                            try
                            {
                                var pdfBytes = GenerateBillPdf(model, param, pdfService);
                                if (pdfBytes?.Length > 0)
                                    tempPdfs.Add(pdfBytes);

                                if (model?.BillingHeader?.BillingHeaderId > 0)
                                {
                                    allUpdates.Add(new BillingHeaderViewModelv3
                                    {
                                        BillingHeaderId = model.BillingHeader.BillingHeaderId,
                                        BulkPrintDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)
                                    });
                                }

                                var count = Interlocked.Increment(ref processed);
                                if (count % 500 == 0)
                                {
                                    job.ProcessedItems = count;
                                    job.FailedItems = failed;
                                    await scheduleJobService.UpdateSchedulerJob(job);
                                }
                            }
                            catch (Exception ex)
                            {
                                Interlocked.Increment(ref failed);
                                _logger.LogError(
                                    ex,
                                    "PDF generation failed. ConsumerId={ConsumerId}",
                                    model?.BillingHeader?.ConsumerId);
                            }
                        });

                    MergeBatchIntoFinalPdf(tempPdfs, mergedPdf);
                }

                // 📄 File naming
                var fileName = $"MeterBills_{billingGroup.Billinggroupshortdesc}_{finYearCode}_{jobDate}_{fileIndex}.pdf"
                                  .SanitizePathSegment();

                string physicalFullPath = Path.Combine(physicalFolderPath, fileName);
                string relativeFullPath = Path.Combine(relativeFolderPath, fileName);
                // 🔐 ATOMIC SAVE
                await SavePdfAtomicallyAsync(pdfService, mergedPdf, physicalFullPath);

                // ✅ DB UPDATE ONLY AFTER FILE SUCCESS
                if (allUpdates.Any())
                    await billingHeaderRepo.UpdateBillingHeadersBulk(allUpdates.ToList());

                outputRelativePaths.Add(relativeFullPath);
                fileIndex++;
            }

            await MarkJobSuccess(job,
                string.Join(",", outputRelativePaths), // ✅ RELATIVE PATHS ONLY
                processed,
                failed);
        }
        private static async Task SavePdfAtomicallyAsync(IPdfGeneratorService pdfService, PdfDocument document, string finalPath)
        {
            var tempPath = finalPath + ".tmp";

            if (File.Exists(tempPath))
                File.Delete(tempPath);

            pdfService.SavePdfDocument(document, tempPath);

            if (File.Exists(finalPath))
                File.Delete(finalPath);

            File.Move(tempPath, finalPath);
        }

        private byte[] GenerateBillPdf(BillingModel model, BillJobParameters param, IPdfGeneratorService pdfService)
        {
            var doc = pdfService.DrawPdf(model, PdfTemplate.RenderGasBillTemplate, param.ContentRootPath!);

            using var ms = pdfService.GetPdfDocumentIntoMemoryStream(doc);
            return ms.ToArray();
        }
        private void MergeBatchIntoFinalPdf(ConcurrentBag<byte[]> tempPdfs, PdfDocument mergedPdf)
        {
            foreach (var pdfBytes in tempPdfs)
            {
                try
                {
                    using var ms = new MemoryStream(pdfBytes);
                    using var input = PdfReader.Open(ms, PdfDocumentOpenMode.Import);

                    for (int i = 0; i < input.PageCount; i++)
                        mergedPdf.AddPage(input.Pages[i]);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to merge PDF. Skipping corrupted file.");
                }
            }
        }
        private async Task<(BillJobParameters param, ScheduleJobViewModel job)> InitializeJob(int jobId)
        {
            using var scope = _scopeFactory.CreateScope();
            var jobService = scope.ServiceProvider.GetRequiredService<IScheduleJobService>();

            var job = await jobService.GetJobStatusV2(jobId);
            if (job != null)
            {
                job.Status = JobStatus.Running.ToString();
                job.StartedOn = DateTime.UtcNow;
                await jobService.UpdateSchedulerJob(job);
            }

            var param = JsonSerializer.Deserialize<BillJobParameters>(job.ParametersJson ?? "")
                ?? throw new InvalidOperationException("Invalid job parameters JSON.");

            return (param, job);
        }

        private async Task ProcessGasBillIndividualJobAsync(BillJobParameters param, ScheduleJobViewModel job, IServiceScope scope)
        {
            var pdfService = scope.ServiceProvider.GetRequiredService<IPdfGeneratorService>();
            var jobService = scope.ServiceProvider.GetRequiredService<IScheduleJobService>();
            var billingHeaderRepo = scope.ServiceProvider.GetRequiredService<IBillingHeaderRepository>();

            int threads = GetThreadsPerJob();
            int processed = 0;
            int failedItems = 0;

            int companyId = int.TryParse(_configuration["CompanySettings:CompanyId"], out var cId) ? cId : 1;
            int batchSize = int.TryParse(_configuration["Settings:BatchMeterBillLimit"], out var bs) ? bs : 1000;

            var companyInfo = await GetCompanySettings(companyId);
            var billingModels = await PrepareBillingModels(param, companyInfo);

            if (!billingModels.Any())
                throw new Exception("No billing headers found.");

            job.TotalItems = billingModels.Count;
            await jobService.UpdateSchedulerJob(job);

            var (physicalFolderPath, relativeFolderPath, _, _) = await BuildBillingFolderPathAsync(param);

            // Cache date string for the whole job
            var jobDate = DateTime.UtcNow.ToString("yyyyMMdd");

            foreach (var batch in BatchHelper.Batch(billingModels, batchSize))
            {
                var billingUpdates = new ConcurrentBag<BillingHeaderViewModelv3>();

                await Parallel.ForEachAsync(batch, new ParallelOptions { MaxDegreeOfParallelism = threads },
                    async (model, ct) =>
                    {
                        try
                        {
                            // Thread-safe PDF generation is assumed
                            var doc = pdfService.DrawPdf(model, PdfTemplate.RenderGasBillTemplate, param.ContentRootPath!);

                            // Build consumer folder
                            var (physicalConsumerFolder, relativeConsumerFolder) =
                                BuildConsumerFolder(physicalFolderPath, relativeFolderPath, model.BillingHeader!);

                            // Unique filename using BillingHeaderId
                            var billNo = (model.BillingHeader!.BillNo.ToString()).SanitizePathSegment();
                            var meterNo = (model.ConsumerMeterInfo?.MeterNo ?? "Unknown").SanitizePathSegment();
                            var consumerNo = (model.BillingHeader?.ConsumerNo ?? Convert.ToString(model.BillingHeader?.ConsumerId) ?? "Unknown").SanitizePathSegment();
                            string fileName = $"MeterBill_{billNo}_{consumerNo}_{meterNo}_{jobDate}.pdf"
                                                  .SanitizePathSegment();

                            string physicalFullPath = Path.Combine(physicalConsumerFolder, fileName);
                            string relativeFullPath = Path.Combine(relativeConsumerFolder, fileName);

                            if (pdfService.SavePdfDocument(doc, physicalFullPath))
                            {
                                billingUpdates.Add(new BillingHeaderViewModelv3
                                {
                                    BillingHeaderId = model.BillingHeader.BillingHeaderId,
                                    ReceiptFilePath = relativeFullPath,
                                    ReceiptFileName = fileName,
                                    IndividualPrintDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)
                                });
                            }

                            var count = Interlocked.Increment(ref processed);
                            if (count % 500 == 0)
                            {
                                job.ProcessedItems = count;
                                await jobService.UpdateSchedulerJob(job);
                            }
                        }
                        catch (Exception ex)
                        {
                            Interlocked.Increment(ref failedItems);
                            _logger.LogError(ex, "Individual PDF generation failed for Consumer {consumerId}",
                                model.BillingHeader?.ConsumerId);
                        }
                    });

                if (!billingUpdates.IsEmpty)
                    await billingHeaderRepo.UpdateBillingHeadersBulk(billingUpdates.ToList());
            }

            await MarkJobSuccess(job, param.FileStoragePath!, processed, failedItems);
        }

        private (string basePhysicalFolder, string baseRelativeFolder) BuildConsumerFolder(string basePhysicalFolder, string baseRelativeFolder, BillingHeaderViewModelv2 header)
        {
            var consumerNo = header.ConsumerNo ?? header.ConsumerId.ToString();

            // sanitize folder name
            consumerNo = consumerNo.SanitizePathSegment();

            // combine path
            basePhysicalFolder = Path.Combine(basePhysicalFolder, consumerNo);

            // safe create (no race condition)
            Directory.CreateDirectory(basePhysicalFolder);

            baseRelativeFolder = Path.Combine(baseRelativeFolder, consumerNo);

            return (basePhysicalFolder, baseRelativeFolder);
        }

        private async Task<CompanyViewModel> GetCompanySettings(int companyId)
        {
            using var scope = _scopeFactory.CreateScope();
            var companyService = scope.ServiceProvider.GetRequiredService<ICompanyService>();
            return await companyService.GetCompany(companyId);
        }

        private async Task<List<BillingModel>> PrepareBillingModels(
            BillJobParameters param,
            CompanyViewModel companySetting
            )
        {
            using var scope = _scopeFactory.CreateScope();
            var billingHeaderRepo = scope.ServiceProvider.GetRequiredService<IBillingHeaderRepository>();
            var consumerBillRepo = scope.ServiceProvider.GetRequiredService<IConsumerBillRepository>();
            var consumerTariffCategorySupplyTypeRepo = scope.ServiceProvider.GetRequiredService<IConsumerTariffCategorySupplyTypeRepository>();

            var billGenReq = new BillGenerationRequestModel
            {
                BillGroupId = param.BillGroupId,
                FinYearId = param.FinYearId,
                FinYearDetailId = param.FinYearDetailId,
                AdminHierarchyId = param.AdminHierarchyId,
                JobType = param.JobType
            };

            var headers = await billingHeaderRepo.GetBillingHeadersDetailAsync(billGenReq);
            if (headers == null || headers.Count == 0)
                return new List<BillingModel>();

            var consumerIds = headers.Select(h => h.ConsumerId).Distinct().ToList();
            var headerIds = headers.Select(h => h.BillingHeaderId).Distinct().ToList();

            var billingDetails = await billingHeaderRepo.GetBillingDetailBulkAsync(headerIds);
            var meterReadings = await consumerBillRepo.GetConsumerMeterReadingsBulkAsync(consumerIds, param.FinYearDetailId, param.FinYearId);
            var dueAmounts = await consumerBillRepo.GetConsumerDueAmounts(headerIds);
            var tariffCategories = await consumerTariffCategorySupplyTypeRepo.GetConsumerTariffCategorySupplyTypeAsync(consumerIds);

            var models = new List<BillingModel>();

            foreach (var header in headers)
            {
                billingDetails.TryGetValue(header.BillingHeaderId, out var bd);
                meterReadings.TryGetValue(header.ConsumerId, out var mr);
                dueAmounts.TryGetValue(header.ConsumerId, out var da);
                tariffCategories.TryGetValue(header.ConsumerId, out var tc);

                header.BillingDetails = bd!;
                header.TotalEnergyCharge = bd?.Where(x => x.TariffComponentCategoryId == (int)ComponentCategoryEnum.Revenue)
                                              .Sum(x => x.TotalPrice ?? 0M) ?? 0M;

                var model = new BillingModel
                {
                    BillingHeader = header,
                    ConsumerMeterInfo = mr,
                    TariffCategorySupplyType = tc,
                    PaymentCollection = da,
                    CompanySetting = companySetting
                };
                models.Add(model);
            }

            return models;
        }

        private int GetThreadsPerJob(int concurrentJobs = 50, double targetCpu = 0.7)
        {
            var totalCores = Environment.ProcessorCount;
            return Math.Max(1, (int)((totalCores * targetCpu) / concurrentJobs));
        }

        private async Task<(string physicalFolderPath, string relativeFolderPath, string finYearCode, BillingGroupViewModel billingGroup)> BuildBillingFolderPathAsync(BillJobParameters param)
        {
            if (param == null)
                throw new ArgumentNullException(nameof(param));

            using var scope = _scopeFactory.CreateScope();

            var billingGroupService = scope.ServiceProvider.GetRequiredService<IBillingGroupService>();
            var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();

            // Load required data
            var billingGroup = await billingGroupService.GetBillingGroupById((int)param.BillGroupId)
                ?? throw new InvalidOperationException("Billing group not found.");

            var financialYear = await financialYearService.GetFinancialYearById(param.FinYearId)
                ?? throw new InvalidOperationException("Financial year not found.");

            var finYearMonth = financialYear.financialYearDetailVM?
                .FirstOrDefault(x => x.Id == param.FinYearDetailId)?
                .Monthname;

            if (string.IsNullOrWhiteSpace(finYearMonth))
                finYearMonth = DateTime.UtcNow.ToString("MMM", CultureInfo.InvariantCulture);

            // Fin year code (DB-safe)
            var finYearCode = $"{finYearMonth}_{financialYear.Finyearname}"
                .SanitizePathSegment();

            // Folder naming (RELATIVE ONLY)
            var folderName = $"MeterBills_{billingGroup.Billinggroupsyscode}_{billingGroup.Billinggroupid}_{finYearCode}"
                                 .SanitizePathSegment();

            var relativeFolderPath = Path.Combine(param.FileStoragePath!.Trim('/'), folderName);

            // Create physical directory safely
            var physicalPath = Path.Combine(_localStorageOptions.Value.Path, relativeFolderPath);
            Directory.CreateDirectory(physicalPath);

            return (physicalPath, relativeFolderPath, finYearCode, billingGroup);
        }

        private async Task<bool> UpdateBillingHeadersNArearBulk(BillJobParameters param)
        {
            using var scope = _scopeFactory.CreateScope();
            var billingHeaderRepo = scope.ServiceProvider.GetRequiredService<IBillingHeaderRepository>();

            var billGenReq = new BillGenerationRequestModel
            {
                BillGroupId = param.BillGroupId,
                FinYearId = param.FinYearId,
                FinYearDetailId = param.FinYearDetailId,
                AdminHierarchyId = param.AdminHierarchyId,
                JobType = param.JobType
            };

            var tariffs = await GetGroupedTariffDueDatesAsync(billGenReq);
            return await billingHeaderRepo.UpdateBillingHeadersNArearBulk(billGenReq, tariffs);
        }

        private async Task<List<(List<int> TariffCategoryIds, DateTime DueDate)>> GetGroupedTariffDueDatesAsync(
            BillGenerationRequestModel param,
            CancellationToken cancellationToken = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var _financialYearRepository = scope.ServiceProvider.GetRequiredService<IFinancialYearRepository>();
            var _billingEngineRepository = scope.ServiceProvider.GetRequiredService<IBillingEngineRepository>();

            if (param == null) throw new ArgumentNullException(nameof(param));

            var billDate = DateTime.UtcNow.Date;

            // 1️⃣ Load FinYear info
            var finYear = await _financialYearRepository
                .GetFinancialYearinfo(param.FinYearId, param.FinYearDetailId, cancellationToken);

            // 2️⃣ Load active tariff categories
            var tariffs = await _billingEngineRepository.GetAllTariffCategoriesAsync(cancellationToken);

            if (finYear == null || !tariffs.Any())
                return new List<(List<int>, DateTime)>();

            // 4️⃣ Calculate due date per tariff
            var tariffDueDates = tariffs.Select(t => new
            {
                t.Tariffcategoryid,
                DueDate = CalculateDueDate(t.DueDayBasis, t.DueDay, billDate, finYear.Startdate, finYear.Enddate)
            }).ToList();

            // 5️⃣ Group tariffs by identical due date
            var groupedByDueDate = tariffDueDates
                .GroupBy(t => t.DueDate)
                .Select(g => (TariffCategoryIds: g.Select(x => x.Tariffcategoryid).ToList(), DueDate: g.Key))
                .ToList();

            return groupedByDueDate;
        }

        private static DateTime CalculateDueDate(
            int dueDateBasis,
            int? dueDay,
            DateTime billDate,
            DateTime? finYearStart,
            DateTime? finYearEnd)
        {
            return dueDateBasis switch
            {
                (int)DueDateType.SAMMON => finYearEnd ?? billDate,
                (int)DueDateType.FIXDATE => finYearStart?.AddDays(dueDay ?? 0) ?? billDate,
                (int)DueDateType.RELDATE => billDate.AddDays(dueDay ?? 0),
                _ => billDate
            };
        }

        #endregion
    }
}