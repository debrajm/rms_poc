using CsvHelper;
using CsvHelper.Configuration;
using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.Helper;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ImportMeterService : IImportMeterService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImportService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly string _fileStoragePath;
        private readonly IUploadedFileDetailRepository _uploadedFileDetailRepository;
        private readonly ISignedInUserService _signedInUserService;
        protected readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IDumpMeterRepository _dumpMeterRepository;

        public ImportMeterService(IConfiguration configuration, ILogger<ImportService> logger, IStringLocalizer<SharedResource> localizer, IUploadedFileDetailRepository uploadedFileDetailRepository,
                             ISignedInUserService signedInUserService, IGeneticDataProcessService genericMethodUtility, IDumpMeterRepository dumpMeterRepository)
        {
            _configuration = configuration;
            _logger = logger;
            _localizer = localizer;
            // Read the file storage path from appSettings.json
            _fileStoragePath = configuration["FileStorage:Path"];
            _uploadedFileDetailRepository = uploadedFileDetailRepository;
            _signedInUserService = signedInUserService;
            _genericMethodUtility = genericMethodUtility;
            _dumpMeterRepository = dumpMeterRepository;
        }


        #region Meter Dump Data
        // Execute the process using background job
        public async Task<(bool Success, string Message)> ImportMeterMasterDataAsync()
        {
            //Get the absolute path from DB
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.MeterData.ToString();
            var fileDetail = await _uploadedFileDetailRepository.GetUploadedFileDetailByFileUtilityType(FileUtilityType);

            if (fileDetail == null)
            {
                _logger.LogError("Record(s) not found.");
                return (false, _localizer["NotFound"] ?? "Record(s) not found.");
            }
            //Get all msns 
            var meterList = await _dumpMeterRepository.GetMeterimportdumps();

            // Build absolute path (adjust base path according to your storage location)
            string normalizedPath = (fileDetail.FilePath ?? "").Replace("/", Path.DirectorySeparatorChar.ToString());
            string absolutePath = Path.Combine(_fileStoragePath, normalizedPath);
            _logger.LogInformation(normalizedPath);
            _logger.LogInformation(absolutePath);

            using var stream = new FileStream(absolutePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            stream.Close();

            var outputFileString = Encoding.UTF8.GetString(ms.ToArray());

            if (string.IsNullOrWhiteSpace(outputFileString))
            {
                _logger.LogError("csv file empty");
                return (false, string.Format(_localizer["FileEmpty"], "CSV"));
            }
            //------------------------------------------------------------------
            // Read CSV and insert batch-wise
            // Batch size: 5k or 10k
            int batchSize = Convert.ToInt32(_configuration["Settings:BatchDataLimit"] ?? "10000");
            long totalInserted = 0;
            int batchNumber = 0;
            var messageBuilder = new StringBuilder();

            var sw = System.Diagnostics.Stopwatch.StartNew();

            // Meterimportdump (POCO), mapping only the columns present.
            using var reader = new StreamReader(absolutePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                BadDataFound = null,
                IgnoreBlankLines = true,
                TrimOptions = TrimOptions.Trim,
                PrepareHeaderForMatch = args => args.Header.RemoveAllWhitespace()
            });

            // Read header again
            await csv.ReadAsync();
            csv.ReadHeader();

            var buffer = new List<Meterimportdump>(batchSize);
            var deleteList = new List<Meterimportdump>(batchSize);
            while (await csv.ReadAsync())
            {
                try
                {
                    string msn = ImportService.GetValid(csv.TryGetField("MSN", out string? m) ? m : string.Empty);

                    if (meterList.Where(o => o.Msn == msn && o.Isvalidate == true).ToList().Any())
                    {
                        //skip return
                    }
                    else
                    {
                        var iExist = meterList.Where(o => o.Msn == msn && o.Isvalidate == false).ToList();
                        // change field names to match with CSV header names and target column types. TryGetField to avoid crashes.
                        var objData = new Meterimportdump
                        {
                            Msn = msn,
                            Makeofmeter = ImportService.GetValid(csv.TryGetField("MeterMake", out string? m1) ? m1 : string.Empty),
                            Utilitytype = fileDetail.FileUtilityType,
                            Isvalidate = false,
                            Isapprove = false,
                            Isprocess = (int)ProcessFlowType.Upload,
                            IsActive = true,
                            CreatedOn = DateTime.UtcNow,
                            Communicationtype = ImportService.GetValid(csv.TryGetField("CommunicationType", out string? ct) ? ct : string.Empty),
                            MF = ImportService.ToDecimal(csv.TryGetField("MF", out string? mf) ? mf : string.Empty),
                            InitialReading = ImportService.ToDecimal(csv.TryGetField("InitialReading", out string? ir) ? ir : string.Empty),
                        };

                        if (iExist.Any())
                        {
                            objData.Id = iExist.FirstOrDefault().Id;
                        }
                        if ((utilityType.ToUpper() + FileCategory.MeterData.ToString()) == fileDetail.FileUtilityType) //for Gas
                        {
                            objData.Accuracyclass = ImportService.ToDecimal(csv.TryGetField("AccuracyClass", out string? ac) ? ac : string.Empty);
                            objData.Displaydigit = ImportService.ToLong(csv.TryGetField("DisplayDigit", out string? d) ? d : string.Empty);
                            objData.Protocol = ImportService.GetValid(csv.TryGetField("Protocol", out string? p) ? p : string.Empty);
                            objData.Volume = ImportService.GetValid(csv.TryGetField("Volume(DM3)", out string? v) ? v : string.Empty);
                            objData.Qmin = ImportService.GetValid(csv.TryGetField("Qmin(m3/h)", out string? qmn) ? qmn : string.Empty);
                            objData.Qt = ImportService.GetValid(csv.TryGetField("Qt(m3/h)", out string? qt) ? qt : string.Empty);
                            objData.Qmax = ImportService.GetValid(csv.TryGetField("Qmax(m3/h)", out string? qmx) ? qmx : string.Empty);
                            objData.Pmax = ImportService.GetValid(csv.TryGetField("Pmax(bar)", out string? pmx) ? pmx : string.Empty);
                        }
                        else if ((utilityType.ToUpper() + FileCategory.ConsumerData.ToString()) == fileDetail.FileUtilityType) //for Energy
                        {
                            objData.Phase = ImportService.GetValid(csv.TryGetField("Phase", out string? p) ? p : string.Empty);
                            objData.Type = ImportService.GetValid(csv.TryGetField("Type", out string? t) ? t : string.Empty);
                            objData.Accuracyclass = ImportService.ToDecimal(csv.TryGetField("AccuracyClass", out string? ac) ? ac : string.Empty);
                            objData.Displaydigit = ImportService.ToLong(csv.TryGetField("DisplayDigit", out string? dg) ? dg : string.Empty);
                            objData.Currentrating = ImportService.GetValid(csv.TryGetField("Currentrating", out string? c) ? c : string.Empty);
                            objData.Protocol = ImportService.GetValid(csv.TryGetField("Protocol", out string? pr) ? pr : string.Empty);
                            objData.Ib = ImportService.GetValid(csv.TryGetField("Ib", out string? i) ? i : string.Empty);
                            objData.Imax = ImportService.GetValid(csv.TryGetField("Imax", out string? imx) ? imx : string.Empty);
                        }

                        buffer.Add(objData);
                    }
                }
                catch (Exception exRow)
                {
                    _logger.LogError(exRow, "CSV row parse error - skipped");
                }

                if (buffer.Count >= batchSize)
                {
                    batchNumber++;
                    // Bulk insert the batch
                    await BulkInsertMeterBatchAsync(buffer);
                    totalInserted += buffer.Count;
                    messageBuilder.AppendLine($"Batch {batchNumber}: inserted {buffer.Count} records.Total so far: {totalInserted}");

                    // Update the file detail record in DB
                    fileDetail.TotalInserted = totalInserted;
                    fileDetail.Messages = messageBuilder.ToString();

                    _uploadedFileDetailRepository.Update(fileDetail);
                    await _uploadedFileDetailRepository.Save();

                    _logger.LogInformation("Batch {num} inserted {count} rows", batchNumber, buffer.Count);
                    buffer.Clear();
                }
            }

            // Insert remaining
            if (buffer.Count > 0)
            {
                batchNumber++;
                // Bulk insert the batch
                await BulkInsertMeterBatchAsync(buffer);
                totalInserted += buffer.Count;
                messageBuilder.AppendLine($"Final batch {batchNumber} inserted {buffer.Count} records.");

                // Update the file detail record in DB
                fileDetail.TotalInserted = totalInserted;
                fileDetail.Messages = messageBuilder.ToString();

                _uploadedFileDetailRepository.Update(fileDetail);
                await _uploadedFileDetailRepository.Save();

                _logger.LogInformation("Final batch {num} inserted {count} rows", batchNumber, buffer.Count);
                buffer.Clear();
            }

            sw.Stop();
            //messageBuilder.AppendLine($"Total inserted: {totalInserted}, Elapsed time: {sw.Elapsed}");
            messageBuilder.AppendLine($"Total inserted: {totalInserted}");
            messageBuilder.AppendLine($"Elapsed time: {sw.Elapsed}");
            // Update the file detail record in DB
            fileDetail.Success = true;
            fileDetail.TotalInserted = totalInserted;
            fileDetail.Messages = messageBuilder.ToString();

            _uploadedFileDetailRepository.Update(fileDetail);
            await _uploadedFileDetailRepository.Save();
            //------------------------------------------------------------------
            return (true, _localizer["FileUpload"]);
        }
        #endregion

        private async Task BulkInsertMeterBatchAsync(List<Meterimportdump> batch)
        {
            var existingItems = batch.Where(x => x.Id > 0).ToList(); // will be updated
            var newItems = batch.Where(x => x.Id == 0).ToList();     // will be inserted

            // Use EFCore.BulkExtensions for batch insert
            // Configure as needed for performance
            var bulkConfigInsert = new BulkConfig
            {
                PreserveInsertOrder = true,
                SetOutputIdentity = true,
                BatchSize = newItems.Count,
                UseTempDB = false,
            };
            var bulkConfigUpdate = new BulkConfig
            {
                UpdateByProperties = new List<string> { "Id" },
                SetOutputIdentity = true,
                BatchSize = existingItems.Count,
            };
            if (newItems.Count > 0)
                await _dumpMeterRepository.BulkInsertOrUpdateAsync(newItems, bulkConfigInsert);

            if (existingItems.Count > 0)
                await _dumpMeterRepository.BulkUpdateAsync(existingItems, bulkConfigUpdate);
        }
    }
}
