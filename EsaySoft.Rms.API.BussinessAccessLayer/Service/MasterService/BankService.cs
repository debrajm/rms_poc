using CsvHelper;
using CsvHelper.Configuration;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Net;
using System.Text;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class BankService : IBankService
    {
        private readonly ISignedInUserService _signedInUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IBankRepository _bankRepository;
        private readonly IStateRepository _stateRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IConfiguration _configuration;

        public BankService(ISignedInUserService signedInUserService, IStringLocalizer<SharedResource> localizer, IBankRepository bankRepository,
                            IStateRepository stateRepository, ICityRepository cityRepository, IConfiguration configuration)
        {
            _signedInUserService = signedInUserService;
            _localizer = localizer;
            _bankRepository = bankRepository;
            _stateRepository = stateRepository;
            _cityRepository = cityRepository;
            _configuration = configuration;
        }

        /// <summary>
        /// Method to delete bank by id
        /// </summary>
        /// <param name="bankId"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> DeleteBankById(int bankId)
        {
            BaseViewModel baseViewModel = new();
            var bank = await _bankRepository.GetById(bankId);
            if (bank == null)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.NotFound.ToString();
                return baseViewModel;
            }
            bank.IsActive = false;
            bank.IsDeleted = true;
            bank.Updatedby = _signedInUserService.CurrentUserName();
            bank.UpdatedOn = DateTime.UtcNow;
            _bankRepository.Update(bank);
            await _bankRepository.Save();
            baseViewModel.StatusMessage = _localizer["DeleteSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        /// <summary>
        /// Method for getting all banks
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<BankViewModel> bankList, int totalRecords)> GetAllBanksAsync(BaseSearchShortParams searchParams)
        {
            return await _bankRepository.GetAllBanksAsync(searchParams);
        }

        /// <summary>
        /// Method to get bank data by id
        /// </summary>
        /// <param name="bankId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<BankViewModel> GetBankDataById(int bankId)
        {
            return await _bankRepository.GetBankById(bankId);
        }

        /// <summary>
        /// Method to save bank data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> SaveBankData(BankViewModel model)
        {
            BaseViewModel baseViewModel = await ValidateBankData(model);
            if (string.IsNullOrEmpty(baseViewModel.StatusMessage) == false)
            {
                return baseViewModel;
            }
            if (model.Id > 0)
            {
                var bankData = await _bankRepository.GetById(model.Id);
                if (bankData == null)
                {
                    baseViewModel.StatusMessage = _localizer["NotFound"];
                    baseViewModel.StatusCode = HttpStatusCode.NotFound.ToString();
                    return baseViewModel;
                }
                bankData.BankSysCode = model.BankSysCode;
                bankData.BankName = model.BankName;
                bankData.IFSCCode = model.IFSCCode;
                bankData.BranchAddress = model.BranchAddress;
                bankData.CityId = model.CityId;
                bankData.StateId = model.StateId;
                bankData.Updatedby = _signedInUserService.CurrentUserName();
                bankData.UpdatedOn = DateTime.UtcNow;
                _bankRepository.Update(bankData);
                await _bankRepository.Save();

                baseViewModel.Data = bankData.Id;
            }
            else
            {
                Bank bank = new()
                {
                    BankSysCode = model.BankSysCode,
                    BankName = model.BankName,
                    IFSCCode = model.IFSCCode,
                    BranchAddress = model.BranchAddress,
                    CityId = model.CityId,
                    StateId = model.StateId,
                    Createdby = _signedInUserService.CurrentUserName(),
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    IsDeleted = false
                };
                _bankRepository.Add(bank);
                await _bankRepository.Save();

                baseViewModel.Data = bank.Id;
            }
            if (model.Id > 0)
                baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            else
                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }

        /// <summary>
        /// Method for upload bank master from csv file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public async Task<(bool Success, string Message)> UploadBankMasterFromCsv(IFormFile file)
        {
            string[] expectedHeaders = [];
            DateTime now = DateTime.UtcNow;
            string currentUser = _signedInUserService.CurrentUserName();

            string? bankHeader = _configuration["Settings:BankDataHeader"];
            expectedHeaders = bankHeader != null ? bankHeader.Split(',') : expectedHeaders;

            if (expectedHeaders.Length == default)
            {
                return (false, _localizer["FileHeaderMismatch"]);
            }

            using (var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8))
            using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                TrimOptions = TrimOptions.Trim,
                PrepareHeaderForMatch = args => args.Header.Trim()
            }))
            {
                await csv.ReadAsync();
                csv.ReadHeader();

                var fileHeaders = csv.HeaderRecord?.Select(h => h?.Trim().ToUpper() ?? "").ToList() ?? [];

                bool isHeaderMatching = expectedHeaders.Select(h => h?.Trim().ToUpper() ?? "").SequenceEqual(fileHeaders);

                if (!isHeaderMatching)
                {
                    return (false, _localizer["FileHeaderMismatch"]);
                }

                // Load existing data from database
                List<State> dbStates = await _stateRepository.GetAllStates();
                List<City> dbCities = await _cityRepository.GetAllCities();

                // Create lookup dictionaries for faster access
                var stateLookup = dbStates.Where(s => !string.IsNullOrWhiteSpace(s.StateCode)).ToDictionary(s => s.StateCode!.Trim().ToUpper(), s => s, StringComparer.OrdinalIgnoreCase);
                var cityLookup = dbCities.Where(c => !string.IsNullOrWhiteSpace(c.CityCode)).GroupBy(c => c.CityCode!.Trim().ToUpper()).ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

                // Get existing banks to check for duplicates
                var bankList = await _bankRepository.GetAllBanks();
                var existingBanks = bankList.Select(b => new { b.IFSCCode, b.BankSysCode, b.BankName }).ToList();

                var existingIFSCCodes = new HashSet<string>(
                    existingBanks.Where(b => !string.IsNullOrWhiteSpace(b.IFSCCode))
                        .Select(b => b.IFSCCode.Trim().ToUpper()),
                    StringComparer.OrdinalIgnoreCase);

                var existingBankCodes = new HashSet<string>(
                    existingBanks.Where(b => !string.IsNullOrWhiteSpace(b.BankSysCode))
                        .Select(b => b.BankSysCode.Trim().ToUpper()),
                    StringComparer.OrdinalIgnoreCase);

                var existingBankNames = new HashSet<string>(
                    existingBanks.Where(b => !string.IsNullOrWhiteSpace(b.BankName))
                        .Select(b => b.BankName.Trim().ToUpper()),
                    StringComparer.OrdinalIgnoreCase);

                List<Bank> banksToAdd = new();
                int rowNumber = 1; // Header is row 0

                while (await csv.ReadAsync())
                {
                    rowNumber++;

                    var fields = Enumerable.Range(0, expectedHeaders.Length)
                        .Select(i => csv.GetField(i)?.Trim())
                        .ToList();

                    if (fields.Any(i => string.IsNullOrWhiteSpace(i)))
                    {
                        return (false, _localizer["FileInvalidRow", rowNumber]);
                    }

                    string bankCode = csv.GetField(expectedHeaders[0])!.Trim();
                    string bankName = csv.GetField(expectedHeaders[1])!.Trim();
                    string ifscCode = csv.GetField(expectedHeaders[2])!.Trim();
                    string branchAddress = csv.GetField(expectedHeaders[3])!.Trim();
                    string cityName = csv.GetField(expectedHeaders[4])!.Trim();
                    string cityCode = csv.GetField(expectedHeaders[5])!.Trim();
                    string stateName = csv.GetField(expectedHeaders[6])!.Trim();
                    string stateCode = csv.GetField(expectedHeaders[7])!.Trim();

                    if (existingIFSCCodes.Contains(ifscCode.ToUpper()))
                    {
                        continue; 
                    }
                    if (existingBankCodes.Contains(bankCode.ToUpper()))
                    {
                        continue; 
                    }
                    if (existingBankNames.Contains(bankName.ToUpper()))
                    {
                        continue;
                    }

                    // Find State
                    if (!stateLookup.TryGetValue(stateCode.ToUpper(), out State? state))
                    {
                        return (false, _localizer["StateNotFound"] + $" - Row {rowNumber}: State Code '{stateCode}' not found in database.");
                    }

                    // Find City
                    City? city = null;
                    if (cityLookup.TryGetValue(cityCode.ToUpper(), out var cities))
                    {
                        city = cities.FirstOrDefault(c => c.StateId == state.StateId);
                        if (city == null)
                        {
                            city = cities.First();
                        }
                    }
                    else
                    {
                        return (false, _localizer["CityNotFound"] + $" - Row {rowNumber}: City Code '{cityCode}' not found in database.");
                    }

                    // Create Bank entity
                    Bank bank = new()
                    {
                        BankSysCode = bankCode,
                        BankName = bankName,
                        IFSCCode = ifscCode,
                        BranchAddress = branchAddress,
                        CityId = city.CityId,
                        StateId = state.StateId,
                        Createdby = currentUser,
                        CreatedOn = now,
                        IsActive = true,
                        IsDeleted = false
                    };

                    banksToAdd.Add(bank);
                    existingIFSCCodes.Add(ifscCode.ToUpper());
                    existingBankCodes.Add(bankCode.ToUpper());
                    existingBankNames.Add(bankName.ToUpper());
                }

                // Bulk insert all banks
                if (banksToAdd.Any())
                {
                    _bankRepository.AddRange(banksToAdd);
                    await _bankRepository.Save();
                }

                return (true, _localizer["FileUpload"] + $" - {banksToAdd.Count} bank(s) imported successfully.");
            }
        }

        #region Private Method
        /// <summary>
        /// Method for Validate Bank Data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<BaseViewModel> ValidateBankData(BankViewModel model)
        {
            BaseViewModel baseViewModel = new();

            // Check for duplicate IFSC Code
            if (!string.IsNullOrWhiteSpace(model.IFSCCode))
            {
                var isDuplicateIFSC = await _bankRepository.VerifyBankSysCode(model.IFSCCode, model.Id);
                if (isDuplicateIFSC)
                {
                    baseViewModel.StatusMessage = _localizer["DuplicateIFSCCode"];
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }
            }

            // Check for duplicate BankSysCode
            if (!string.IsNullOrWhiteSpace(model.BankSysCode))
            {
                var isDuplicateCode = await _bankRepository.VerifyBankSysCode(model.BankSysCode, model.Id);
                if (isDuplicateCode)
                {
                    baseViewModel.StatusMessage = _localizer["DuplicateBankSysCode"];
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }
            }

            // Check if StateId exists
            if (model.StateId.HasValue && model.StateId.Value > 0)
            {
                var stateExists = await _stateRepository.GetById(model.StateId.Value) != null;
                if (!stateExists)
                {
                    baseViewModel.StatusMessage = _localizer["StateNotFound"];
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }
            }

            // Check if CityId exists
            if (model.CityId.HasValue && model.CityId.Value > 0)
            {
                var cityExists = await _cityRepository.GetById(model.CityId.Value) != null;
                if (!cityExists)
                {
                    baseViewModel.StatusMessage = _localizer["CityNotFound"];
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }
            }

            return baseViewModel;
        }

        #endregion
    }
}
