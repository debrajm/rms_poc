using System.Globalization;
using System.Net;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class LocationService : ILocationService
    {
        private readonly IConfiguration _configuration;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ISignedInUserService _signedInUserService;
        protected readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly ICountryRepository _countryRepository;
        private readonly IStateRepository _stateRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IStreetRepository _streetRepository;

        public LocationService(IConfiguration configuration, IStringLocalizer<SharedResource> localizer, ISignedInUserService signedInUserService,
            IGeneticDataProcessService genericMethodUtility, ICountryRepository countryRepository, IStateRepository stateRepository, ICityRepository cityRepository, IStreetRepository streetRepository)
        {
            _configuration = configuration;
            _localizer = localizer;
            _signedInUserService = signedInUserService;
            _genericMethodUtility = genericMethodUtility;
            _countryRepository = countryRepository;
            _stateRepository = stateRepository;
            _cityRepository = cityRepository;
            _streetRepository = streetRepository;
        }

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

                List<Country> dbCountry = await _countryRepository.GetAllCountries();
                List<State> dbState = await _stateRepository.GetAllStates();
                List<City> dbCity = await _cityRepository.GetAllCities();
                List<Street> dbStreet = await _streetRepository.GetAllStreets();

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

                    Country? country = dbCountry.FirstOrDefault(x => string.Equals(x.CountryName, countryName, StringComparison.OrdinalIgnoreCase));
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
                        _countryRepository.Add(country);
                        await _countryRepository.Save();
                    }

                    State? state = dbState.FirstOrDefault(x => string.Equals(x.StateName, stateName) && string.Equals(x.StateCode, stateCode));
                    if (state == null)
                    {
                        state = new State
                        {
                            StateName = stateName,
                            StateCode = stateCode,
                            Country = country,
                            Createdby = _signedInUserService.CurrentUserName(),
                            CreatedOn = now,
                            IsActive = true,
                            IsDeleted = false
                        };
                        _stateRepository.Add(state);
                        await _stateRepository.Save();
                    }

                    City? city = dbCity.FirstOrDefault(x => string.Equals(x.CityName, cityName) && string.Equals(x.CityCode, cityCode));
                    if (city == null)
                    {
                        city = new City
                        {
                            CityName = cityName,
                            CityCode = cityCode,
                            State = state,
                            Createdby = _signedInUserService.CurrentUserName(),
                            CreatedOn = now,
                            IsActive = true,
                            IsDeleted = false
                        };
                        _cityRepository.Add(city);
                        await _cityRepository.Save();
                    }

                    Street? street = dbStreet.FirstOrDefault(x => string.Equals(x.StreetName, streetName) && string.Equals(x.StreetCode, streetCode));
                    if (street == null)
                    {
                        street = new Street
                        {
                            StreetName = streetName,
                            StreetCode = streetCode,
                            City = city,
                            Createdby = _signedInUserService.CurrentUserName(),
                            CreatedOn = now,
                            IsActive = true,
                            IsDeleted = false
                        };
                        _streetRepository.Add(street);
                        await _streetRepository.Save();
                    }
                }
                return (true, _localizer["FileUpload"]);
            }
        }

        public async Task<(List<LocationViewModel> list, int total)> GetLocations(BaseSearchShortParams searchParam)
        {
            return await _streetRepository.GetLocations(searchParam);
        }

        public async Task<BaseViewModel> UpdateLocation(LocationViewModel requestBody)
        {
            BaseViewModel baseViewModel = new();
            DateTime now = DateTime.UtcNow;

            Street? street = await _streetRepository.GetById(requestBody.StreetId);
            if (street == null)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }
            street.StreetName = requestBody.StreetName;
            street.Updatedby = _signedInUserService.CurrentUserName();
            street.UpdatedOn = now;

            City? city = await _cityRepository.GetById(street.CityId ?? 0);
            if (city == null || city.CityCode != requestBody.CityCode)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }
            city.CityName = requestBody.CityName;
            city.Updatedby = _signedInUserService.CurrentUserName();
            city.UpdatedOn = now;

            State? state = await _stateRepository.GetById(city.StateId ?? 0);
            if (state == null || state.StateCode != requestBody.StateCode)
            {
                baseViewModel.StatusMessage = _localizer["NotFound"];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }
            state.StateName = requestBody.StateName;
            state.Updatedby = _signedInUserService.CurrentUserName();
            state.UpdatedOn = now;

            _streetRepository.Update(street);
            await _streetRepository.Save();

            _cityRepository.Update(city);
            await _cityRepository.Save();

            _stateRepository.Update(state);
            await _stateRepository.Save();

            baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            return baseViewModel;
        }
    }
}
