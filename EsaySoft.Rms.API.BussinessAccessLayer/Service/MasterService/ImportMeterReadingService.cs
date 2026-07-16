using CsvHelper;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Job;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ImportMeterReadingService : IImportMeterReadingService
    {
        private readonly ILogger<ImportService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly string _fileStoragePath;
        private readonly string _meterReadingDataPath;
        private IFileProcessService _fileProcessService;
        private readonly ISignedInUserService _signedInUserService;
        protected readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IMeterdataparserRepository _meterdataparserRepository;

        public ImportMeterReadingService(IConfiguration configuration, ILogger<ImportService> logger, IStringLocalizer<SharedResource> localizer, IUploadedFileDetailRepository uploadedFileDetailRepository,
                             IFileProcessService fileProcessService, ISignedInUserService signedInUserService, IGeneticDataProcessService genericMethodUtility, IMeterdataparserRepository meterdataparserRepository)
        {
            _logger = logger;
            _localizer = localizer;
            // Read the file storage path from appSettings.json
            _fileStoragePath = configuration["FileStorage:Path"];
            _meterReadingDataPath = configuration["FileStorage:MeterReadingDataPath"];
            _fileProcessService = fileProcessService;
            _signedInUserService = signedInUserService;
            _genericMethodUtility = genericMethodUtility;
            _meterdataparserRepository = meterdataparserRepository;
        }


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
            _meterdataparserRepository.Add(fileDetail);
            await _meterdataparserRepository.Save();

            return (true, _localizer["FileUpload"]);
            #endregion
        }
        #endregion
    }
}
