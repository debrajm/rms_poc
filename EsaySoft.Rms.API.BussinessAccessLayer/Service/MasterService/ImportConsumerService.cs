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
    public class ImportConsumerService : IImportConsumerService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImportService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly string _fileStoragePath;
        private readonly IUploadedFileDetailRepository _uploadedFileDetailRepository;
        private readonly ISignedInUserService _signedInUserService;
        protected readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IConsumerImportDumpRepository _consumerImportDumpRepository;

        public ImportConsumerService(IConfiguration configuration, ILogger<ImportService> logger, IStringLocalizer<SharedResource> localizer, IUploadedFileDetailRepository uploadedFileDetailRepository,
                             ISignedInUserService signedInUserService, IGeneticDataProcessService genericMethodUtility, IConsumerImportDumpRepository consumerImportDumpRepository)
        {
            _configuration = configuration;
            _logger = logger;
            _localizer = localizer;
            // Read the file storage path from appSettings.json
            _fileStoragePath = configuration["FileStorage:Path"];
            _uploadedFileDetailRepository = uploadedFileDetailRepository;
            _signedInUserService = signedInUserService;
            _genericMethodUtility = genericMethodUtility;
            _consumerImportDumpRepository = consumerImportDumpRepository;
        }

        #region Consumer Dump Data
        public async Task<(bool Success, string Message)> ImportConsumerMasterDataAsync()
        {
            //Get the absolute path from DB
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.ConsumerData.ToString();
            var fileDetail = await _uploadedFileDetailRepository.GetUploadedFileDetailByFileUtilityType(FileUtilityType);

            if (fileDetail == null)
            {
                _logger.LogError("Record(s) not found.");
                return (false, _localizer["NotFound"] ?? "Record(s) not found.");
            }
            //Get all consumers 
            var consumerList = await _consumerImportDumpRepository.GetConsumerImportDumps();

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

            var buffer = new List<ConsumerImportDump>(batchSize);
            //var fileHeaders = csv.HeaderRecord?.Select(h => h.RemoveAllWhitespace()).ToList() ?? new List<string>();
            while (await csv.ReadAsync())
            {
                try
                {
                    //int sequence = 1;
                    //var num= $"CON{sequence:D10}";
                    //string ConsumerCode = num;
                    string ConsumerCode = ImportService.GetValid(csv.TryGetField("ConsumerSequenceNo", out string? c) ? c : string.Empty);

                    if (consumerList.Where(o => o.ConsumerCode == ConsumerCode.Trim() && o.Isvalidate == true).ToList().Any())
                    {
                        //skip return
                    }
                    else
                    {
                        var iExist = consumerList.Where(o => o.ConsumerCode == ConsumerCode.Trim() && o.Isvalidate == false).ToList();

                        // change field names to match with CSV header names and target column types. TryGetField to avoid crashes.
                        var objData = new ConsumerImportDump
                        {
                            //ConsumerId = ConsumerId,
                            ConsumerCode = ImportService.GetValid(csv.TryGetField("ConsumerSequenceNo", out string? cc) ? cc : string.Empty),
                            LegacyConsumerCode = ImportService.GetValid(csv.TryGetField("LegacyConsumerCode", out string? lcc) ? lcc : string.Empty),
                            FirstName = ImportService.GetValid(csv.TryGetField("FirstName", out string? fn) ? fn : string.Empty),
                            LastName = ImportService.GetValid(csv.TryGetField("LastName", out string? ln) ? ln : string.Empty),
                            Salutation = ImportService.GetValid(csv.TryGetField("Salutation", out string? s) ? s : string.Empty),
                            ConsumerName = ImportService.GetValid(csv.TryGetField("ConsumerName", out string? cn) ? cn : string.Empty),
                            BillingAddressLine1 = ImportService.GetValid(csv.TryGetField("BillingAddressLine1", out string? al1) ? al1 : string.Empty),
                            BillingAddressLine2 = ImportService.GetValid(csv.TryGetField("BillingAddressLine2", out string? al2) ? al2 : string.Empty),
                            BillingLandmark = ImportService.GetValid(csv.TryGetField("BillingLandmark", out string? bl) ? bl : string.Empty),
                            BillingPostCode = ImportService.GetValid(csv.TryGetField("BillingPostCode", out string? pc) ? pc : string.Empty),
                            BillingTownVillage = ImportService.GetValid(csv.TryGetField("BillingTownVillage", out string? tv) ? tv : string.Empty),
                            BillingDistrict = ImportService.GetValid(csv.TryGetField("BillingDistrict", out string? bd) ? bd : string.Empty),
                            BillingStateRegion = ImportService.GetValid(csv.TryGetField("BillingStateRegion", out string? sr) ? sr : string.Empty),
                            BillingCountry = ImportService.GetValid(csv.TryGetField("BillingCountry", out string? bc) ? bc : string.Empty),
                            BillingAddress = ImportService.GetValid(csv.TryGetField("BillingAddress", out string? ba) ? ba : string.Empty),
                            MobileNumber = ImportService.GetValid(csv.TryGetField("MobileNumber", out string? m) ? m : string.Empty),
                            AlternateMobileNumber = ImportService.GetValid(csv.TryGetField("AlternateMobileNumber", out string? amn) ? amn : string.Empty),
                            LandlineNumber = ImportService.ToLong(ImportService.GetValid(csv.TryGetField("LandlineNumber", out string? lln) ? lln : string.Empty)) ?? 0,
                            EmailID = ImportService.GetValid(csv.TryGetField("EmailID", out string? e) ? e : string.Empty),
                            AlternateEmailID = ImportService.GetValid(csv.TryGetField("AlternateEmailID", out string? ae) ? ae : string.Empty),
                            ConsumerPriority = ImportService.GetValid(csv.TryGetField("ConsumerPriority", out string? cp) ? cp : string.Empty),
                            InstallationAddressLine1 = ImportService.GetValid(csv.TryGetField("InstallationAddressLine1", out string? ial1) ? ial1 : string.Empty),
                            InstallationAddressLine2 = ImportService.GetValid(csv.TryGetField("InstallationAddressLine2", out string? ial2) ? ial2 : string.Empty),
                            InstallationLandmark = ImportService.GetValid(csv.TryGetField("InstallationLandmark", out string? il) ? il : string.Empty),
                            InstallationPostCode = ImportService.GetValid(csv.TryGetField("InstallationPostCode", out string? ipc) ? ipc : string.Empty),
                            InstallationTownVillage = ImportService.GetValid(csv.TryGetField("InstallationTownVillage", out string? it) ? it : string.Empty),
                            InstallationDistrict = ImportService.GetValid(csv.TryGetField("InstallationDistrict", out string? id) ? id : string.Empty),
                            InstallationStateRegion = ImportService.GetValid(csv.TryGetField("InstallationStateRegion", out string? isr) ? isr : string.Empty),
                            InstallationCountry = ImportService.GetValid(csv.TryGetField("InstallationCountry", out string? ic) ? ic : string.Empty),
                            InstallationAddress = ImportService.GetValid(csv.TryGetField("InstallationAddress", out string? ia) ? ia : string.Empty),
                            Lattitude = ImportService.ToDouble(ImportService.GetValid(csv.TryGetField("Lattitude", out string? lt) ? lt : string.Empty)),
                            Longitude = ImportService.ToDouble(ImportService.GetValid(csv.TryGetField("Longitude", out string? lg) ? lg : string.Empty)),
                            OfficeCode = ImportService.GetValid(csv.TryGetField("OfficeCode", out string? rc) ? rc : string.Empty),
                            OfficeName = ImportService.GetValid(csv.TryGetField("OfficeName", out string? rn) ? rn : string.Empty),
                            AreaType = ImportService.GetValid(csv.TryGetField("AreaType", out string? at) ? at : string.Empty),
                            SubStationPRSCode = ImportService.GetValid(csv.TryGetField("Sub-Station/PRSCode", out string? ss) ? ss : string.Empty),
                            SubStationPRSName = ImportService.GetValid(csv.TryGetField("Sub-Station/PRSName", out string? ssc) ? ssc : string.Empty),
                            FeederGasMainCode = ImportService.GetValid(csv.TryGetField("Feeder/GasMainCode", out string? f) ? f : string.Empty),
                            FeederGasMainName = ImportService.GetValid(csv.TryGetField("Feeder/GasMainName", out string? fc) ? fc : string.Empty),
                            DTRegulatorCode = ImportService.GetValid(csv.TryGetField("DT/RegulatorCode", out string? dtc) ? dtc : string.Empty),
                            DTRegulatorName = ImportService.GetValid(csv.TryGetField("DT/RegulatorName", out string? dtn) ? dtn : string.Empty),
                            ConnectionType = ImportService.GetValid(csv.TryGetField("ConnectionType", out string? ct) ? ct : string.Empty),
                            VoltageLevel = ImportService.GetValid(csv.TryGetField("VoltageLevel", out string? vl) ? vl : string.Empty),
                            TariffCode = ImportService.GetValid(csv.TryGetField("TariffCode", out string? tc) ? tc : string.Empty),
                            Category = ImportService.GetValid(csv.TryGetField("Category", out string? cat) ? cat : string.Empty),
                            Classification = ImportService.GetValid(csv.TryGetField("Classification", out string? cl) ? cl : string.Empty),
                            PaymentType = ImportService.GetValid(csv.TryGetField("PaymentType", out string? pt) ? pt : string.Empty),
                            NetMeter = ImportService.GetValid(csv.TryGetField("NetMeter", out string? nm) ? nm : string.Empty),
                            ConnectionStatus = ImportService.GetValid(csv.TryGetField("ConnectionStatus", out string? cs) ? cs : string.Empty),
                            SanctionedLoad = ImportService.GetValid(csv.TryGetField("SanctionedLoad", out string? sl) ? sl : string.Empty),
                            ConnectedLoad = ImportService.GetValid(csv.TryGetField("ConnectedLoad", out string? cnl) ? cnl : string.Empty),
                            ContractDemand = ImportService.GetValid(csv.TryGetField("ContractDemand", out string? cd) ? cd : string.Empty),
                            LoadType = ImportService.GetValid(csv.TryGetField("LoadType", out string? lty) ? lty : string.Empty),
                            Phase = ImportService.GetValid(csv.TryGetField("Phase", out string? p) ? p : string.Empty),
                            MSN = ImportService.GetValid(csv.TryGetField("MSN", out string? msn) ? msn : string.Empty),
                            MeterMake = ImportService.GetValid(csv.TryGetField("MeterMake", out string? mm) ? mm : string.Empty),
                            MeterCTRatio = ImportService.ToDecimal(ImportService.GetValid(csv.TryGetField("MeterCTRatio", out string? mct) ? mct : string.Empty)),
                            MeterPTRatio = ImportService.ToDecimal(ImportService.GetValid(csv.TryGetField("MeterPTRatio", out string? mpt) ? mpt : string.Empty)),
                            MF = ImportService.ToDecimal(ImportService.GetValid(csv.TryGetField("MF", out string? mf) ? mf : string.Empty)),
                            DisplayDigit = ImportService.GetValid(csv.TryGetField("DisplayDigit", out string? dd) ? dd : string.Empty),
                            CommunicationType = ImportService.GetValid(csv.TryGetField("CommunicationType", out string? cmt) ? cmt : string.Empty),
                            MeterLocation = ImportService.GetValid(csv.TryGetField("MeterLocation", out string? ml) ? ml : string.Empty),
                            ConnectedCTRatio = ImportService.ToDecimal(ImportService.GetValid(csv.TryGetField("ConnectedCTRatio", out string? cct) ? cct : string.Empty)),
                            ConnectedPTRatio = ImportService.ToDecimal(ImportService.GetValid(csv.TryGetField("ConnectedPTRatio", out string? cpt) ? cpt : string.Empty)),
                            ConnectedTo = ImportService.GetValid(csv.TryGetField("ConnectedTo", out string? cnt) ? cnt : string.Empty),
                            ServiceStartDate = ImportService.ToDate(ImportService.GetValid(csv.TryGetField("ServiceStartDate", out string? ssd) ? ssd : string.Empty)),
                            BillDay = ImportService.GetValid(csv.TryGetField("BillDay", out string? bld) ? bld : string.Empty),
                            BillCycle = ImportService.GetValid(csv.TryGetField("BillCycle", out string? blc) ? blc : string.Empty),
                            BillingGroup = ImportService.GetValid(csv.TryGetField("ProcessingGroup", out string? bg) ? bg : string.Empty),
                            MeterInstallDate = ImportService.ToDate(ImportService.GetValid(csv.TryGetField("MeterInstallDate", out string? mid) ? mid : string.Empty)),
                            GuardianName = ImportService.GetValid(csv.TryGetField("GuardianName", out string? gn) ? gn : string.Empty),
                            MeterInitialReading = ImportService.ToDecimal(ImportService.GetValid(csv.TryGetField("MeterInitialReading", out string? mir) ? mir : string.Empty)),
                            UtilityType = FileUtilityType,
                            IsActive = true,
                            Isapprove = false,
                            Isprocess = (int)ProcessFlowType.Upload,
                            Isvalidate = false,
                            CreatedOn = DateTime.UtcNow
                        };
                        if (iExist.Any())
                        {
                            objData.Id = iExist.FirstOrDefault().Id;
                        }
                        buffer.Add(objData);
                    }
                    //sequence++;
                }
                catch (Exception exRow)
                {
                    _logger.LogError(exRow, "CSV row parse error - skipped");
                }

                if (buffer.Count >= batchSize)
                {
                    batchNumber++;
                    // Bulk insert the batch
                    await BulkInsertConsumerBatchAsync(buffer);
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
                await BulkInsertConsumerBatchAsync(buffer);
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

        private async Task BulkInsertConsumerBatchAsync(List<ConsumerImportDump> batch)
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
                await _consumerImportDumpRepository.BulkInsertOrUpdateAsync(newItems, bulkConfigInsert);

            if (existingItems.Count > 0)
                await _consumerImportDumpRepository.BulkUpdateAsync(existingItems, bulkConfigUpdate);
        }
    }
}
