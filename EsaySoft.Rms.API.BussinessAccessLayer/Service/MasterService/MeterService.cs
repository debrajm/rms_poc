using AutoMapper;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.Helper;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using EsaySoft.Rms.API.Utilities.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Npgsql;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq.Expressions;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Meter = EsaySoft.Rms.API.DataAccessLayer.Models.Master.Meter;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class MeterService : IMeterService
    {
        private readonly ILogger<MeterService> _logger;
        private readonly IMeterRepository _meterrepository;
        private readonly IDumpMeterRepository _dumpMeterRepository;
        private readonly ILookupService _lookupService;
        private readonly IErrorLogInfoRepository _errorLogInfoRepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IMapper _mapper;
        private readonly EsaysoftRmsContext _context;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public MeterService(IMeterRepository meterRepository, IDumpMeterRepository dumpMeterRepository, ILookupService lookupService, IErrorLogInfoRepository errorLogInfoRepository,
            ILogger<MeterService> logger, ISignedInUserService signedInUserService, IMapper mapper, EsaysoftRmsContext context, IStringLocalizer<SharedResource> localizer,
            IGeneticDataProcessService genericMethodUtility)
        {
            _meterrepository = meterRepository;
            _dumpMeterRepository = dumpMeterRepository;
            _lookupService = lookupService;
            _errorLogInfoRepository = errorLogInfoRepository;
            _logger = logger;
            _signedInUserService = signedInUserService;
            _mapper = mapper;
            _context = context;
            _localizer = localizer;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<MeterMasterViewModel> GetMeterById(string meterId)
        {
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            return _meterrepository.GetMeterById(meterId, utilityType);
        }
        public async Task<IList<MeterMasterViewModel>> GetAllMeterData(BaseSearchShortParams paramsObj)
        {
            IList<MeterMasterViewModel> ilistMeters = new List<MeterMasterViewModel>();
            try
            {
                ilistMeters = _meterrepository.GetAllMeterData(paramsObj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ilistMeters;
        }
        public async Task<BaseViewModel> DumpMeterDataPosting()
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            string textResult = textInfo.ToTitleCase(ServiceType.GAS.ToString().ToLower());
            string utilityType = textResult.ToUpper() + FileCategory.MeterData.ToString();
            var lkup_phase = await _lookupService.GetByLookupCategory("METER_PHASE_TYPE");
            var lkup_protocol = await _lookupService.GetByLookupCategory("METER_PROTOCOL");
            var lkup_comm = await _lookupService.GetByLookupCategory("COMMUNICATION_TYPE");
            var lkup_status = await _lookupService.GetByLookupCategory("METER_STATUS");
            var lkup_unit = await _lookupService.GetByLookupCategory("UNIT_TYPE");

            await using var connection = new NpgsqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();
            try
            {
                // Get Meter import dump table data 
                var query = _context.Meterimportdumps
                .Where(x => x.Isvalidate == true && x.Isapprove == true
                            && x.Utilitytype == utilityType
                            && (x.Isprocess == (int)ProcessFlowType.Upload || x.Isprocess == (int)ProcessFlowType.Modify))
                .AsNoTracking()
                .AsAsyncEnumerable();

                //Bulk insert into meter table
                await using (var writer = connection.BeginBinaryImport(@"
                    COPY master.meter (
                        meter_id, meter_alt_id, meter_sys_code, meter_short_desc, meter_long_desc, 
                        meter_serial_no, meter_manufacture_no, meter_type, device_no, 
                        service_id, meter_manufacture_name, phase, accuracy_class, display_digit, current_rating, 
                        protocol, ib_val, ib_valunit, imax_val, imax_val_unit, volume_val, volume_val_unit, 
                        qmin_val, qmin_val_unit, qt_val, qt_valun_it, qmax_val, qmax_val_unit, pmax_val, pmax_val_unit, 
                        communication_type, status, created_on, created_by, updated_by, is_active, is_deleted, mf, initial_reading
                    ) FROM STDIN (FORMAT BINARY)"))
                {
                    await foreach (var res in query)
                    {
                        var item = MapToMeter(res, lkup_phase, lkup_protocol, lkup_comm, lkup_status, lkup_unit);

                        writer.StartRow();
                        writer.Write(item.Meterid, NpgsqlTypes.NpgsqlDbType.Text);
                        writer.Write(Guid.NewGuid(), NpgsqlTypes.NpgsqlDbType.Uuid);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, "MTR", NpgsqlTypes.NpgsqlDbType.Text);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, "MTR", NpgsqlTypes.NpgsqlDbType.Text);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, "MTR", NpgsqlTypes.NpgsqlDbType.Text);
                        //NpgsqlWriteHelper.WriteDateTimeOrNull(writer, DateTime.UtcNow, NpgsqlTypes.NpgsqlDbType.Timestamp);
                        writer.Write(item.Meterid, NpgsqlTypes.NpgsqlDbType.Text);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, string.Empty, NpgsqlTypes.NpgsqlDbType.Text);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Metertype, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, string.Empty, NpgsqlTypes.NpgsqlDbType.Text);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Serviceid, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Metermanufacturename, NpgsqlTypes.NpgsqlDbType.Text);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Phase, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Accuracyclass, NpgsqlTypes.NpgsqlDbType.Numeric);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Displaydigit, NpgsqlTypes.NpgsqlDbType.Bigint);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Currentrating, NpgsqlTypes.NpgsqlDbType.Text);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Protocol, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Ibval, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Ibvalunit, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Imaxval, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Imaxvalunit, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Volumeval, NpgsqlTypes.NpgsqlDbType.Numeric);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Volumevalunit, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Qminval, NpgsqlTypes.NpgsqlDbType.Numeric);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Qminvalunit, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Qtval, NpgsqlTypes.NpgsqlDbType.Numeric);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Qtvalunit, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Qmaxval, NpgsqlTypes.NpgsqlDbType.Numeric);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Qmaxvalunit, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Pmaxval, NpgsqlTypes.NpgsqlDbType.Numeric);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Pmaxvalunit, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Communicationtype, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Status, NpgsqlTypes.NpgsqlDbType.Integer);
                        NpgsqlWriteHelper.WriteDateTime(writer, item.CreatedOn, NpgsqlTypes.NpgsqlDbType.Timestamp);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Createdby, NpgsqlTypes.NpgsqlDbType.Text);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.Updatedby, NpgsqlTypes.NpgsqlDbType.Text);
                        writer.Write(item.IsActive, NpgsqlTypes.NpgsqlDbType.Boolean);
                        writer.Write(item.IsDeleted, NpgsqlTypes.NpgsqlDbType.Boolean);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.MF, NpgsqlTypes.NpgsqlDbType.Numeric);
                        NpgsqlWriteHelper.WriteValueOrNull(writer, item.InitialMeterUnit, NpgsqlTypes.NpgsqlDbType.Numeric);
                    }
                    //Data Write Complete
                    await writer.CompleteAsync();
                }
                // Update meter import dump table
                await _context.Database.ExecuteSqlRawAsync(@"
                UPDATE master.meter_import_dump
                SET is_process = {0}
                WHERE is_validate = true AND is_approve = true
                    AND utility_type = {1}
                    AND (is_process = {2} OR is_process = {3})",
                    (int)ProcessFlowType.Processed, utilityType, (int)ProcessFlowType.Upload, (int)ProcessFlowType.Modify);

                await transaction.CommitAsync();

                // Truncate the meterimportdump table after successful processing
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM master.meter_import_dump where is_process = {0}", (int)ProcessFlowType.Processed);

                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during DumpMeterDataPosting");
                // No need to call CompleteAsync() — disposal without Complete cancels the import
                await transaction.RollbackAsync();
                baseViewModel.StatusMessage = _localizer["OperationFailed"];
                baseViewModel.StatusCode = HttpStatusCode.InternalServerError.ToString();
            }
            return baseViewModel;
        }

        public async Task<MeterInfoValidationStatusViewModel> MeterDumpDataChecking()
        {

            MeterInfoValidationStatusViewModel validationStatus = new MeterInfoValidationStatusViewModel();
            int invalidRecord = 0;
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.MeterData.ToString();
            var meters = await _dumpMeterRepository.GetMeterDataFromDump(FileUtilityType);
            if (meters == null || meters.Count == 0)
            {
                validationStatus.TotalRecord = 0;
                validationStatus.ValidRecord = 0;
                validationStatus.InValidRecord = 0;
                return validationStatus;
            }

            validationStatus.TotalRecord = meters.Count;

            string dataPattern = @"^\d+(\.\d+)?$";
            string meterPattern = @"^[a-zA-Z0-9&]+$";
            string checkOnlyCharacter = @"^[a-zA-Z\s-]+$";

            var meterInfo = await _meterrepository.GetAllMSN();
            var msnDict = meterInfo.Where(c => c.Meterid != null).ToList().ToDictionary(m => m.Meterid.ToString().Trim(), m => m, StringComparer.OrdinalIgnoreCase);

            var validator = new MeterDumpValidator(dataPattern, meterPattern, checkOnlyCharacter, msnDict);

            var errorLogs = new ConcurrentBag<ErrorLogInfo>();
            var updatedMeters = new ConcurrentBag<Meterimportdump>();

            Parallel.ForEach(meters, meter =>
            {
                var validationResult = validator.Validate(meter);
                bool isValid = validationResult.IsValid;

                if (!isValid)
                {
                    foreach (var failure in validationResult.Errors)
                    {
                        errorLogs.Add(new ErrorLogInfo
                        {
                            Id = Guid.NewGuid().ToString(),
                            LogType = meter.Utilitytype ?? string.Empty,
                            LogMessage = failure.ErrorMessage,
                            ApplicationName = PageName.MeterMaster.ToString(),
                            ProcessInfo = FileUtilityType,
                            LogTrace = failure.PropertyName,
                            UserId = _signedInUserService.CurrentUserId(),
                            PropertyName = meter.Msn
                        });
                    }

                    meter.Isprocess = (int)ProcessFlowType.Error;
                }
                else
                {
                    meter.Isvalidate = true;
                }

                updatedMeters.Add(meter);
            });

            // Save error logs and updated meters
            if (errorLogs.Any())
            {
                await _errorLogInfoRepository.BulkInsertAsync(errorLogs.ToList());
            }

            if (updatedMeters.Any())
            {

                await _dumpMeterRepository.BulkUpdateAsync(updatedMeters.ToList());
                //await _dumpMeterRepository.Save();
            }

            validationStatus.InValidRecord = errorLogs.Select(e => e.Id).Distinct().Count();
            validationStatus.ValidRecord = validationStatus.TotalRecord - validationStatus.InValidRecord;

            return validationStatus;

        }
        public async Task<int> ErrorLogInsert(int errologcount, string utility, string msn, string logMsg)
        {
            ErrorLogInfo objLog = new ErrorLogInfo();
            objLog.Id = errologcount.ToString();
            objLog.LogType = "Validation Error";
            objLog.ApplicationName = utility;
            //objLog.UserId = Convert.ToInt64(consumerId);
            objLog.ProcessInfo = "Meter Dump Data Check";
            objLog.LogMessage = logMsg;
            objLog.LogTrace = "";
            objLog.IsActive = true;
            objLog.IsArchived = false;
            _errorLogInfoRepository.Add(objLog);
            await _errorLogInfoRepository.Save();
            return 1;
        }

        public async Task<int> MeterDumpDataApproval()
        {
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.MeterData.ToString();
            List<Meterimportdump> lstMeterDump = await _dumpMeterRepository.GetValidateMeterDataFromDump(FileUtilityType);

            if (lstMeterDump != null && lstMeterDump.Count > 0)
            {
                foreach (var meterinfo in lstMeterDump)
                {
                    meterinfo.Isapprove = true;

                    //_dumpMeterRepository.Update(meterinfo);
                    //await _dumpMeterRepository.Save();
                }
                await _dumpMeterRepository.BulkUpdateAsync(lstMeterDump); //For Bulk update
                return 1;
            }
            return 0;
        }

        public async Task<IList<MeterDumpViewModel>> GetAllMeterDumpData(BaseSearchShortParams paramsObj)
        {
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            return _meterrepository.GetAllMeterDumpData(paramsObj, utilityType);
        }
        public async Task<MeterDumpViewModel> GetDumpMeterById(string meterId)
        {
            return _meterrepository.GetDumpMeterById(meterId);
        }

        public async Task<ValidationCount> GetMeterValidationCount()
        {
            return await _dumpMeterRepository.GetMeterValidationCount();
        }

        public async Task<(List<MeterImportDumpDisplayViewModel> ImportDumpDataViewModel, int Total)> GetMeterDataFromDumpAfterUpload(BaseSearchShortParams searchParam, int itype)
        {
            Expression<Func<Meterimportdump, bool>> ImportDumpPredicate = c => c.IsActive == true && c.IsDeleted == false;

            if (itype > 0)
            {
                if (itype == (int)ImportDataValidationStatus.All)
                {
                    ImportDumpPredicate = c => c.Isprocess != (int)ProcessFlowType.Processed;
                }
                else if (itype == (int)ImportDataValidationStatus.Valid)
                {
                    ImportDumpPredicate = c => c.Isvalidate == true && c.Isapprove == false;
                }
                else if (itype == (int)ImportDataValidationStatus.Invalid)
                {
                    ImportDumpPredicate = c => c.Isvalidate == false && c.Isapprove == false && c.Isprocess == (int)ProcessFlowType.Error;
                }
                else if (itype == (int)ImportDataValidationStatus.Approved)
                {
                    ImportDumpPredicate = c => c.Isvalidate == true && c.Isapprove == true && c.Isprocess != (int)ProcessFlowType.Processed;
                }
                else if (itype == (int)ImportDataValidationStatus.PendingValidation)
                {
                    ImportDumpPredicate = c => c.Isvalidate == false && c.Isapprove == false && c.Isprocess == (int)ProcessFlowType.Upload;
                }
            }

            return await _dumpMeterRepository.GetMeterDataFromDumpAfterUpload(ImportDumpPredicate, searchParam);
        }

        public async Task<List<MeterMasterViewModel>> GetUnassignedMeterByMSN(string? msn)
        {
            return await _meterrepository.GetUnassignedMeterByMSN(msn ?? "");
        }

        //Map to target table format
        private Meter MapToMeter(Meterimportdump res, List<LookupViewModel> lkup_phase, List<LookupViewModel> lkup_protocol,
                                 List<LookupViewModel> lkup_comm, List<LookupViewModel> lkup_status, List<LookupViewModel> lkup_unit)
        {
            return new Meter
            {
                Meterid = res.Msn,
                Meterserialno = res.Msn,
                Meteraltid = Guid.NewGuid(),
                Createdby = _signedInUserService.CurrentUserName(),
                CreatedOn = DateTime.UtcNow,
                Updatedby = null,
                IsActive = true,
                IsDeleted = false,
                Serviceid = _signedInUserService.CurrentServiceId(),
                Metermanufacturename = res.Makeofmeter,
                Metermanufactureno = string.Empty,
                Metertype = null,
                Deviceno = string.Empty,
                Metersyscode = "MTR",
                Metershortdesc = string.Empty,
                Meterlongdesc = string.Empty,
                Accuracyclass = res.Accuracyclass,
                Displaydigit = res.Displaydigit,
                Currentrating = res.Currentrating,
                Ibval = res.Ib != null ? Convert.ToInt32(res.Ib) : 0,
                Ibvalunit = lkup_unit?.FirstOrDefault()?.Id,
                Imaxval = res.Imax != null ? Convert.ToInt32(res.Imax) : 0,
                Imaxvalunit = lkup_unit?.FirstOrDefault()?.Id,
                Volumeval = res.Volume != null ? Convert.ToDecimal(res.Volume) : 0,
                Volumevalunit = lkup_unit?.Skip(1).FirstOrDefault()?.Id,
                Qminval = res.Qmin != null ? Convert.ToDecimal(res.Qmin) : 0,
                Qminvalunit = lkup_unit?.FirstOrDefault()?.Id,
                Qtval = res.Qt != null ? Convert.ToDecimal(res.Qt) : 0,
                Qtvalunit = lkup_unit?.FirstOrDefault()?.Id,
                Qmaxval = res.Qmax != null ? Convert.ToDecimal(res.Qmax) : 0,
                Qmaxvalunit = lkup_unit?.FirstOrDefault()?.Id,
                Pmaxval = res.Pmax != null ? Convert.ToDecimal(res.Pmax) : 0,
                Pmaxvalunit = lkup_unit?.Skip(2).FirstOrDefault()?.Id,
                Phase = (res.Phase == MeterPhase.PH1.ToString()) ? lkup_phase?.FirstOrDefault()?.Id :
                        (res.Phase == MeterPhase.PH3.ToString()) ? lkup_phase?.FirstOrDefault()?.Id : null,
                Protocol = (res.Protocol == MeterProtocol.DLMS.ToString()) ? lkup_protocol?.FirstOrDefault()?.Id :
                            (res.Protocol == MeterProtocol.NONDLMS.ToString()) ? lkup_protocol?.FirstOrDefault()?.Id : null,
                Communicationtype = res.Communicationtype switch
                {
                    "GPRS" => lkup_comm?.FirstOrDefault()?.Id,
                    "RF" => lkup_comm?.Skip(1).FirstOrDefault()?.Id,
                    "Nb-IoT" => lkup_comm?.Skip(2).FirstOrDefault()?.Id,
                    "LoRA" => lkup_comm?.Skip(3).FirstOrDefault()?.Id,
                    "Manual" => lkup_comm?.Skip(4).FirstOrDefault()?.Id,
                    "AMR" => lkup_comm?.Skip(5).FirstOrDefault()?.Id,
                    _ => null
                },
                Status = (int?)MeterStatus.AVAILABLE,
                MF = res.MF,
                InitialMeterUnit = res.InitialReading
            };
        }
        public async Task<List<MeterValidationInfoViewModel>> GetMeterValidationInfo()
        {
            return await _dumpMeterRepository.GetMeterValidationInfo();
        }

        public FileResponse MeterExport(string exportType, BaseSearchShortParams paramsObj)
        {
            paramsObj.PageSize = default;
            paramsObj.PageNo = default;

            List<MeterMasterViewModel> meters = (_meterrepository.GetAllMeterData(paramsObj)).ToList();

            string json = _localizer["ExportMeterHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.Equals(ExportType.Excel.ToString()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(meters, _localizer["Meter"], dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["Meter"],
                    ContentType = _localizer["ContentTypeExcel"],
                    Extension = _localizer["ExtensionExcel"]
                };
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(meters, dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["Meter"],
                    ContentType = _localizer["ContentTypeCsv"],
                    Extension = _localizer["ExtensionCsv"],
                };
            }
        }
    }
}
