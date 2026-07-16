using CsvHelper;
using CsvHelper.Configuration;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.Helper;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ImportService : IImportService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImportService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly string _fileStoragePath;
        private readonly string _meterDataPath;
        private readonly string _consumerDataPath;
        private readonly IUploadedFileDetailRepository _uploadedFileDetailRepository;
        private IFileProcessService _fileProcessService;
        private readonly ISignedInUserService _signedInUserService;
        private readonly string _filePaymentCollectionPath;
        protected readonly IGeneticDataProcessService _genericMethodUtility;
        public ImportService(IConfiguration configuration, ILogger<ImportService> logger, IStringLocalizer<SharedResource> localizer, IUploadedFileDetailRepository uploadedFileDetailRepository,
                             IFileProcessService fileProcessService, ISignedInUserService signedInUserService, IGeneticDataProcessService genericMethodUtility)
        {
            _configuration = configuration;
            _logger = logger;
            _localizer = localizer;
            // Read the file storage path from appSettings.json
            _fileStoragePath = configuration["FileStorage:Path"];
            _meterDataPath = configuration["FileStorage:MeterDataPath"];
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
                ConsumerHeaders = _configuration["Settings:GasConsumerDataHeader"] ?? "ConsumerSequenceNo";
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

        #region Helper Method
        public static long? ToLong(string? input)
        {
            return long.TryParse(input, out var val) ? val : null;
        }
        public static decimal? ToDecimal(string? input)
        {
            return decimal.TryParse(input, out var val) ? val : null;
        }
        public static double? ToDouble(string input)
        {
            return double.TryParse(input, out var val) ? val : null;
        }
        public static DateTime? ToDate(string input)
        {
            return DateTime.TryParse(input, out var val) ? DateTime.SpecifyKind(val, DateTimeKind.Utc) : null;
        }
        public static string GetValid(string? input)
        {
            return string.IsNullOrWhiteSpace(input) ? string.Empty : input.Trim();
        }
        #endregion
    }
}
