using AutoMapper;
using CsvHelper;
using CsvHelper.Configuration;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Helper;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net;
using System.Text;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class LedgerService : ILedgerService
    {
        private readonly ILogger<LedgerService> _logger;
        private readonly ILedgerRepository _ledgerrepository;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        public LedgerService(ILedgerRepository ledgerRepository, ILogger<LedgerService> logger, ISignedInUserService signedInUserService,
            IStringLocalizer<SharedResource> localizer, IConfiguration configuration, IMapper mapper)
        {
            _ledgerrepository = ledgerRepository;
            _logger = logger;
            _signedInUserService = signedInUserService;
            _localizer = localizer;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<BaseViewModel> DeleteLedger(int ledgerid, int loggedInUser)
        {
            BaseViewModel baseViewModel = new BaseViewModel();

            var ledger = await _ledgerrepository.GetById(ledgerid);
            ledger.IsActive = false;
            ledger.IsDeleted = true;
            ledger.Updatedby = _signedInUserService.CurrentUserName();
            _ledgerrepository.Update(ledger);

            await _ledgerrepository.Save();

            baseViewModel.Data = ledgerid;
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<List<LedgerViewModel>> GetLedgers()
        {
            List<Ledger> ledgers = await _ledgerrepository.GetLedgers();
            List<LedgerViewModel> result = _mapper.Map<List<LedgerViewModel>>(ledgers);
            return result;
        }

        public async Task<(List<LedgerViewModel> ledgers, int total)> GetAllLedgerByParam(BaseSearchShortParams paramsObj)
        {
            var (ledgers, total) = await _ledgerrepository.GetAllLedgerByParam(paramsObj);
            List<LedgerViewModel> result = _mapper.Map<List<LedgerViewModel>>(ledgers);
            return (result, total);
        }

        public async Task<LedgerViewModel> GetLedgerById(int ledgerId)
        {
            return _ledgerrepository.GetLedgerById(ledgerId);
        }

        public async Task<BaseViewModel> SaveLedger(LedgerViewModel ledgerviewmodel)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            LedgerViewModel objLedgerVM = new LedgerViewModel();

            Ledger ledger = new Ledger();
            long lngLedgerId = ledgerviewmodel.Ledgerid;
            int iCount = await _ledgerrepository.ExsistLedgerCode(ledgerviewmodel.Ledgerid, ledgerviewmodel.Ledgersyscode);

            if (iCount > 0)
            {
                baseViewModel.Data = (int)ledgerviewmodel.Ledgerid;
                baseViewModel.StatusMessage = string.Format(_localizer["AlreadyExistsFormat"], CheckMasterPageCode.Ledger.GetDescription().ToString());
                return baseViewModel;
            }
            else
            {
                objLedgerVM = _ledgerrepository.GetLedgerById(Convert.ToInt32(ledgerviewmodel.Ledgerid));

                if (lngLedgerId > 0)
                {
                    ledger.Ledgerid = ledgerviewmodel.Ledgerid;
                    ledger.Ledgersyscode = ledgerviewmodel.Ledgersyscode;
                    ledger.Ledgershortdesc = ledgerviewmodel.Ledgershortdesc;
                    ledger.Ledgerlongdesc = ledgerviewmodel.Ledgerlongdesc;
                    ledger.Ledgeraltid = objLedgerVM.Ledgeraltid;
                    ledger.Ledgerparentid = ledgerviewmodel.Ledgerparentid == 0 ? null : objLedgerVM.Ledgerparentid;
                    ledger.Isgeneralledger = ledgerviewmodel.Isgeneralledger;
                    ledger.Serviceid = ledgerviewmodel.Serviceid == 0 ? 1 : objLedgerVM.Serviceid;
                    ledger.IsActive = true;
                    ledger.IsDeleted = false;
                    ledger.Createdby = objLedgerVM.Createdby;
                    ledger.CreatedOn = (DateTime)objLedgerVM.Createddate;
                    ledger.Updatedby = _signedInUserService.CurrentUserName();
                    ledger.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    _ledgerrepository.Update(ledger);
                }
                else
                {
                    ledger.Ledgerid = ledgerviewmodel.Ledgerid;
                    ledger.Ledgeraltid = Guid.NewGuid();
                    ledger.Ledgersyscode = ledgerviewmodel.Ledgersyscode;
                    ledger.Ledgershortdesc = ledgerviewmodel.Ledgershortdesc;
                    ledger.Ledgerlongdesc = ledgerviewmodel.Ledgerlongdesc;
                    ledger.Serviceid = ledgerviewmodel.Serviceid == 0 ? 1 : ledgerviewmodel.Serviceid;
                    ledger.Ledgerparentid = ledgerviewmodel.Ledgerparentid == 0 ? null : ledgerviewmodel.Ledgerparentid;
                    ledger.Isgeneralledger = ledgerviewmodel.Isgeneralledger;
                    ledger.Createdby = _signedInUserService.CurrentUserName();
                    _ledgerrepository.Add(ledger);
                }
                await _ledgerrepository.Save();
            }

            baseViewModel.Data = (int)ledgerviewmodel.Ledgerid;
            if (ledgerviewmodel.Ledgerid > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["CreateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        public async Task<(bool Success, string Message)> UploadLedgerCSV(IFormFile file)
        {
            List<Ledger> ledger = new();

            string LedgerHeaders = string.Empty;
            string[] expectedHeaders = Array.Empty<string>();
            LedgerHeaders = _configuration["Settings:LedgerHeader"] ?? "LedgerSysCode";
            expectedHeaders = LedgerHeaders.ToUpper().RemoveAllWhitespace().Split(",", StringSplitOptions.RemoveEmptyEntries);

            if (Path.GetExtension(file.FileName)?.ToLower() != FileType.csv.GetExtension())
                return (false, _localizer["CsvFileRequired"] ?? "CSV file is required.");

            var stream = file.OpenReadStream();
            MemoryStream ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            stream.Close();

            var outputFileString = Encoding.UTF8.GetString(ms.ToArray());
            if (string.IsNullOrWhiteSpace(outputFileString))
                return (false, string.Format(_localizer["FileEmpty"], "CSV"));

            if (outputFileString != null)
            {
                using (var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8))
                using (var csvfile = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    BadDataFound = null,
                    IgnoreBlankLines = true,
                    TrimOptions = TrimOptions.Trim,
                    PrepareHeaderForMatch = args => args.Header.RemoveAllWhitespace()
                }))
                {
                    await csvfile.ReadAsync();
                    csvfile.ReadHeader();

                    var fileHeaders = csvfile.HeaderRecord?.Select(h => h.RemoveAllWhitespace().ToUpper()).ToList() ?? new List<string>();
                    var missingHeaders = expectedHeaders.SequenceEqual(fileHeaders, StringComparer.OrdinalIgnoreCase);
                    
                    //Validate csv headers
                    if (!missingHeaders)
                    {
                        return (false, string.Format(_localizer["FileHeaderMismatch"], "File Header Mismatch"));
                    }
                    //Get all ledger
                    var lstLedger = await _ledgerrepository.GetLedgers();

                    while (await csvfile.ReadAsync())
                    {                       
                        var objData = new Ledger
                        {
                            Ledgeraltid = Guid.NewGuid(),
                            Ledgersyscode = GetValid(csvfile.TryGetField("LedgerSysCode", out string? lsc) ? lsc : string.Empty),
                            Ledgershortdesc = GetValid(csvfile.TryGetField("LedgerShortDesc", out string? lsd) ? lsd : string.Empty),
                            Ledgerlongdesc = GetValid(csvfile.TryGetField("LedgerLongDesc", out string? lld) ? lld : string.Empty),
                            Ledgerparentid = ToInt(csvfile.TryGetField("LedgerParentId", out string? d) ? d : string.Empty),
                            Isgeneralledger = ToInt(GetValid(csvfile.TryGetField("IsGeneralLedger", out string? gl) ? gl : "1")) != 0 ? true : false,// ? true : false,
                            Serviceid = _signedInUserService.CurrentServiceId(),
                            Createdby = _signedInUserService.CurrentUserName()
                        };
                        int iCount = lstLedger.Where(l => l.Ledgersyscode?.ToLower() == objData.Ledgersyscode.ToLower()).ToList().Count;
                        
                        if(iCount == 0)
                        {
                            ledger.Add(objData);
                        }
                    }
                    if (ledger.Any())
                    {
                        _ledgerrepository.AddRange(ledger);
                        await _ledgerrepository.Save();
                    }
                }
                return (true, _localizer["FileUpload"]);
            }
            return (false, _localizer["CsvFileRequired"]);
        }

        public async Task<IList<LedgerViewModel>> GetAllLedgerHeads(BaseSearchShortParams paramsObj)
        {
            return _ledgerrepository.GetAllLedgerHeads(paramsObj);
        }

        public async Task<IList<LedgerViewModel>> GetAllSubLedgerHeads(BaseSearchShortParams paramsObj, long? LedgerId)
        {
            return _ledgerrepository.GetAllSubLedgerHeads(paramsObj, LedgerId);
        }

        #region Helper Method
        private static string? Normalize(string input)
        {
            return string.IsNullOrWhiteSpace(input) || input.ToLower() == "null" ? null : input.Trim();
        }
        private static long? ToLong(string? input)
        {
            return long.TryParse(input, out var val) ? val : null;
        }
        private static int? ToInt(string? input)
        {
            return int.TryParse(input, out var val) ? val : null;
        }
        private static bool? ToBool(string? input)
        {
            return bool.TryParse(input, out var val) ? val : null;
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
        public string GetValid(string? input)
        {
            return string.IsNullOrWhiteSpace(input) ? string.Empty : input.Trim();
        }
        #endregion
    }
}
