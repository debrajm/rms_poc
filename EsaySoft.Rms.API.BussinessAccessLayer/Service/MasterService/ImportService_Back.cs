using CsvHelper;
using CsvHelper.Configuration;
using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.Helper;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Text;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ImportService_Back : IImportService
    {
        private readonly IConfiguration _configuration;
        private readonly EsaysoftRmsContext _context;
        private readonly ILogger<ImportService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly string _fileStoragePath;
        private readonly string _meterDataPath;
        private readonly string _consumerDataPath;
        private readonly string _meterReadingDataPath;
        private readonly IUploadedFileDetailRepository _uploadedFileDetailRepository;
        private IFileProcessService _fileProcessService;
        private readonly ISignedInUserService _signedInUserService;
        private readonly string _filePaymentCollectionPath;
        protected readonly IGeneticDataProcessService _genericMethodUtility;
        public ImportService_Back(IConfiguration configuration, EsaysoftRmsContext context,
                             ILogger<ImportService> logger, IStringLocalizer<SharedResource> localizer,
                             IUploadedFileDetailRepository uploadedFileDetailRepository, IFileProcessService fileProcessService, ISignedInUserService signedInUserService,
                             IGeneticDataProcessService genericMethodUtility)
        {
            _configuration = configuration;
            _context = context;
            _logger = logger;
            _localizer = localizer;
            // Read the file storage path from appSettings.json
            _fileStoragePath = configuration["FileStorage:Path"];
            _meterDataPath = configuration["FileStorage:MeterDataPath"];
            _meterReadingDataPath = configuration["FileStorage:MeterReadingDataPath"];
            _consumerDataPath = configuration["FileStorage:ConsumerDataPath"];
            _filePaymentCollectionPath = configuration["FileStorage:PaymentCollectionPath"];
            _uploadedFileDetailRepository = uploadedFileDetailRepository;
            _fileProcessService = fileProcessService;
            _signedInUserService = signedInUserService;
            _genericMethodUtility = genericMethodUtility;
        }

        #region File Upload
        public async Task<(bool Success, string Message)> UploadFileAsync(IFormFile file, string fileCategory)
        {
            var fileDetail = new UploadedFileDetail();
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            //upload file in path 
            if (Path.GetExtension(file.FileName)?.ToLower() != FileType.csv.GetExtension())
                return (false, _localizer["CsvFileRequired"] ?? "CSV file is required.");

            //var result = await _fileProcessService.SaveFileAsync(file, _fileStoragePath, _meterDataPath, true);
            string path = fileCategory switch
            {
                var fc when fc == FileCategory.MeterData.ToString() => _meterDataPath,
                var fc when fc == FileCategory.ConsumerData.ToString() => _consumerDataPath,
                var fc when fc == FileCategory.PaymentCollection.ToString() => _filePaymentCollectionPath,
                _ => throw new ArgumentException("Unsupported file category", nameof(fileCategory))
            };

            var result = await _fileProcessService.SaveFileAsync(file, _fileStoragePath, path, true);
            _logger.LogInformation("CSV saved: {path}", result.SavedPath);

            int rowCount = 0;
            using var filereader = new StreamReader(result.SavedPath);
            using (var csvfile = new CsvReader(filereader, CultureInfo.InvariantCulture))
            {
                var records = csvfile.GetRecords<dynamic>();
                rowCount = records.Count();
            }

            //header validation
            string[] expectedHeaders = Array.Empty<string>();
            string MeterHeaders = string.Empty, ConsumerHeaders = string.Empty, PaymentCollectionHeaders = string.Empty;
            if (utilityType == ServiceType.GAS.ToString())
            {
                MeterHeaders = _configuration["Settings:GasMeterDataHeader"] ?? "MSN";
                ConsumerHeaders = _configuration["Settings:GasConsumerDataHeader"] ?? "ConsumerID";
                PaymentCollectionHeaders = _configuration["Settings:PaymentCollectionHeader"] ?? "ConsumerID";
            }
            else if (utilityType == ServiceType.ENERGY.ToString())
            {
                MeterHeaders = _configuration["Settings:EnergyMeterDataHeader"] ?? "MSN";
            }
            expectedHeaders = fileCategory switch
            {
                var category when category == FileCategory.MeterData.ToString() =>
                    MeterHeaders.ToUpper().RemoveAllWhitespace().Split(",", StringSplitOptions.RemoveEmptyEntries),

                var category when category == FileCategory.ConsumerData.ToString() =>
                    ConsumerHeaders.ToUpper().RemoveAllWhitespace().Split(",", StringSplitOptions.RemoveEmptyEntries),

                var category when category == FileCategory.PaymentCollection.ToString() =>
                    PaymentCollectionHeaders.ToUpper().RemoveAllWhitespace().Split(",", StringSplitOptions.RemoveEmptyEntries),

                _ => Array.Empty<string>()
            };

            using (var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8))
            using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                TrimOptions = TrimOptions.Trim,
                PrepareHeaderForMatch = args => args.Header.Trim()
            }))
            {
                await csv.ReadAsync();
                csv.ReadHeader();

                var fileHeaders = csv.HeaderRecord?.Select(h => h.RemoveAllWhitespace().ToUpper()).ToList() ?? new List<string>();
                var missingHeaders = expectedHeaders.SequenceEqual(fileHeaders, StringComparer.OrdinalIgnoreCase);

                if (!missingHeaders)
                {
                    if (File.Exists(result.SavedPath))
                    {
                        File.Delete(result.SavedPath);
                    }
                    return (false, $"Missing headers: {missingHeaders}-{fileHeaders}-{expectedHeaders}");
                }
            }

            // Save the file details to the database           
            fileDetail = new UploadedFileDetail
            {
                FileName = Path.GetFileName(result.RelativePath),
                FilePath = result.RelativePath,
                OriginalFileName = file.FileName,
                FileSize = (int)file.Length,
                FileUtilityType = utilityType + fileCategory,
                UploadedAt = DateTime.UtcNow,
                TotalInserted = 0,
                TotalRecord = rowCount,
                //Messages = new List<string>()
            };
            //fileDetail.Messages.Add($"File saved to {string.Join(',', filePath)}");

            _uploadedFileDetailRepository.Add(fileDetail);
            await _uploadedFileDetailRepository.Save();
            return (true, _localizer["FileUpload"]);
        }
        #endregion

        #region Consumer Dump Data
        public async Task<(bool Success, string Message)> ImportConsumerMasterDataAsync()
        {
            //Get the absolute path from DB
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.ConsumerData.ToString();
            var fileDetail = await _context.UploadedFileDetails
                            .Where(f => f.Success == false && f.FileUtilityType == FileUtilityType).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
            if (fileDetail == null)
            {
                _logger.LogError("Record(s) not found.");
                return (false, _localizer["NotFound"] ?? "Record(s) not found.");
            }
            //Get all consumers 
            var consumerList = await _context.ConsumerImportDumps.AsNoTracking().ToListAsync();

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
                    string ConsumerId = GetValid(csv.TryGetField("ConsumerID", out string? c) ? c : string.Empty);

                    if (consumerList.Where(o => o.ConsumerId == ConsumerId && o.Isvalidate == true).ToList().Any())
                    {
                        //skip return
                    }
                    else
                    {
                        var iExist = consumerList.Where(o => o.ConsumerId == ConsumerId && o.Isvalidate == false).ToList();

                        // change field names to match with CSV header names and target column types. TryGetField to avoid crashes.
                        var objData = new ConsumerImportDump
                        {
                            ConsumerId = ConsumerId,
                            ConsumerCode = GetValid(csv.TryGetField("ConsumerCode", out string? cc) ? cc : string.Empty),
                            LegacyConsumerCode = GetValid(csv.TryGetField("LegacyConsumerCode", out string? lcc) ? lcc : string.Empty),
                            FirstName = GetValid(csv.TryGetField("FirstName", out string? fn) ? fn : string.Empty),
                            LastName = GetValid(csv.TryGetField("LastName", out string? ln) ? ln : string.Empty),
                            Salutation = GetValid(csv.TryGetField("Salutation", out string? s) ? s : string.Empty),
                            ConsumerName = GetValid(csv.TryGetField("ConsumerName", out string? cn) ? cn : string.Empty),
                            BillingAddressLine1 = GetValid(csv.TryGetField("BillingAddressLine1", out string? al1) ? al1 : string.Empty),
                            BillingAddressLine2 = GetValid(csv.TryGetField("BillingAddressLine2", out string? al2) ? al2 : string.Empty),
                            BillingLandmark = GetValid(csv.TryGetField("BillingLandmark", out string? bl) ? bl : string.Empty),
                            BillingPostCode = GetValid(csv.TryGetField("BillingPostCode", out string? pc) ? pc : string.Empty),
                            BillingTownVillage = GetValid(csv.TryGetField("BillingTownVillage", out string? tv) ? tv : string.Empty),
                            BillingDistrict = GetValid(csv.TryGetField("BillingDistrict", out string? bd) ? bd : string.Empty),
                            BillingStateRegion = GetValid(csv.TryGetField("BillingStateRegion", out string? sr) ? sr : string.Empty),
                            BillingCountry = GetValid(csv.TryGetField("BillingCountry", out string? bc) ? bc : string.Empty),
                            BillingAddress = GetValid(csv.TryGetField("BillingAddress", out string? ba) ? ba : string.Empty),
                            MobileNumber = GetValid(csv.TryGetField("MobileNumber", out string? m) ? m : string.Empty),
                            AlternateMobileNumber = GetValid(csv.TryGetField("AlternateMobileNumber", out string? amn) ? amn : string.Empty),
                            LandlineNumber = ToLong(GetValid(csv.TryGetField("LandlineNumber", out string? lln) ? lln : string.Empty)) ?? 0,
                            EmailID = GetValid(csv.TryGetField("EmailID", out string? e) ? e : string.Empty),
                            AlternateEmailID = GetValid(csv.TryGetField("AlternateEmailID", out string? ae) ? ae : string.Empty),
                            ConsumerPriority = GetValid(csv.TryGetField("ConsumerPriority", out string? cp) ? cp : string.Empty),
                            InstallationAddressLine1 = GetValid(csv.TryGetField("InstallationAddressLine1", out string? ial1) ? ial1 : string.Empty),
                            InstallationAddressLine2 = GetValid(csv.TryGetField("InstallationAddressLine2", out string? ial2) ? ial2 : string.Empty),
                            InstallationLandmark = GetValid(csv.TryGetField("InstallationLandmark", out string? il) ? il : string.Empty),
                            InstallationPostCode = GetValid(csv.TryGetField("InstallationPostCode", out string? ipc) ? ipc : string.Empty),
                            InstallationTownVillage = GetValid(csv.TryGetField("InstallationTownVillage", out string? it) ? it : string.Empty),
                            InstallationDistrict = GetValid(csv.TryGetField("InstallationDistrict", out string? id) ? id : string.Empty),
                            InstallationStateRegion = GetValid(csv.TryGetField("InstallationStateRegion", out string? isr) ? isr : string.Empty),
                            InstallationCountry = GetValid(csv.TryGetField("InstallationCountry", out string? ic) ? ic : string.Empty),
                            InstallationAddress = GetValid(csv.TryGetField("InstallationAddress", out string? ia) ? ia : string.Empty),
                            Lattitude = ToDouble(GetValid(csv.TryGetField("Lattitude", out string? lt) ? lt : string.Empty)),
                            Longitude = ToDouble(GetValid(csv.TryGetField("Longitude", out string? lg) ? lg : string.Empty)),
                            OfficeCode = GetValid(csv.TryGetField("OfficeCode", out string? rc) ? rc : string.Empty),
                            OfficeName = GetValid(csv.TryGetField("OfficeName", out string? rn) ? rn : string.Empty),
                            AreaType = GetValid(csv.TryGetField("AreaType", out string? at) ? at : string.Empty),
                            SubStationPRSCode = GetValid(csv.TryGetField("Sub-Station/PRSCode", out string? ss) ? ss : string.Empty),
                            SubStationPRSName = GetValid(csv.TryGetField("Sub-Station/PRSName", out string? ssc) ? ssc : string.Empty),
                            FeederGasMainCode = GetValid(csv.TryGetField("Feeder/GasMainCode", out string? f) ? f : string.Empty),
                            FeederGasMainName = GetValid(csv.TryGetField("Feeder/GasMainName", out string? fc) ? fc : string.Empty),
                            DTRegulatorCode = GetValid(csv.TryGetField("DT/RegulatorCode", out string? dtc) ? dtc : string.Empty),
                            DTRegulatorName = GetValid(csv.TryGetField("DT/RegulatorName", out string? dtn) ? dtn : string.Empty),
                            ConnectionType = GetValid(csv.TryGetField("ConnectionType", out string? ct) ? ct : string.Empty),
                            VoltageLevel = GetValid(csv.TryGetField("VoltageLevel", out string? vl) ? vl : string.Empty),
                            TariffCode = GetValid(csv.TryGetField("TariffCode", out string? tc) ? tc : string.Empty),
                            Category = GetValid(csv.TryGetField("Category", out string? cat) ? cat : string.Empty),
                            Classification = GetValid(csv.TryGetField("Classification", out string? cl) ? cl : string.Empty),
                            PaymentType = GetValid(csv.TryGetField("PaymentType", out string? pt) ? pt : string.Empty),
                            NetMeter = GetValid(csv.TryGetField("NetMeter", out string? nm) ? nm : string.Empty),
                            ConnectionStatus = GetValid(csv.TryGetField("ConnectionStatus", out string? cs) ? cs : string.Empty),
                            SanctionedLoad = GetValid(csv.TryGetField("SanctionedLoad", out string? sl) ? sl : string.Empty),
                            ConnectedLoad = GetValid(csv.TryGetField("ConnectedLoad", out string? cnl) ? cnl : string.Empty),
                            ContractDemand = GetValid(csv.TryGetField("ContractDemand", out string? cd) ? cd : string.Empty),
                            LoadType = GetValid(csv.TryGetField("LoadType", out string? lty) ? lty : string.Empty),
                            Phase = GetValid(csv.TryGetField("Phase", out string? p) ? p : string.Empty),
                            MSN = GetValid(csv.TryGetField("MSN", out string? msn) ? msn : string.Empty),
                            MeterMake = GetValid(csv.TryGetField("MeterMake", out string? mm) ? mm : string.Empty),
                            MeterCTRatio = ToDecimal(GetValid(csv.TryGetField("MeterCTRatio", out string? mct) ? mct : string.Empty)),
                            MeterPTRatio = ToDecimal(GetValid(csv.TryGetField("MeterPTRatio", out string? mpt) ? mpt : string.Empty)),
                            MF = ToDecimal(GetValid(csv.TryGetField("MF", out string? mf) ? mf : string.Empty)),
                            DisplayDigit = GetValid(csv.TryGetField("DisplayDigit", out string? dd) ? dd : string.Empty),
                            CommunicationType = GetValid(csv.TryGetField("CommunicationType", out string? cmt) ? cmt : string.Empty),
                            MeterLocation = GetValid(csv.TryGetField("MeterLocation", out string? ml) ? ml : string.Empty),
                            ConnectedCTRatio = ToDecimal(GetValid(csv.TryGetField("ConnectedCTRatio", out string? cct) ? cct : string.Empty)),
                            ConnectedPTRatio = ToDecimal(GetValid(csv.TryGetField("ConnectedPTRatio", out string? cpt) ? cpt : string.Empty)),
                            ConnectedTo = GetValid(csv.TryGetField("ConnectedTo", out string? cnt) ? cnt : string.Empty),
                            ServiceStartDate = ToDate(GetValid(csv.TryGetField("ServiceStartDate", out string? ssd) ? ssd : string.Empty)),
                            BillDay = GetValid(csv.TryGetField("BillDay", out string? bld) ? bld : string.Empty),
                            BillCycle = GetValid(csv.TryGetField("BillCycle", out string? blc) ? blc : string.Empty),
                            BillingGroup = GetValid(csv.TryGetField("ProcessingGroup", out string? bg) ? bg : string.Empty),
                            MeterInstallDate = ToDate(GetValid(csv.TryGetField("MeterInstallDate", out string? mid) ? mid : string.Empty)),
                            GuardianName = GetValid(csv.TryGetField("GuardianName", out string? gn) ? gn : string.Empty),
                            MeterInitialReading = ToDecimal(GetValid(csv.TryGetField("MeterInitialReading", out string? mir) ? mir : string.Empty)),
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

        #region Meter Dump Data
        // Execute the process using background job
        public async Task<(bool Success, string Message)> ImportMeterMasterDataAsync()
        {
            //Get the absolute path from DB
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.MeterData.ToString();
            var fileDetail = await _context.UploadedFileDetails
                            .Where(f => f.Success == false && f.FileUtilityType == FileUtilityType).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
            if (fileDetail == null)
            {
                _logger.LogError("Record(s) not found.");
                return (false, _localizer["NotFound"] ?? "Record(s) not found.");
            }
            //Get all msns 
            var meterList = await _context.Meterimportdumps.AsNoTracking().ToListAsync();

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
                    string msn = GetValid(csv.TryGetField("MSN", out string? m) ? m : string.Empty);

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
                            Makeofmeter = GetValid(csv.TryGetField("MeterMake", out string? m1) ? m1 : string.Empty),
                            Utilitytype = fileDetail.FileUtilityType,
                            Isvalidate = false,
                            Isapprove = false,
                            Isprocess = (int)ProcessFlowType.Upload,
                            IsActive = true,
                            CreatedOn = DateTime.UtcNow,
                            Communicationtype = GetValid(csv.TryGetField("CommunicationType", out string? ct) ? ct : string.Empty),
                            MF = ToDecimal(csv.TryGetField("MF", out string? mf) ? mf : string.Empty),
                            InitialReading = ToDecimal(csv.TryGetField("InitialReading", out string? ir) ? ir : string.Empty),
                        };

                        if (iExist.Any())
                        {
                            objData.Id = iExist.FirstOrDefault().Id;
                        }
                        if ((utilityType.ToUpper() + FileCategory.MeterData.ToString()) == fileDetail.FileUtilityType) //for Gas
                        {
                            objData.Accuracyclass = ToDecimal(csv.TryGetField("AccuracyClass", out string? ac) ? ac : string.Empty);
                            objData.Displaydigit = ToLong(csv.TryGetField("DisplayDigit", out string? d) ? d : string.Empty);
                            objData.Protocol = GetValid(csv.TryGetField("Protocol", out string? p) ? p : string.Empty);
                            objData.Volume = GetValid(csv.TryGetField("Volume(DM3)", out string? v) ? v : string.Empty);
                            objData.Qmin = GetValid(csv.TryGetField("Qmin(m3/h)", out string? qmn) ? qmn : string.Empty);
                            objData.Qt = GetValid(csv.TryGetField("Qt(m3/h)", out string? qt) ? qt : string.Empty);
                            objData.Qmax = GetValid(csv.TryGetField("Qmax(m3/h)", out string? qmx) ? qmx : string.Empty);
                            objData.Pmax = GetValid(csv.TryGetField("Pmax(bar)", out string? pmx) ? pmx : string.Empty);
                        }
                        else if ((utilityType.ToUpper() + FileCategory.ConsumerData.ToString()) == fileDetail.FileUtilityType) //for Energy
                        {
                            objData.Phase = GetValid(csv.TryGetField("Phase", out string? p) ? p : string.Empty);
                            objData.Type = GetValid(csv.TryGetField("Type", out string? t) ? t : string.Empty);
                            objData.Accuracyclass = ToDecimal(csv.TryGetField("AccuracyClass", out string? ac) ? ac : string.Empty);
                            objData.Displaydigit = ToLong(csv.TryGetField("DisplayDigit", out string? dg) ? dg : string.Empty);
                            objData.Currentrating = GetValid(csv.TryGetField("Currentrating", out string? c) ? c : string.Empty);
                            objData.Protocol = GetValid(csv.TryGetField("Protocol", out string? pr) ? pr : string.Empty);
                            objData.Ib = GetValid(csv.TryGetField("Ib", out string? i) ? i : string.Empty);
                            objData.Imax = GetValid(csv.TryGetField("Imax", out string? imx) ? imx : string.Empty);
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

        #region Meter Master Dump Data Old Code
        public async Task<(bool Success, string Message)> ImportMeterMasterDataAsync_old(IFormFile file)
        {

            var stream = file.OpenReadStream();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            stream.Close();
            string utilityType = _signedInUserService.CurrentUtilityName();
            var outputFileString = Encoding.UTF8.GetString(ms.ToArray());

            if (string.IsNullOrWhiteSpace(outputFileString))
                return (false, "CSV file is empty");

            //var meterList1 = _context.Meterimportdumps
            //    .AsNoTracking()
            //    .Select(o => new { o.Msn, o.Isvalidate, o.Isapprove, o.Isprocess, o.Id })
            //    .ToList();

            var meterList = _context.Meterimportdumps
                .AsNoTracking()
                .Select(o => new { o.Msn, o.Isvalidate, o.Isapprove, o.Isprocess, o.Id })
                .ToList()
                .GroupBy(c => c.Msn)
                .ToDictionary(g => g.Key, g => g.ToList());

            var lines = outputFileString.Split(Environment.NewLine)
                .Skip(1) // skip header
                .Where(l => !string.IsNullOrWhiteSpace(l) && l.Contains(','))
                .ToList();

            //Thread-safe collection for processed records
            var batchList = new ConcurrentBag<Meterimportdump>();
            //var batchList = new List<Meterimportdump>();
            var totalProcessed = 0;

            Parallel.ForEach(lines, line =>
            //foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || !line.Contains(",")) return;

                try
                {
                    var str = line.Split(',');
                    var msn = str[0]?.Trim();
                    if (string.IsNullOrWhiteSpace(msn) || msn.ToLower() == "null") return;

                    if (meterList.ContainsKey(msn) && meterList[msn].Any(c => (bool)c.Isvalidate)) return;

                    //bool exists = utilityType == "Gas"
                    //    ? meterList.Any(o => o.Msn == msn && o.Isvalidate == true && o.Isapprove == true && o.Isprocess != 2)
                    //    : meterList.Any(o => o.Msn == msn);

                    //if (exists) return;

                    var objData = new Meterimportdump
                    {
                        Msn = GetValid(str[0]),
                        Makeofmeter = GetValid(str[1]),
                        Utilitytype = utilityType,
                        Isvalidate = false,
                        Isapprove = false,
                        Isprocess = (int)ProcessFlowType.Upload,
                        IsActive = true,
                        CreatedOn = DateTime.UtcNow,
                        Communicationtype = GetValid(str[10]),
                        Status = GetValid(str[11])
                    };

                    if (utilityType == "Gas")
                    {
                        objData.Phase = null;
                        objData.Type = null;
                        objData.Accuracyclass = ToDecimal(str[2]);
                        objData.Displaydigit = ToLong(str[3]);
                        objData.Currentrating = null;
                        objData.Protocol = GetValid(str[4]);
                        objData.Ib = null;
                        objData.Imax = null;
                        objData.Volume = GetValid(str[5]);
                        objData.Qmin = GetValid(str[6]);
                        objData.Qt = GetValid(str[7]);
                        objData.Qmax = GetValid(str[8]);
                        objData.Pmax = GetValid(str[9]);
                    }
                    else if (utilityType == "Energy")
                    {
                        objData.Phase = GetValid(str[2]);
                        objData.Type = GetValid(str[3]);
                        objData.Accuracyclass = ToDecimal(str[4]);
                        objData.Displaydigit = ToLong(str[5]);
                        objData.Currentrating = GetValid(str[6]);
                        objData.Protocol = GetValid(str[7]);
                        objData.Ib = GetValid(str[8]);
                        objData.Imax = GetValid(str[9]);
                        objData.Volume = null;
                        objData.Qmin = null;
                        objData.Qt = null;
                        objData.Qmax = null;
                        objData.Pmax = null;
                    }

                    ////If an invalid consumer exists, replace it
                    if (meterList.TryGetValue(msn, out var existing) && existing.Any(c => (bool)!c.Isvalidate))
                    {
                        var existingId = existing.First().Id;
                        objData.Id = existingId;
                    }

                    //var existing = meterList.FirstOrDefault(o => o.Msn == msn && o.Isvalidate == false);
                    //if (existing != null)
                    //{
                    //    objData.Id = existing.Id;
                    //}

                    batchList.Add(objData);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error parsing line: {Line}", line);
                }
            });

            //Save to DB in batches
            var resultList = batchList.ToList();

            //Bulk insert or update
            var batchSize = resultList.Count() > 500_000 ? 25000 : 10000;
            var bulkConfig = new BulkConfig
            {
                PreserveInsertOrder = true,
                SetOutputIdentity = true,
                BatchSize = batchSize
            };
            await _context.BulkInsertOrUpdateAsync(resultList, bulkConfig);

            //return (true, "CSV import successful.");
            return (true, _localizer["FileUpload"]);
            //++++++++++
        }
        #endregion

        #region Meter Reading Data Csv
        public async Task<(bool Success, string Message)> UploadMeterReadingFileAsync(IFormFile file)
        {
            var fileDetail = new Meterdataparser();
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            var result = await _fileProcessService.SaveFileAsync(file, _fileStoragePath, _meterReadingDataPath, true);
            _logger.LogInformation("CSV saved: {path}", result.SavedPath);

            int rowCount = 0;
            using var reader = new StreamReader(result.SavedPath);
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<dynamic>();
                rowCount = records.Count();
            }
            #region save in db
            // Save the file details to the database
            fileDetail = new Meterdataparser
            {
                FileName = Path.GetFileName(result.RelativePath),
                FilePath = result.RelativePath,
                OriginalFileName = file.FileName,
                FileSize = (int)file.Length,
                UploadedAt = DateTime.UtcNow,
                TotalInserted = 0,
                TotalRecord = rowCount,
                //Messages = new List<string>()
                Jsondatastring = result.RelativePath,
                Meterphasetype = 1,
                Parsestatus = Parsestatus.Inserted.ToString(),
                UtilityType = utilityType,
                Faileddatastring = string.Empty,
                Createdby = _signedInUserService.CurrentUserName(),
                IsActive = true,
                Parseraltid = Guid.NewGuid(),
            };
            _context.Meterdataparsers.Add(fileDetail);
            await _context.SaveChangesAsync();

            return (true, _localizer["FileUpload"]);
            #endregion
        }
        #endregion

        #region Payment Collection Dump Data
        public async Task<(bool Success, string Message)> ImportPaymentCollectionDataAsync()
        {
            //Get the absolute path from DB
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.PaymentCollection.ToString();
            var fileDetail = await _context.UploadedFileDetails
                            .Where(f => f.Success == false && f.FileUtilityType == FileUtilityType).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
            if (fileDetail == null)
            {
                _logger.LogError("Record(s) not found.");
                return (false, _localizer["NotFound"] ?? "Record(s) not found.");
            }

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
            var buffer = new List<PaymentCollectionImportDump>(batchSize);

            while (await csv.ReadAsync())
            {
                // change field names to match with CSV header names and target column types. TryGetField to avoid crashes.
                var objData = new PaymentCollectionImportDump
                {
                    ConsumerId = GetValid(csv.TryGetField("ConsumerId", out string? m) ? m : string.Empty),
                    BillNo = ToLong(GetValid(csv.TryGetField("BillNo", out string? bn) ? bn : string.Empty)),
                    BillDate = ToDate(GetValid(csv.TryGetField("BillDate", out string? bd) ? bd : string.Empty)),
                    PaymentCollectionDate = (DateTime)ToDate(GetValid(csv.TryGetField("PaymentDateTime", out string? pcd) ? pcd : string.Empty)),
                    PaymentMode = GetValid(csv.TryGetField("PaymentMode", out string? pm) ? pm : string.Empty),
                    ReceiptNo = GetValid(csv.TryGetField("ReceiptNo", out string? ct) ? ct : string.Empty),
                    PayableAmount = ToDecimal(GetValid(csv.TryGetField("PayableAmount", out string? pay) ? pay : string.Empty)),
                    PaidAmount = (decimal)ToDecimal(GetValid(csv.TryGetField("PaidAmount", out string? pd) ? pd : string.Empty)),
                    TransactionRefNo = GetValid(csv.TryGetField("TransactionRefNo", out string? trn) ? trn : string.Empty),
                    TransactionDate = ToDate(GetValid(csv.TryGetField("TransactionDateTime", out string? td) ? td : string.Empty)),
                    ChequeNo = GetValid(csv.TryGetField("ChequeNo", out string? cn) ? cn : string.Empty),
                    ChequeDate = ToDate(GetValid(csv.TryGetField("ChequeDate", out string? cd) ? cd : string.Empty)),
                    IFSCCode = GetValid(csv.TryGetField("IFSCCode", out string? ifc) ? ifc : string.Empty),
                    Gateway = GetValid(csv.TryGetField("Gateway", out string? gtw) ? gtw : string.Empty),
                    DivisionCode = GetValid(csv.TryGetField("DivisionCode", out string? dc) ? dc : string.Empty),
                    SubDivisionCode = GetValid(csv.TryGetField("SubDivisionCode", out string? sdc) ? sdc : string.Empty),
                    BillingGroup = GetValid(csv.TryGetField("BillingGroup", out string? bg) ? bg : string.Empty),
                    UtilityType = fileDetail.FileUtilityType,
                    Isvalidate = false,
                    Isapprove = false,
                    Isprocess = (int)ProcessFlowType.Upload,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                };
                buffer.Add(objData);

                if (buffer.Count >= batchSize)
                {
                    batchNumber++;
                    // Bulk insert the batch
                    await BulkInsertPaymentCollectionBatchAsync(buffer);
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
                await BulkInsertPaymentCollectionBatchAsync(buffer);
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

        #region Helper Method
        private static string? Normalize(string input)
        {
            return string.IsNullOrWhiteSpace(input) || input.ToLower() == "null" ? null : input.Trim();
        }
        private static long? ToLong(string? input)
        {
            return long.TryParse(input, out var val) ? val : null;
        }
        private static decimal? ToDecimal(string? input)
        {
            return decimal.TryParse(input, out var val) ? val : null;
        }
        private static double? ToDouble(string input)
        {
            return double.TryParse(input, out var val) ? val : null;
        }
        private static DateTime? ToDate(string input)
        {
            return DateTime.TryParse(input, out var val) ? DateTime.SpecifyKind(val, DateTimeKind.Utc) : null;
        }
        //private DateTime? ToDate(string value)
        //{
        //    if (DateTime.TryParse(value, out var dt))
        //        return dt;

        //    // Try parsing custom formats if needed
        //    string[] formats = { "dd-MMM-yyyy", "dd-MMM-yyyy HH:mm", "yyyy-MM-dd", "dd-MM-yyyy HH:mm" };
        //    if (DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
        //        return dt;

        //    return null;
        //}
        public string GetValid(string? input)
        {
            return string.IsNullOrWhiteSpace(input) ? string.Empty : input.Trim();
        }

        // Read DB columns
        async Task<List<string>> GetTableColumnsAsync(string schema, string table)
        {
            var sql = @"
                SELECT column_name
                FROM information_schema.columns
                WHERE table_schema = @p0 AND table_name = @p1
                ORDER BY ordinal_position";
            var cols = new List<string>();
            using var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            var p0 = cmd.CreateParameter(); p0.ParameterName = "p0"; p0.Value = schema; cmd.Parameters.Add(p0);
            var p1 = cmd.CreateParameter(); p1.ParameterName = "p1"; p1.Value = table; cmd.Parameters.Add(p1);

            using var rdr = await cmd.ExecuteReaderAsync();
            while (await rdr.ReadAsync()) cols.Add(rdr.GetString(0));
            await conn.CloseAsync();
            return cols;
        }

        // Bulk Insert data
        async Task BulkInsertMeterBatchAsync(List<Meterimportdump> batch)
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
                await _context.BulkInsertOrUpdateAsync(newItems, bulkConfigInsert);

            if (existingItems.Count > 0)
                await _context.BulkUpdateAsync(existingItems, bulkConfigUpdate);
        }
        async Task BulkInsertConsumerBatchAsync(List<ConsumerImportDump> batch)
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
                await _context.BulkInsertOrUpdateAsync(newItems, bulkConfigInsert);

            if (existingItems.Count > 0)
                await _context.BulkUpdateAsync(existingItems, bulkConfigUpdate);
        }
        async Task BulkInsertPaymentCollectionBatchAsync(List<PaymentCollectionImportDump> batch)
        {
            // Use EFCore.BulkExtensions for batch insert
            // Configure as needed for performance
            var bulkConfig = new BulkConfig
            {
                PreserveInsertOrder = true,
                SetOutputIdentity = true,
                BatchSize = batch.Count,
                UseTempDB = false,
            };
            await _context.BulkInsertOrUpdateAsync(batch, bulkConfig);
        }
        #endregion

        public async Task<(bool Success, string Message)> UploadLocationFromCsv(IFormFile addressFile)
        {
            string[] expectedHeaders = [];
            DateTime now = DateTime.UtcNow;

            string? addressHeader = _configuration["Settings:AddressDataHeader"];
            expectedHeaders = addressHeader != null ? addressHeader.Split(',') : expectedHeaders;

            if (expectedHeaders.Length == default)
            {
                return (false, _localizer["FileHeaderMismatch"]);
            }

            using (var reader = new StreamReader(addressFile.OpenReadStream(), Encoding.UTF8))
            using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                TrimOptions = TrimOptions.Trim,
                PrepareHeaderForMatch = args => args.Header.Trim()
            }))
            {
                await csv.ReadAsync();
                csv.ReadHeader();

                var fileHeaders = csv.HeaderRecord?
                    .Select(h => h?.Trim().ToUpper() ?? "")
                    .ToList()
                    ?? [];

                bool isHeaderMatching = expectedHeaders
                    .Select(h => h?.Trim().ToUpper() ?? "")
                    .SequenceEqual(fileHeaders);

                if (!isHeaderMatching)
                {
                    return (false, _localizer["FileHeaderMismatch"]);
                }

                List<Country> dbCountry = await _context.Countrys.AsNoTracking().ToListAsync();
                List<State> dbState = await _context.States.AsNoTracking().ToListAsync();
                List<City> dbCity = await _context.Citys.AsNoTracking().ToListAsync();
                List<Street> dbStreet = await _context.Streets.AsNoTracking().ToListAsync();

                List<string> addressCodes = (
                    from str in dbStreet
                    join ci in dbCity on str.CityId equals ci.CityId
                    join s in dbState on ci.StateId equals s.StateId
                    join co in dbCountry on s.CountyId equals co.CountryId
                    select str.StreetCode + "-" +
                            ci.CityCode + "-" +
                            s.StateCode + "-" +
                            co.CountryCode).ToList();

                HashSet<string> addressSet = new HashSet<string>(addressCodes, StringComparer.OrdinalIgnoreCase);

                while (await csv.ReadAsync())
                {
                    var fields = Enumerable.Range(0, expectedHeaders.Length)
                        .Select(i => csv.GetField(i)?.Trim())
                        .ToList();

                    if (fields.Any(i => string.IsNullOrWhiteSpace(i)))
                    {
                        return (false, _localizer["FileInvalidRow", csv.Context.Parser.Row]);
                    }

                    string streetName = csv.GetField(expectedHeaders[0])!;
                    string streetCode = csv.GetField(expectedHeaders[1])!;
                    string cityName = csv.GetField(expectedHeaders[2])!;
                    string cityCode = csv.GetField(expectedHeaders[3])!;
                    string stateName = csv.GetField(expectedHeaders[4])!;
                    string stateCode = csv.GetField(expectedHeaders[5])!;
                    string countryName = csv.GetField(expectedHeaders[6])!;
                    string countryCode = csv.GetField(expectedHeaders[7])!;

                    if (addressSet.Add(streetCode + "-" + cityCode + "-" + stateCode + "-" + countryCode))
                    {
                        Country? country = dbCountry.FirstOrDefault(x => x.CountryCode.Equals(countryCode, StringComparison.OrdinalIgnoreCase));
                        if (country == null)
                        {
                            country = new Country
                            {
                                CountryName = countryName,
                                CountryCode = countryCode,
                                Createdby = _signedInUserService.CurrentUserName(),
                                CreatedOn = now,
                                IsActive = true,
                                IsDeleted = false
                            };
                            _context.Countrys.Add(country);
                            await _context.SaveChangesAsync();
                            dbCountry.Add(country);
                        }

                        State? state = dbState.FirstOrDefault(x => x.StateCode.Equals(stateCode, StringComparison.OrdinalIgnoreCase));
                        if (state == null)
                        {
                            state = new State
                            {
                                StateName = stateName,
                                StateCode = stateCode,
                                CountyId = country.CountryId,
                                Createdby = _signedInUserService.CurrentUserName(),
                                CreatedOn = now,
                                IsActive = true,
                                IsDeleted = false
                            };
                            _context.States.Add(state);
                            await _context.SaveChangesAsync();
                            dbState.Add(state);
                        }

                        City? city = dbCity.FirstOrDefault(x => x.CityCode.Equals(cityCode, StringComparison.OrdinalIgnoreCase));
                        if (city == null)
                        {
                            city = new City
                            {
                                CityName = cityName,
                                CityCode = cityCode,
                                StateId = state.StateId,
                                Createdby = _signedInUserService.CurrentUserName(),
                                CreatedOn = now,
                                IsActive = true,
                                IsDeleted = false
                            };
                            _context.Citys.Add(city);
                            await _context.SaveChangesAsync();
                            dbCity.Add(city);
                        }

                        Street? street = dbStreet.FirstOrDefault(x => x.StreetCode.Equals(streetCode, StringComparison.OrdinalIgnoreCase));
                        if (street == null)
                        {
                            street = new Street
                            {
                                StreetName = streetName,
                                StreetCode = streetCode,
                                CityId = city.CityId,
                                Createdby = _signedInUserService.CurrentUserName(),
                                CreatedOn = now,
                                IsActive = true,
                                IsDeleted = false
                            };
                            _context.Streets.Add(street);
                            await _context.SaveChangesAsync();
                            dbStreet.Add(street);
                        }
                    }
                    else
                    {
                        //Skip - already exists and dont throw any error
                        continue;
                    }

                }
            }
            return (true, _localizer["FileUpload"]);
        }

        public async Task<(List<LocationViewModel> list, int total)> GetLocations(BaseSearchShortParams searchParam)
        {
            var query = (from str in _context.Streets
                         join ci in _context.Citys on str.CityId equals ci.CityId
                         join s in _context.States on ci.StateId equals s.StateId
                         join co in _context.Countrys on s.CountyId equals co.CountryId
                         select new LocationViewModel
                         {
                             StreetName = str.StreetName,
                             StreetCode = str.StreetCode,
                             CityName = ci.CityName,
                             CityCode = ci.CityCode,
                             StateName = s.StateName,
                             StateCode = s.StateCode,
                             CountryName = co.CountryName,
                             CountryCode = co.CountryCode
                         });

            if (!string.IsNullOrEmpty(searchParam.SearchColumn))
            {
                query = _genericMethodUtility.FilterListData(query, searchParam.SearchColumn, searchParam.SearchText.ToLower(), searchParam.SearchDataType);
            }
            int total = await query.CountAsync();
            query = _genericMethodUtility.UsePagingSortingInData(query, searchParam.PageNo, searchParam.PageSize, searchParam.OrderByColumn, searchParam.OrderBy);
            var result = await query.ToListAsync();

            return (result, total);
        }

        public async Task<BaseViewModel> UpdateLocation(LocationViewModel requestBody)
        {
            BaseViewModel baseViewModel = new();
            DateTime now = DateTime.UtcNow;

            Street? street = await _context.Streets.FirstOrDefaultAsync(x => x.StreetCode == requestBody.StreetCode);
            if (street == null)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }
            street.StreetName = requestBody.StreetName;
            street.Updatedby = _signedInUserService.CurrentUserName();
            street.UpdatedOn = now;

            City? city = await _context.Citys.FirstOrDefaultAsync(x => x.CityId == street.CityId);
            if (city == null || city.CityCode != requestBody.CityCode)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }
            city.CityName = requestBody.CityName;
            city.Updatedby = _signedInUserService.CurrentUserName();
            city.UpdatedOn = now;

            State? state = await _context.States.FirstOrDefaultAsync(x => x.StateId == city.StateId);
            if (state == null || state.StateCode != requestBody.StateCode)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }
            state.StateName = requestBody.StateName;
            state.Updatedby = _signedInUserService.CurrentUserName();
            state.UpdatedOn = now;

            _context.Streets.Update(street);
            _context.Citys.Update(city);
            _context.States.Update(state);
            await _context.SaveChangesAsync();

            baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
