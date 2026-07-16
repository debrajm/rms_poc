using CsvHelper;
using CsvHelper.Configuration;
using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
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
    public class ImportPaymentCollectionService : IImportPaymentCollectionService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImportService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly string _fileStoragePath;
        private readonly IUploadedFileDetailRepository _uploadedFileDetailRepository;
        private readonly ISignedInUserService _signedInUserService;
        protected readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IDumpPaymentCollectionRepository _dumpPaymentCollectionRepository;

        public ImportPaymentCollectionService(IConfiguration configuration, ILogger<ImportService> logger, IStringLocalizer<SharedResource> localizer,
                             IUploadedFileDetailRepository uploadedFileDetailRepository, ISignedInUserService signedInUserService, IGeneticDataProcessService genericMethodUtility,
                             IDumpPaymentCollectionRepository dumpPaymentCollectionRepository)
        {
            _configuration = configuration;
            _logger = logger;
            _localizer = localizer;
            // Read the file storage path from appSettings.json
            _fileStoragePath = configuration["FileStorage:Path"];
            _uploadedFileDetailRepository = uploadedFileDetailRepository;
            _signedInUserService = signedInUserService;
            _genericMethodUtility = genericMethodUtility;
            _dumpPaymentCollectionRepository = dumpPaymentCollectionRepository;
        }

        #region Payment Collection Dump Data
        public async Task<(bool Success, string Message)> ImportPaymentCollectionDataAsync()
        {
            //Get the absolute path from DB
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.PaymentCollection.ToString();
            var fileDetail = await _uploadedFileDetailRepository.GetUploadedFileDetailByFileUtilityType(FileUtilityType);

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
                    ConsumerId = ImportService.GetValid(csv.TryGetField("ConsumerId", out string? m) ? m : string.Empty),
                    BillNo = ImportService.ToLong(ImportService.GetValid(csv.TryGetField("BillNo", out string? bn) ? bn : string.Empty)),
                    BillDate = ImportService.ToDate(ImportService.GetValid(csv.TryGetField("BillDate", out string? bd) ? bd : string.Empty)),
                    PaymentCollectionDate = (DateTime)ImportService.ToDate(ImportService.GetValid(csv.TryGetField("PaymentDateTime", out string? pcd) ? pcd : string.Empty)),
                    PaymentMode = ImportService.GetValid(csv.TryGetField("PaymentMode", out string? pm) ? pm : string.Empty),
                    ReceiptNo = ImportService.GetValid(csv.TryGetField("ReceiptNo", out string? ct) ? ct : string.Empty),
                    PayableAmount = ImportService.ToDecimal(ImportService.GetValid(csv.TryGetField("PayableAmount", out string? pay) ? pay : string.Empty)),
                    PaidAmount = (decimal)ImportService.ToDecimal(ImportService.GetValid(csv.TryGetField("PaidAmount", out string? pd) ? pd : string.Empty)),
                    TransactionRefNo = ImportService.GetValid(csv.TryGetField("TransactionRefNo", out string? trn) ? trn : string.Empty),
                    TransactionDate = ImportService.ToDate(ImportService.GetValid(csv.TryGetField("TransactionDateTime", out string? td) ? td : string.Empty)),
                    ChequeNo = ImportService.GetValid(csv.TryGetField("ChequeNo", out string? cn) ? cn : string.Empty),
                    ChequeDate = ImportService.ToDate(ImportService.GetValid(csv.TryGetField("ChequeDate", out string? cd) ? cd : string.Empty)),
                    IFSCCode = ImportService.GetValid(csv.TryGetField("IFSCCode", out string? ifc) ? ifc : string.Empty),
                    Gateway = ImportService.GetValid(csv.TryGetField("Gateway", out string? gtw) ? gtw : string.Empty),
                    DivisionCode = ImportService.GetValid(csv.TryGetField("DivisionCode", out string? dc) ? dc : string.Empty),
                    SubDivisionCode = ImportService.GetValid(csv.TryGetField("SubDivisionCode", out string? sdc) ? sdc : string.Empty),
                    BillingGroup = ImportService.GetValid(csv.TryGetField("BillingGroup", out string? bg) ? bg : string.Empty),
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

        private async Task BulkInsertPaymentCollectionBatchAsync(List<PaymentCollectionImportDump> batch)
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
            await _dumpPaymentCollectionRepository.BulkInsertOrUpdateAsync(batch, bulkConfig);
        }

    }
}
