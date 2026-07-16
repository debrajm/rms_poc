using AutoMapper;
using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.NCMS;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.MappingWrapperService;
using EsaySoft.Rms.API.Service.IService.Master;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using EsaySoft.Rms.API.Utilities.Resources;
using EsaySoft.Rms.API.Utilities.Validation;
using EsaySoft.RMS.Api.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.Collections.Concurrent;
using System.Data;
using System.Globalization;
using System.Linq.Expressions;
using System.Net;
using System.Text.Json;
using System.Transactions;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ConsumerService : IConsumerService
    {
        private readonly IConsumerRepository _consumerRepository;
        private readonly IConsumerTariffCategorySupplyTypeRepository _consumerTariffCategorySupplyTypeRepository;
        private readonly IConsumerImportDumpRepository _consumerImportDumpRepository;
        private readonly IConsumerImportValidationInfoRepository _consumerImportValidationInfoRepository;
        private readonly IErrorLogInfoRepository _errorLogInfoRepository;
        private readonly IAdminHierarchyRepository _adminHierarchyRepository;
        private readonly IPersonRepository _personRepository;
        private readonly IMeterRepository _meterRepository;
        private readonly IConsumerMeterInstallationInfoRepository _consumerMeterInstallationInfoRepository;
        private readonly IConsumerSupplyInfoRepository _consumerSupplyInfoRepository;
        private readonly IConsumerWiseMeterRepository _consumerWiseMeterRepository;
        private readonly IBillingGroupRepository _billingGroupRepository;
        private readonly ITariffCategoryRepository _tariffcategoryRepository;
        private readonly ILookupService _lookupService;
        private readonly ISupplyTypeRepository _supplyTypeRepository;
        private readonly IBillingCycleRepository _billingCycleRepository;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly EsaysoftRmsContext _context;
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IConfiguration _configuration;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly ISignedInUserService _signedInUserService;
        private readonly IMeterReadingRepository _meterReadingRepository;
        private readonly IFinancialYearService _financialYearService;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConsumerConnectionHistoryRepository _consumerConnectionHistory;
        private readonly IConsumerInfoMappingService _consumerInfoMappingService;
        private readonly IConsumerBankInfoRepository _consumerBankInfoRepository;
        private readonly IApplicationRepository _applicationRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IStateRepository _stateRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IStreetRepository _streetRepository;
        private readonly IConsumerNoGenerationService _consumerNoGenerationService;
        private readonly IConsumerTransferInfoRepository _consumerTransferInfoRepository;
        private readonly IBillingGroupMappingRepository _billingGroupMappingRepository;

        public ConsumerService(IConsumerRepository consumerRepository, IConsumerTariffCategorySupplyTypeRepository consumerTariffCategorySupplyTypeRepository,
            IConsumerImportDumpRepository consumerImportDumpRepository, IConsumerImportValidationInfoRepository importValidationInfoRepository,
            IErrorLogInfoRepository errorLogInfoRepository, IAdminHierarchyRepository adminHierarchyRepository, IPersonRepository personRepository,
            IMeterRepository meterRepository, IConsumerMeterInstallationInfoRepository consumerMeterInstallationInfoRepository,
            IConsumerSupplyInfoRepository consumerSupplyInfo, IConsumerWiseMeterRepository consumerWiseMeterRepository,
            IBillingGroupRepository billingGroupRepository, ITariffCategoryRepository tariffcategoryRepository, ILookupService lookupService,
            ISupplyTypeRepository supplyTypeRepository, IBillingCycleRepository billingCycleRepository, IMapper mapper, IStringLocalizer<SharedResource> localizer,
            EsaysoftRmsContext context, EsaysoftRmsContext dbContext, IConfiguration configuration, IGeneticDataProcessService genericMethodUtility, ISignedInUserService signedInUserService,
            IMeterReadingRepository meterReadingRepository, IFinancialYearService financialYearService, IServiceProvider serviceProvider, IConsumerConnectionHistoryRepository consumerConnectionHistory,
            IConsumerInfoMappingService consumerInfoMappingService, IConsumerBankInfoRepository consumerBankInfoRepository, IApplicationRepository applicationRepository,
            ICountryRepository countryRepository, IStateRepository stateRepository, ICityRepository cityRepository, IStreetRepository streetRepository, IBillingGroupMappingRepository billingGroupMappingRepository,
            IConsumerNoGenerationService consumerNoGenerationService, IConsumerTransferInfoRepository consumerTransferInfoRepository)
        {
            _consumerRepository = consumerRepository;
            _consumerTariffCategorySupplyTypeRepository = consumerTariffCategorySupplyTypeRepository;
            _consumerImportDumpRepository = consumerImportDumpRepository;
            _consumerImportValidationInfoRepository = importValidationInfoRepository;
            _errorLogInfoRepository = errorLogInfoRepository;
            _adminHierarchyRepository = adminHierarchyRepository;
            _personRepository = personRepository;
            _meterRepository = meterRepository;
            _consumerMeterInstallationInfoRepository = consumerMeterInstallationInfoRepository;
            _consumerSupplyInfoRepository = consumerSupplyInfo;
            _consumerWiseMeterRepository = consumerWiseMeterRepository;
            _billingGroupRepository = billingGroupRepository;
            _tariffcategoryRepository = tariffcategoryRepository;
            _lookupService = lookupService;
            _supplyTypeRepository = supplyTypeRepository;
            _billingCycleRepository = billingCycleRepository;
            _mapper = mapper;
            _localizer = localizer;
            _context = context;
            _dbContext = dbContext;
            _configuration = configuration;
            _genericMethodUtility = genericMethodUtility;
            _signedInUserService = signedInUserService;
            _meterReadingRepository = meterReadingRepository;
            _financialYearService = financialYearService;
            _serviceProvider = serviceProvider;
            _consumerConnectionHistory = consumerConnectionHistory;
            _consumerInfoMappingService = consumerInfoMappingService;
            _consumerBankInfoRepository = consumerBankInfoRepository;
            _applicationRepository = applicationRepository;
            _countryRepository = countryRepository;
            _stateRepository = stateRepository;
            _cityRepository = cityRepository;
            _streetRepository = streetRepository;
            _consumerNoGenerationService = consumerNoGenerationService;
            _consumerTransferInfoRepository = consumerTransferInfoRepository;
            _billingGroupMappingRepository = billingGroupMappingRepository;
        }

        public async Task<List<ConsumerInfoViewModel>> ConsumerInfoByBillGrpId(int billGrpId, BaseSearchShortParams paramsObj)
        {
            return await _consumerRepository.ConsumerInfoByBillGrpId(billGrpId, paramsObj);
        }

        public async Task<int> SaveConsumerTariffSupplyType(ConsumerTariffMappingParams consumerTariffMap)
        {
            if (consumerTariffMap.BillGrpId > 0 && consumerTariffMap.TariffCategoryId > 0)
            {
                BaseSearchShortParams paramsObj = new BaseSearchShortParams();

                var consumerInfo = await _consumerRepository.ConsumerInfoByBillGrpId(consumerTariffMap.BillGrpId, paramsObj);

                if (consumerInfo != null && consumerInfo.Count > 0)
                {
                    foreach (var consumer in consumerInfo)
                    {
                        Consumertariffcategorysupplytype consumerTariff = new Consumertariffcategorysupplytype();
                        consumerTariff.Consumerid = consumer.ConsumerId;
                        consumerTariff.Supplytypeid = consumerTariffMap.SupplyTypeId;
                        consumerTariff.Tariffcategoryid = consumerTariffMap.TariffCategoryId;
                        consumerTariff.Createdby = _signedInUserService.CurrentUserName();

                        var consumermappingchk = await _consumerTariffCategorySupplyTypeRepository.GetConsumertariffcategorysupplytypeByConsumerId(consumer.ConsumerId);

                        if (consumermappingchk != null)
                        {
                            consumerTariff.Consumertariffcategorysupplytypeid = consumermappingchk.Consumertariffcategorysupplytypeid;
                            _consumerTariffCategorySupplyTypeRepository.Update(consumerTariff);
                        }
                        else
                            _consumerTariffCategorySupplyTypeRepository.Add(consumerTariff);
                        await _consumerTariffCategorySupplyTypeRepository.Save();

                    }
                }
            }
            return consumerTariffMap.TariffCategoryId;
        }

        public async Task<List<ConsumerImportDumpViewModel>> GetInvalidRecordLists(BaseSearchShortParams searchParam)
        {
            return await _consumerImportDumpRepository.GetInvalidRecordLists(searchParam);
        }

        public async Task<int> ConsumerDumpDataInsertion(CancellationToken cancellationToken = default)
        {
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            string utilityType = textInfo.ToTitleCase(ServiceType.GAS.ToString().ToUpper()) + FileCategory.ConsumerData.ToString();
            // Preload reference data into memory once
            var adminHierarchyData = await _adminHierarchyRepository.GetAdminHierarchicalDataAll();
            var meterData = await _meterRepository.GetAllMeterDataForChecking();
            var billingGroups = await _billingGroupRepository.GetAllBillingGroup(new BaseSearchShortParams());
            var tariffCategories = await _tariffcategoryRepository.GetAllTariffCategory(new BaseSearchShortParams());
            var lookups = await _lookupService.GetLookupCategoryList(_configuration["Settings:ConsumerLookupCategory"] ?? "AREA_TYPE,METERLOCATION_TYPE_GAS,CONNECTIONSTATUS_TYPE_GAS,CONSUMER_TYPE_GAS,CONNECTION_TYPE_GAS,CATEGORY_TYPE_GAS,METER_BILL_TYPE,UNIT_TYPE,COMMUNICATION_TYPE");

            var supplyTypes = await _supplyTypeRepository.GetAllSupplyTypes();
            var billingCycles = await _billingCycleRepository.GetAllBillingCycles(new BaseSearchShortParams());

            List<Country> countries = await _countryRepository.GetAllCountries();
            List<State> states = await _stateRepository.GetAllStates();
            List<City> citys = await _cityRepository.GetAllCities();
            List<Street> streets = await _streetRepository.GetAllStreets();

            var batchSize = Convert.ToInt32(_configuration["Settings:BatchDataLimit"] ?? "10000");
            var buffer = new List<Person>(batchSize);
            var dumpIds = new List<long>(batchSize); // track processed dump IDs
            var dumpMeterIds = new List<string>(batchSize);
            int totalInserted = 0;
            (string consumerNo, string prefix, int currentNo) consumerNoData = (null, null, 0);
            var _min_serviceStartDate = await _dbContext.ConsumerImportDumps.MinAsync(s => s.ServiceStartDate ?? DateTime.UtcNow, cancellationToken);

            var dumps = await _dbContext.ConsumerImportDumps
                        .Where(a => a.Isvalidate == true && a.UtilityType == utilityType &&
                                    (a.Isprocess == (int)ProcessFlowType.Upload ||
                                    a.Isprocess == (int)ProcessFlowType.Modify) &&
                                    a.Isapprove == true)
                        .AsNoTracking()
                        .ToListAsync(cancellationToken);
            if (dumps == null || dumps.Count == 0)
                return 0;
            var _lastNo = await _consumerRepository.GetLastConsumerSerialNo();
            foreach (var dump in dumps)
            {
                // build mapping helpers
                int GetLookupId(string syscode) => string.IsNullOrEmpty(syscode) ? 0 : lookups.FirstOrDefault(l => l.Syscode == syscode)?.Id ?? 0;
                int GetAdminId(string code) => string.IsNullOrEmpty(code) ? 0 : adminHierarchyData.FirstOrDefault(a => a.Adminhierarchysyscode == code)?.Adminhierarchyid ?? 0;
                long GetBillingGroupId(string code) => string.IsNullOrEmpty(code) ? 0 : billingGroups.FirstOrDefault(b => b.Billinggroupsyscode == code)?.Billinggroupid ?? 0;
                int GetTariffId(string code) => string.IsNullOrEmpty(code) ? 0 : tariffCategories.FirstOrDefault(t => t.Tariffcategorysyscode == code)?.Tariffcategoryid ?? 0;
                int GetSupplyTypeId(string code) => string.IsNullOrEmpty(code) ? 0 : supplyTypes.FirstOrDefault(s => s.Supplytypesyscode == code)?.Supplytypeid ?? 0;
                long GetBillingCycleId(string code) => string.IsNullOrEmpty(code) ? 1 : billingCycles.FirstOrDefault(b => b.Billingcyclesyscode == code)?.Billingcycleid ?? 1;

                int? GetCountryId(string country) => countries.FirstOrDefault(c => string.Equals(c.CountryName, country, StringComparison.OrdinalIgnoreCase))?.CountryId;
                int? GetStateId(string state, int? countryId) => states.FirstOrDefault(s => s.CountyId == countryId && string.Equals(s.StateName, state, StringComparison.OrdinalIgnoreCase))?.StateId;
                int? GetCityId(string city, int? stateId) => citys.FirstOrDefault(c => c.StateId == stateId && string.Equals(c.CityName, city, StringComparison.OrdinalIgnoreCase))?.CityId;
                int? GetStreetId(string street, int? cityId) => streets.FirstOrDefault(s => s.CityId == cityId && string.Equals(s.StreetName, street, StringComparison.OrdinalIgnoreCase))?.StreetId;

                int? billingCountryId = GetCountryId(dump.BillingCountry ?? string.Empty);
                int? billingStateId = GetStateId(dump.BillingStateRegion ?? string.Empty, billingCountryId);
                int? billingCityId = GetCityId(dump.BillingDistrict ?? string.Empty, billingStateId);
                int? billingStreetId = GetStreetId(dump.BillingTownVillage ?? string.Empty, billingCityId);

                int? installationCountryId = GetCountryId(dump.InstallationCountry ?? string.Empty);
                int? installationStateId = GetStateId(dump.InstallationStateRegion ?? string.Empty, installationCountryId);
                int? installationCityId = GetCityId(dump.InstallationDistrict ?? string.Empty, installationStateId);
                int? installationStreetId = GetStreetId(dump.InstallationTownVillage ?? string.Empty, installationCityId);

                int Admin_Hierarchy_Id = GetAdminId(dump.OfficeCode ?? string.Empty);
                var meterId = meterData.FirstOrDefault(m => m.Meterid == dump.MSN)?.Id ?? 0;
                if (meterId == 0) continue;
                
                // Get New Consumer Number
                consumerNoData = await _consumerNoGenerationService.GenerateConsumerNo(Admin_Hierarchy_Id, _signedInUserService.CurrentCompanyId(), _signedInUserService.CurrentServiceId(),
                                                                                    _signedInUserService.CurrentUtilityId(), _lastNo);
                if (consumerNoData.consumerNo == null) return 0;

                var person = new Person
                {
                    Salutation = dump.Salutation ?? string.Empty,
                    FirstName = dump.FirstName ?? string.Empty,
                    LastName = dump.LastName ?? string.Empty,
                    FullName = dump.ConsumerName ?? string.Empty,
                    AddressLine1 = dump.BillingAddressLine1 ?? string.Empty,
                    AddressLine2 = dump.BillingAddressLine2 ?? string.Empty,
                    Landmark = dump.BillingLandmark,
                    PostalCode = dump.BillingPostCode ?? string.Empty,
                    TownVillage = dump.BillingTownVillage ?? string.Empty,
                    District = dump.BillingDistrict ?? string.Empty,
                    StateName = dump.BillingStateRegion ?? string.Empty,
                    CountryName = dump.BillingCountry ?? string.Empty,
                    MobileNo = dump.MobileNumber ?? string.Empty,
                    AlternateMobileNo = dump.AlternateMobileNumber,
                    PhoneNo = dump.LandlineNumber.ToString(),
                    EmailId = dump.EmailID,
                    AlternateEmailId = dump.AlternateEmailID,
                    CountryId = billingCountryId,
                    StateId = billingStateId,
                    CityId = billingCityId,
                    StreetId = billingStreetId,
                    Consumers = new List<Consumer>()
                };

                var consumer = new Consumer
                {
                    Prvconsumerid = dump.ConsumerId,
                    ConsumerNo = consumerNoData.consumerNo,
                    ConsumerNoPrefix = consumerNoData.prefix,
                    ConsumerSequenceNo = consumerNoData.currentNo,
                    LegacyConsumerCode = dump.LegacyConsumerCode,
                    Fullname = dump.ConsumerName,
                    Accountno = "",
                    Latitude = dump.Lattitude,
                    Longitude = dump.Longitude,
                    Adminhierarchyid = Admin_Hierarchy_Id,
                    Connectiontype = dump.ConnectionType,
                    Billinggroupid = (int)GetBillingGroupId(dump.BillingGroup ?? string.Empty),
                    Billingcycleid = (int)GetBillingCycleId(dump.BillCycle ?? string.Empty),
                    BillDay = string.IsNullOrEmpty(dump.BillDay) ? 0 : int.Parse(dump.BillDay),
                    Meterid = dump.MSN ?? string.Empty,
                    Initialmeterunits = 0,
                    IsActive = true,
                    AreaTypeid = GetLookupId(dump.AreaType ?? string.Empty),
                    IsPublish = true,
                    ConsumerStatus = (int)ConsumerStatusEnum.Active,
                    BillPrintRequired = true,
                    ConsumerMeterInstallationInfos = new List<ConsumerMeterInstallationInfo>
                    {
                        new ConsumerMeterInstallationInfo
                        {
                            MeterId = meterId,
                            AddressLine1 = dump.InstallationAddressLine1 ?? string.Empty,
                            AddressLine2 = dump.InstallationAddressLine2?? string.Empty,
                            Landmark = dump.InstallationLandmark,
                            PostalCode = dump.InstallationPostCode ?? string.Empty,
                            TownVillage = dump.InstallationTownVillage ?? string.Empty,
                            District = dump.InstallationDistrict ?? string.Empty,
                            StateName = dump.InstallationStateRegion ?? string.Empty,
                            CountryName = dump.InstallationCountry ?? string.Empty,
                            CountryId = installationCountryId,
                            StateId = installationStateId,
                            CityId = installationCityId,
                            StreetId = installationStreetId,
                            PremiseId = "PI" + consumerNoData.consumerNo
                        }
                    },
                    ConsumerSupplyInfos = new List<ConsumerSupplyInfo>
                    {
                        new ConsumerSupplyInfo
                        {
                            ConnectionTypeId = GetSupplyTypeId(dump.ConnectionType ?? string.Empty),
                            VoltageLevel = dump.VoltageLevel,
                            TariffId = GetTariffId(dump.TariffCode ?? string.Empty),
                            CategoryId = GetLookupId(dump.Category ?? string.Empty),
                            Classification = dump.Classification,
                            PaymentTypeId = GetLookupId(dump.PaymentType ?? string.Empty),
                            ConnectionStatusId = GetLookupId(dump.ConnectionStatus ?? string.Empty),
                            SanctionedLoad = string.IsNullOrEmpty(dump.SanctionedLoad) ? 0 : Convert.ToDecimal(dump.SanctionedLoad),
                            ConnectedLoad = string.IsNullOrEmpty(dump.ConnectedLoad) ? 0 : Convert.ToDecimal(dump.ConnectedLoad),
                            ContractDemand = string.IsNullOrEmpty(dump.ContractDemand) ? 0 : Convert.ToDecimal(dump.ContractDemand),
                            LoadTypeId = GetLookupId(dump.LoadType ?? string.Empty),
                            MeterLocationid = GetLookupId(dump.MeterLocation ?? string.Empty),
                            ConnectedCTRatio = dump.ConnectedCTRatio ?? 0,
                            ConnectedPTRatio = dump.ConnectedPTRatio ?? 0,
                            ConnectedTo = dump.ConnectedTo ?? string.Empty,
                            ServiceStartDate = dump.ServiceStartDate ?? DateTime.UtcNow,
                            TariffApplicableOn = dump.ServiceStartDate ?? DateTime.UtcNow
                        }
                    },
                    ConsumerWiseMeters = new List<ConsumerWiseMeter>
                    {
                        new ConsumerWiseMeter
                        {
                            MeterId = meterId,
                            MeterNo = dump.MSN ?? string.Empty,
                            ConnectionType = dump.ConnectionType,
                            Dtno = dump.DTRegulatorCode,
                            Connectionload = string.IsNullOrEmpty(dump.ConnectedLoad) ? 0 : Convert.ToDecimal(dump.ConnectedLoad),
                            Sanctionload = string.IsNullOrEmpty(dump.SanctionedLoad) ? 0 : Convert.ToDecimal(dump.SanctionedLoad),
                            InitialmMeterunits = 100,
                            LastMeterReadingUnit = 0,
                            Phase = dump.Phase,
                            MF = (int)(dump.MF ?? 0),
                            CTRatio = (int)(dump.MeterCTRatio ?? 0),
                            PTRatio = (int)(dump.MeterPTRatio ?? 0),
                            NetMeter = dump.NetMeter?.ToLower() == "yes",
                            MeterInstallDate = dump.MeterInstallDate ?? DateTime.UtcNow,
                            MeterLastUsedDate = DateTime.UtcNow,
                            IsActiveMeter = true
                        }
                    },
                    Consumertariffcategorysupplytypes = new List<Consumertariffcategorysupplytype>
                    {
                        new Consumertariffcategorysupplytype
                        {
                            Supplytypeid = GetSupplyTypeId(dump.ConnectionType ?? string.Empty),
                            Tariffcategoryid = GetTariffId(dump.TariffCode ?? string.Empty),
                            Createdby = _signedInUserService.CurrentUserName()
                        }
                    },
                    ConsumerConnectionHistories = new List<ConsumerConnectionHistory>
                    {
                        new ConsumerConnectionHistory
                        {
                           ConnectionStatusId = (int)ConsumerStatusEnum.Active,
                           FromDate =dump.ServiceStartDate ?? DateTime.UtcNow,
                           CreatedOn = DateTime.UtcNow,
                           Createdby = _signedInUserService.CurrentUserName()
                        }
                    }
                };

                person.Consumers.Add(consumer);
                buffer.Add(person);
                dumpIds.Add(dump.Id);
                dumpMeterIds.Add(dump.MSN ?? string.Empty);

                _lastNo = consumerNoData.currentNo;
                // once batch is full → insert + save
                if (buffer.Count >= batchSize)
                {
                    using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                    await _personRepository.BulkInsertAsync(buffer, new BulkConfig { IncludeGraph = true, BatchSize = batchSize }, cancellationToken);
                    //update Consumer import dump status
                    await _context.ConsumerImportDumps
                        .Where(d => dumpIds.Contains(d.Id))
                        .ExecuteUpdateAsync(s => s
                            .SetProperty(x => x.Isprocess, _ => (int)ProcessFlowType.Processed)
                            .SetProperty(x => x.Isapprove, _ => true),
                            cancellationToken);

                    //update meter status
                    await _context.Meters
                        .Where(m => dumpMeterIds.Contains(m.Meterid))
                        .ExecuteUpdateAsync(s => s
                            .SetProperty(mtr => mtr.Status, _ => (int)MeterStatus.INSTALLED),
                            cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    totalInserted += buffer.Count;
                    buffer.Clear(); // free memory
                    dumpIds.Clear();
                    await transaction.DisposeAsync();
                }
            }

            // final flush
            if (buffer.Count > 0)
            {
                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                //Bulk insert in consumer
                await _personRepository.BulkInsertAsync(buffer, new BulkConfig { IncludeGraph = true, BatchSize = batchSize }, cancellationToken);

                //update consumer import dump status
                await _context.ConsumerImportDumps
                    .Where(d => dumpIds.Contains(d.Id))
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.Isprocess, _ => (int)ProcessFlowType.Processed)
                        .SetProperty(x => x.Isapprove, _ => true),
                        cancellationToken);

                //update meter status
                await _context.Meters
                    .Where(m => dumpMeterIds.Contains(m.Meterid))
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(mtr => mtr.Status, _ => (int)MeterStatus.INSTALLED),
                        cancellationToken);

                await transaction.CommitAsync(cancellationToken);
                totalInserted += buffer.Count;
                await transaction.DisposeAsync();
            }

            // TRUNCATE after final successful commit
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM master.consumer_import_dump where is_process = {0}", (int)ProcessFlowType.Processed);
            _ = Task.Run(async () =>
            {
                using var scope = _serviceProvider.CreateScope();
                var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                await financialYearService.UpdateFinyearMonthStatus(false, null, _min_serviceStartDate);
            });
            return totalInserted;
        }

        public async Task<int> ConsumerDumpDataApproval()
        {
            string utilityType = _signedInUserService.CurrentUtilityName().ToUpper();
            string FileUtilityType = utilityType + FileCategory.ConsumerData.ToString();
            List<ConsumerImportDump> lstConsumerDump = await _consumerImportDumpRepository.GetValidateConsumerDataFromDump(FileUtilityType);

            if (lstConsumerDump != null && lstConsumerDump.Count > 0)
            {
                foreach (var coninfo in lstConsumerDump)
                {
                    coninfo.Isapprove = true;
                }
                await _consumerImportDumpRepository.BulkUpdateAsync(lstConsumerDump); //For Bulk update
                return 1;
            }
            return 0;
        }

        public async Task<ConsumerInfoValidationStatus> ConsumerDumpDataChecking()
        {
            var validationStatus = new ConsumerInfoValidationStatus();
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            string utilityType = textInfo.ToTitleCase(ServiceType.GAS.ToString().ToLower());
            int batchSize = Convert.ToInt32(_configuration["Settings:BatchDataLimit"] ?? "10000");

            // Step 1: Clear previous validation logs
            await _consumerImportValidationInfoRepository.DeleteAll();

            // Step 2: Load dump data
            var lstConsumerDump = await _consumerImportDumpRepository.GetConsumerDataFromDump();
            validationStatus.TotalRecord = lstConsumerDump.Count;

            if (!lstConsumerDump.Any())
                return validationStatus;

            // Step 3: Preload lookup & reference data
            var lookupData = await _lookupService.GetLookupCategoryList(_configuration["Settings:ConsumerLookupCategory"] ?? "AREA_TYPE,METERLOCATION_TYPE_GAS,CONNECTIONSTATUS_TYPE_GAS,CONSUMER_TYPE_GAS,CONNECTION_TYPE_GAS,CATEGORY_TYPE_GAS,METER_BILL_TYPE,UNIT_TYPE,COMMUNICATION_TYPE");
            var lookupDict = lookupData.GroupBy(x => x.Syscode?.Trim() ?? "").ToDictionary(x => x.Key, x => x.First().Id, StringComparer.OrdinalIgnoreCase);

            // Admin Hierarchy
            var lstAdm = await _adminHierarchyRepository.GetAdminHierarchicalDataAll();
            var adminDict = lstAdm
                  .ToDictionary(x => x.Adminhierarchysyscode?.Trim() ?? "",
                  x => (object)x, StringComparer.OrdinalIgnoreCase); // force value to object

            // Billing Group
            var bilgrp = await _billingGroupRepository.GetAllBillingGroup(new BaseSearchShortParams());
            var billGrpDict = bilgrp
                  .ToDictionary(x => x.Billinggroupsyscode?.Trim() ?? "",
                  x => (object)x, StringComparer.OrdinalIgnoreCase);

            // Tariff Category
            var tariffCat = await _tariffcategoryRepository.GetAllTariffCategory(new BaseSearchShortParams());
            var tariffCatDict = tariffCat
                  .ToDictionary(x => x.Tariffcategorysyscode?.Trim() ?? "",
                  x => (object)x, StringComparer.OrdinalIgnoreCase);

            // Preload BillingGroup Mapping for all BillingGroupIds used in dump
            var billingGroupIds = lstConsumerDump
                .Where(x => !string.IsNullOrWhiteSpace(x.BillingGroup))
                .Select(x => x.BillingGroup.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Where(code => billGrpDict.ContainsKey(code))
                .Select(code => ((BillingGroupViewModel)billGrpDict[code]).Billinggroupid)
                .Distinct()
                .ToList();

            var billingGroupMappings = new List<BillingGroupMappingInfoViewModel>();

            foreach (int id in billingGroupIds)
            {
                var mappings = await _billingGroupMappingRepository
                    .GetBillingGroupMappingByBillingGroupId(id);

                if (mappings != null)
                    billingGroupMappings.AddRange(mappings);
            }

            // Billing Group Mapping dictionary
            var billingGroupMappingDict = billingGroupMappings
                .GroupBy(x => x.Billinggroupid)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToList()
                );

            var allMsns = lstConsumerDump.Select(x => x.MSN?.Trim()).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            var meters = await _meterRepository.GetMetersByIdsAsync(allMsns, utilityType);
            var meterDict = meters.ToDictionary(m => m.Meterid.Trim(), m => m, StringComparer.OrdinalIgnoreCase);

            var consumers = await _consumerRepository.GetAllConsumers();
            //var consumerCodeDict = consumers.Where(c => c.ConsumerNo != null).ToList().ToDictionary(m => m.ConsumerNo.ToString().Trim(), m => m, StringComparer.OrdinalIgnoreCase);
            var consumerLegacyCodeDict = consumers.Where(c => c.LegacyConsumerCode != null).ToList().ToDictionary(m => m.LegacyConsumerCode.ToString().Trim(), m => m, StringComparer.OrdinalIgnoreCase);

            List<Country> countries = await _countryRepository.GetAllCountries();
            List<State> states = await _stateRepository.GetAllStates();
            List<City> citys = await _cityRepository.GetAllCities();
            List<Street> streets = await _streetRepository.GetAllStreets();

            Dictionary<string, int> countryByName = countries.ToDictionary(c => c.CountryName ?? string.Empty, c => c.CountryId, StringComparer.OrdinalIgnoreCase);
            Dictionary<int, List<State>> statesByCountry = states.GroupBy(s => s.CountyId ?? 0).ToDictionary(g => g.Key, g => g.ToList());
            Dictionary<int, List<City>> citiesByState = citys.GroupBy(c => c.StateId ?? 0).ToDictionary(g => g.Key, g => g.ToList());
            Dictionary<int, List<Street>> streetsByCity = streets.GroupBy(s => s.CityId ?? 0).ToDictionary(g => g.Key, g => g.ToList());

            //Get Validated Msns
            var validatedMsns = (await _consumerRepository.GetAllValidatedMsns())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            //Get Assigned Msns
            var assignedMsns = (await _meterRepository.GetAllAssignedMsns())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            // Step 4: Parallel validation
            var logs = new ConcurrentBag<ConsumerImportValidationInfo>();
            var consumersToUpdate = new ConcurrentBag<ConsumerImportDump>();

            var decimalPattern = @"^\d{0,6}(\.\d{1,2})?$";
            var mobilePattern = @"^\d{10}$";
            var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            var landlinePattern = @"^\d+$";

            // Create validator
            var validator = new ConsumerDumpValidator(
                mobilePattern, landlinePattern, emailPattern, decimalPattern,
                lookupDict, adminDict, billGrpDict, tariffCatDict, billingGroupMappingDict,
                meterDict, assignedMsns, validatedMsns, consumerLegacyCodeDict,
                countryByName, statesByCountry, citiesByState, streetsByCity
            );

            Parallel.ForEach(lstConsumerDump, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, consumer =>
            {
                bool hasError = false;
                var rowLogs = new List<ConsumerImportValidationInfo>();

                void AddError(string prop, string msg)
                {
                    hasError = true;
                    rowLogs.Add(new ConsumerImportValidationInfo
                    {
                        ConsumerImportValidationInfoId = Guid.NewGuid().ToString(),
                        ConsumerImportDumpId = consumer.Id,
                        ValidationType = (int)ValidationType.Error,
                        PropertyName = prop,
                        Message = msg
                    });
                }

                // Run FluentValidation
                var result = validator.Validate(consumer);
                if (!result.IsValid)
                {
                    foreach (var error in result.Errors)
                    {
                        AddError(error.PropertyName, error.ErrorMessage);
                    }
                }

                if (hasError)
                {
                    consumer.Isprocess = (int)ProcessFlowType.Error;
                }
                else
                {
                    consumer.Isvalidate = true;
                }

                lock (consumersToUpdate) consumersToUpdate.Add(consumer); // To avoid thread collisions
                foreach (var log in rowLogs) logs.Add(log);
            });

            // Step 5: Bulk save
            using var transaction = await _context.Database.BeginTransactionAsync();
            var bulkConfig = new BulkConfig { BatchSize = batchSize };

            await _context.BulkUpdateAsync(consumersToUpdate.ToList(), bulkConfig);
            await _context.BulkInsertAsync(logs.ToList(), bulkConfig);
            await transaction.CommitAsync();

            validationStatus.InValidRecord = logs.Select(c => c.ConsumerImportDumpId).Distinct().ToList().Count;
            validationStatus.ValidRecord = validationStatus.TotalRecord - validationStatus.InValidRecord;

            return validationStatus;
        }

        public async Task<(List<ConsumerImportDumpDisplayViewModel> ImportDumpDataViewModel, int Total)> GetConsumerDataFromDumpAfterUpload(BaseSearchShortParams searchParam, int itype)
        {
            Expression<Func<ConsumerImportDump, bool>> ImportDumpPredicate = c => c.IsActive == true && c.IsDeleted == false;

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

            return await _consumerImportDumpRepository.GetConsumerDataFromDumpAfterUpload(ImportDumpPredicate, searchParam);
        }

        public async Task<ValidationCount> GetConsumerValidationCount()
        {
            return await _consumerImportDumpRepository.GetConsumerValidationCount();
        }

        public async Task<(List<ConsumerViewModel2> consumerList, int total)> GetConsumersByParam(BaseSearchShortParams paramsObj)
        {
            return await _consumerRepository.GetConsumersByParam(paramsObj);
        }
        public async Task<ConsumerDetails?> GetConsumerInfoByConsumerId(long consumerId)
        {
            return await _consumerRepository.GetConsumerInfoByConsumerId(consumerId);
        }

        public async Task<ConsumerInfoNewViewModel> GetConsumerByConsumerId(long consumerId)
        {
            return await _consumerRepository.GetConsumerByConsumerId(consumerId);
        }

        /// <summary>
        /// Method for Save or Update Consumer Information
        /// </summary>
        /// <param name="conVM"></param>
        /// <returns></returns>
        public async Task<BaseViewModel> ConsumerInfoSave(ConsumerInfoNewViewModel conVM)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            Meter? MeterDetail = null;

            if (conVM.ConSupplyInfoVM == null || conVM.ConSupplyInfoVM.ServiceStartDate == null)
            {
                baseViewModel.Data = conVM.ConsumerId;
                baseViewModel.StatusMessage = _localizer["FieldRequired", _localizer["ServiceStartDate"]];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            if (conVM.ConMtrVM == null)
            {
                baseViewModel.Data = conVM.ConsumerId;
                baseViewModel.StatusMessage = _localizer["FieldRequired", _localizer["MeterInstallDate"]];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            if (DateTime.SpecifyKind(conVM.ConMtrVM.MeterInstallDate, DateTimeKind.Utc) > DateTime.UtcNow)
            {
                baseViewModel.Data = conVM.ConsumerId;
                baseViewModel.StatusMessage = _localizer["FutureDate", _localizer["MeterInstallDate"]];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            if (DateTime.SpecifyKind(conVM.ConMtrVM.MeterInstallDate, DateTimeKind.Utc) > DateTime.SpecifyKind(conVM.ConSupplyInfoVM.ServiceStartDate.Value, DateTimeKind.Utc))
            {
                baseViewModel.Data = conVM.ConsumerId;
                baseViewModel.StatusMessage = _localizer["GreaterThan", _localizer["MeterInstallDate"], _localizer["ServiceStartDate"]];
                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                return baseViewModel;
            }

            if (conVM.ApplicationNumber != null && conVM.ApplicationNumber.Length > 0)
            {
                MeterDetail = await _meterRepository.GetMeterByMSN(conVM.Meterid);
                if (MeterDetail != null)
                {
                    conVM.ConMtrVM.MeterId = MeterDetail.Id;
                    conVM.ConMeterInfoVM.MeterId = MeterDetail.Id;
                    conVM.ConMtrVM.MF = MeterDetail.MF;
                }
            }

            long consumerId = 0;
            Consumer ConsumerInfo = await _consumerRepository.GetConsumerByMeterId(conVM.Meterid);

            if (ConsumerInfo != null)
                ConsumerInfo.ConsumerStatus = conVM.ConSupplyInfoVM.ConnectionStatusId;

            var meterlist = await _meterRepository.GetUnassignedMeterByMSN(conVM.Meterid);
            if (conVM != null)
            {

                if (conVM.ConsumerId == 0 && meterlist.Count() == 0)
                {
                    baseViewModel.Data = conVM.ConsumerId;
                    baseViewModel.StatusMessage = _localizer["MtrAlreadyAssign"];
                    baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                    return baseViewModel;
                }
                else if (conVM.ConsumerId > 0 && meterlist.Count() == 0 && ConsumerInfo?.ConsumerNo != conVM.ConsumerCode && ConsumerInfo?.Consumerid != conVM.ConsumerId)
                {
                    baseViewModel.Data = conVM.ConsumerId;
                    baseViewModel.StatusMessage = _localizer["MtrAlreadyAssign"];
                    baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                    return baseViewModel;
                }
                else
                {
                    using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        Person? person = await CreateOrUpdatePerson(conVM.PersonVM);

                        if (person != null)
                        {
                            person.GuardianName = conVM.GuardianName;
                            ConsumerSupplyInfo? consumerSupplyInfo = null;
                            var data = await CreateOrUpdateConsumer(conVM);
                            if (data.consumer != null && string.IsNullOrEmpty(data.consumer.ConsumerNo))
                            {
                                baseViewModel.Data = conVM.ConsumerId;
                                baseViewModel.StatusMessage = _localizer["ConsumerNoSetupNotFound"];
                                baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                                return baseViewModel;
                            }

                            Consumer? consumer = data.consumer;
                            if (consumer != null)
                                consumer.Fullname = person.FirstName + " " + person.LastName;

                            if (data.chnageStatus == true && conVM.ConsumerId > 0)
                            {
                                var _connectionData = await _consumerConnectionHistory.GetLatestConsumerConnectionStatus(conVM.ConsumerId);
                                if (_connectionData != null)
                                {
                                    _connectionData.ToDate = DateTime.SpecifyKind(DateTime.UtcNow.AddDays(-1), DateTimeKind.Utc);
                                    _connectionData.Updatedby = _signedInUserService.CurrentUserName();
                                    _connectionData.UpdatedOn = DateTime.UtcNow;
                                    _consumerConnectionHistory.Update(_connectionData);
                                }

                                var _newConnectionHistory = new ConsumerConnectionHistory()
                                {
                                    ConsumerId = conVM.ConsumerId,
                                    ConnectionStatusId = conVM.ConSupplyInfoVM.ConnectionTypeId,
                                    FromDate = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),
                                    ToDate = DateTime.SpecifyKind(new DateTime(9999, 12, 31), DateTimeKind.Utc),
                                    Remarks = null,
                                    Createdby = _signedInUserService.CurrentUserName(),
                                    CreatedOn = DateTime.UtcNow
                                };
                                _consumerConnectionHistory.Add(_newConnectionHistory);
                            }

                            if (consumer != null)
                            {
                                if (conVM.ConMtrVM != null && !string.IsNullOrEmpty(conVM.ConMtrVM.MeterNo))
                                {
                                    var meterDtl = await _meterRepository.GetAllMeterDataForChecking();
                                    int iMeter = meterDtl.Where(a => a.Meterid == conVM.ConMtrVM.MeterNo).Select(s => s.Id).FirstOrDefault();
                                    if (iMeter > default(int))
                                    {
                                        ConsumerMeterInstallationInfo? consumerMeterInstallationInfo = await CreateOrUpdateConsumerMeterInstallationInfo(conVM.ConMeterInfoVM);
                                        if (consumerMeterInstallationInfo != null)
                                        {
                                            consumerMeterInstallationInfo.PremiseId = "PI" + consumer.ConsumerNo;
                                            consumer.ConsumerMeterInstallationInfos = new List<ConsumerMeterInstallationInfo> { consumerMeterInstallationInfo };
                                        }
                                        ConsumerWiseMeter? consumerWiseMeter = await CreateOrUpdateConsumerConsumerWiseMeter(conVM.ConMtrVM);
                                        if (consumerWiseMeter != null)
                                            consumer.ConsumerWiseMeters = new List<ConsumerWiseMeter> { consumerWiseMeter };
                                    }

                                    string msn = await ChangeMeterStatus(iMeter);
                                }

                                if (conVM.ConSupplyInfoVM != null && conVM.ConSupplyInfoVM.ConnectionTypeId > default(int) && conVM.ConSupplyInfoVM.CategoryId > default(int))
                                {
                                    consumerSupplyInfo = await CreateOrUpdateConsumerSupplyInfo(conVM.ConSupplyInfoVM);
                                    if (consumerSupplyInfo != null)
                                        consumer.ConsumerSupplyInfos = new List<ConsumerSupplyInfo> { consumerSupplyInfo };
                                    if (consumer.Consumerid == 0)
                                    {
                                        consumer.ConsumerConnectionHistories = new List<ConsumerConnectionHistory>
                                            {
                                                new ConsumerConnectionHistory
                                                {
                                                    FromDate =consumerSupplyInfo.ServiceStartDate,
                                                    ConnectionStatusId = consumer.ConsumerStatus,
                                                    CreatedOn = DateTime.UtcNow,
                                                    Createdby = _signedInUserService.CurrentUserName()
                                                }
                                            };
                                    }
                                }

                                if (conVM.ConsumerBank != null && conVM.ConsumerBank.BankId > 0)
                                {
                                    ConsumerBankInfo? consumerBankInfo = await CreateOrUpdateConsumerBankInfo(conVM.ConsumerBank);
                                    if (consumerBankInfo != null)
                                        consumer.ConsumerBankInfos = new List<ConsumerBankInfo> { consumerBankInfo };
                                }

                                if (conVM.IsChangeOverConsumer == true && conVM.ChangeOverInfo != null && conVM.ChangeOverInfo.ConsumerTransferTypeId > 0 && conVM.ChangeOverInfo.UtilityCompanyId > 0)
                                {
                                    ConsumerTransferInfo? consumerTransferInfo = await CreateOrUpdateConsumerChangeOverInfo(conVM.ChangeOverInfo);
                                    if (consumerTransferInfo != null)
                                        consumer.ConsumerTransferInfos = new List<ConsumerTransferInfo> { consumerTransferInfo };
                                }

                                person.Consumers = new List<Consumer> { consumer };
                                if (consumer.Consumerid > 0)
                                {
                                    _personRepository.Update(person);
                                    baseViewModel.StatusMessage = _localizer["UpdateSuccess"];
                                }
                                else
                                {
                                    _personRepository.Add(person);
                                    baseViewModel.StatusMessage = string.Format(_localizer["ConsumerCreateSuccess"], consumer.ConsumerNo);
                                }
                                await _personRepository.Save();
                                await _consumerConnectionHistory.Save();
                                consumerId = consumer.Consumerid;
                            }

                            if (consumer != null && consumerSupplyInfo != null && conVM.ConSupplyInfoVM != null && !string.IsNullOrEmpty(conVM.ConSupplyInfoVM.ConnectionTypeDesc))
                            {
                                int supplyTypeId = await _supplyTypeRepository.GetIdBySysCode(conVM.ConSupplyInfoVM.ConnectionTypeDesc);

                                if (supplyTypeId > default(int) && consumerSupplyInfo.TariffId > default(int))
                                {
                                    await CreateOrUpdateConsumerTariffCategorySupplyType(consumer.Consumerid, supplyTypeId, consumerSupplyInfo.TariffId);
                                }
                            }

                            baseViewModel.Data = consumerId;
                            baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                            return baseViewModel;
                        }
                        transactionScope.Complete();

                    }
                }
            }

            _ = Task.Run(async () =>
            {
                using var scope = _serviceProvider.CreateScope();
                var financialYearService = scope.ServiceProvider.GetRequiredService<IFinancialYearService>();
                await financialYearService.UpdateFinyearMonthStatus(false, null, (DateTime)conVM.ConSupplyInfoVM.ServiceStartDate);
            });
            baseViewModel.Data = consumerId;
            baseViewModel.StatusMessage = _localizer["OperationFailed"];
            baseViewModel.StatusCode = HttpStatusCode.InternalServerError.ToString();
            return baseViewModel;
        }

        public async Task<BaseViewModel> ConsumerPublishSave(long consumerId, bool ispublish)
        {
            BaseViewModel baseViewModel = new BaseViewModel();
            Consumer objCon = await _consumerRepository.GetOnlyConsumers(consumerId);
            if (objCon != null)
            {
                objCon.IsPublish = ispublish;
                objCon.IsActive = ispublish;
                _consumerRepository.Update(objCon);
                await _consumerRepository.Save();
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
                baseViewModel.StatusMessage = _localizer["PublishSuccess"];
                return baseViewModel;
            }
            baseViewModel.StatusMessage = _localizer["OperationFailed"];
            baseViewModel.StatusCode = HttpStatusCode.InternalServerError.ToString();
            return baseViewModel;
        }

        public async Task<ConsumerImportDumpDisplayViewModel> GetConsumerDataByConsumerId(string consumerId)
        {
            ConsumerImportDumpDisplayViewModel objCon = await _consumerImportDumpRepository.GetConsumerDataByConsumerId(consumerId);

            return objCon;
        }

        public async Task<(List<ConsumerViewModel3>, int)> GetConsumers(BaseSearchShortParams searchParam)
        {
            var consumers = await _consumerRepository.GetConsumers(searchParam);
            var consumerViewModels = _mapper.Map<List<ConsumerViewModel3>>(consumers.Item1);
            return (consumerViewModels, consumers.Item2);
        }

        public async Task<FileResponse> ConsumerListExport(string exportType, BaseSearchShortParams paramsObj)
        {
            paramsObj.PageSize = default;
            paramsObj.PageNo = default;

            var (consumerList, total) = await _consumerRepository.GetConsumersByParam(paramsObj);
            string json = _localizer["ExportConsumerHeader"];
            Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (exportType.Equals(ExportType.Excel.ToString()))
            {
                byte[] byteArray = _genericMethodUtility.GenerateExcel(consumerList, _localizer["Consumer"], dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["Consumer"],
                    ContentType = _localizer["ContentTypeExcel"],
                    Extension = _localizer["ExtensionExcel"]
                };
            }
            else
            {
                byte[] byteArray = _genericMethodUtility.GenerateCsv(consumerList, dictionary, null);
                return new FileResponse
                {
                    ByteArray = byteArray,
                    FileName = _localizer["Consumer"],
                    ContentType = _localizer["ContentTypeCsv"],
                    Extension = _localizer["ExtensionCsv"],
                };
            }
        }

        public async Task<IList<TariffCateogryViewModelV2>> GetTariffCategoryBySupplyTypeAndCategory(int SupplyTypeId, long? CategoryId)
        {
            return await _consumerRepository.GetTariffCategoryBySupplyTypeAndCategory(SupplyTypeId, CategoryId);
        }

        public async Task<List<ConsumerValidationInfoViewModel>> GetConsumerValidationInfo()
        {
            return await _consumerRepository.GetConsumerValidationInfo();
        }

        /// <summary>
        /// Method to get consumer details by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerMeterViewModel?> GetConsumerInfoByConsumerNo(string consumerNo)
        {
            return await _consumerRepository.GetConsumerByConsumerNo(consumerNo);
        }

        /// <summary>
        /// Method for Save Consumer Meter Mapping Data
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<BaseViewModel> SaveConsumerMeterMappingData(ConsumerMeterViewModel viewModel)
        {
            BaseViewModel baseViewModel = new();
            var _consumer = await _consumerRepository.GetOnlyConsumers(viewModel.ConsumerId);
            var _consumerWiseMeter = await _consumerWiseMeterRepository.GetById(viewModel.ConsumerWiseMeterId);

            baseViewModel = await UpdateMeterData(viewModel);

            if (baseViewModel.StatusCode != HttpStatusCode.OK.ToString())
            {
                return baseViewModel;
            }
            else
            {
                _consumer.Meterid = viewModel.MeterNo;
                _consumer.Updatedby = _signedInUserService.CurrentUserName();
                _consumerRepository.Update(_consumer);
                await _consumerRepository.Save();

                _consumerWiseMeter.MeterNo = viewModel.MeterNo;
                _consumerWiseMeter.MeterOwnerType = (int)viewModel.MeterOwnerType;
                _consumerWiseMeter.Updatedby = _signedInUserService.CurrentUserName();
                _consumerWiseMeterRepository.Update(_consumerWiseMeter);
                await _consumerWiseMeterRepository.Save();

                if (viewModel.MeterReadingId != null && viewModel.MeterReadingId > 0 && viewModel.IsBillGenerated == false)
                {
                    var _meterReading = await _meterReadingRepository.GetById((long)viewModel.MeterReadingId);
                    if (_meterReading != null)
                    {
                        _meterReading.Metercurrreading = viewModel.CurrentReading;
                        _meterReading.Meterconsumeunits = (viewModel.CurrentReading - _meterReading.Meterpastreading) > 0 ? (viewModel.CurrentReading - _meterReading.Meterpastreading) : 0;
                        _meterReading.Updatedby = _signedInUserService.CurrentUserName();
                        _meterReadingRepository.Update(_meterReading);
                        await _meterReadingRepository.Save();
                    }
                }
            }

            return baseViewModel;
        }

        #region Private Methods
        /// <summary>
        /// Method to Update Meter Status
        /// </summary>
        /// <param name="oldMeterNo"></param>
        /// <param name="newMeterNo"></param>
        /// <returns></returns>
        private async Task<BaseViewModel> UpdateMeterData(ConsumerMeterViewModel viewModel)
        {
            BaseViewModel baseViewModel = new();
            var _meter = await _meterRepository.GetById(viewModel.MeterId);

            if (_meter.Meterserialno.ToLower() != viewModel.MeterNo.ToLower())
            {
                var _dataCheck = await _meterRepository.GetMeterByMSN(viewModel.MeterNo);
                if (_dataCheck != null && _dataCheck.Id > 0 && _dataCheck.Id != viewModel.MeterId)
                {
                    baseViewModel.Data = 0;
                    baseViewModel.StatusMessage = _localizer["MeterNoExists"];
                    baseViewModel.StatusCode = HttpStatusCode.BadRequest.ToString();
                    return baseViewModel;
                }
            }

            if (_meter != null)
            {
                _meter.Meterserialno = viewModel.MeterNo;
                _meter.Phase = viewModel.Phase;
                _meter.Displaydigit = viewModel.Displaydigit;
                _meter.Metermanufacturename = viewModel.MeterMake;
                _meter.MF = viewModel.MF;
                _meter.MeterCategory = viewModel.MeterCategory ?? (int)MeterCategoryTypeEnum.Conventional_Meter;
                _meter.Updatedby = _signedInUserService.CurrentUserName();
                _meterRepository.Update(_meter);
                await _meterRepository.Save();

                baseViewModel.Data = viewModel.MeterId;
                baseViewModel.StatusMessage = _localizer["SaveSuccess"];
                baseViewModel.StatusCode = HttpStatusCode.OK.ToString();
            }
            return baseViewModel;
        }

        private async Task<(Consumer? consumer, bool chnageStatus)> CreateOrUpdateConsumer(ConsumerInfoNewViewModel consumerVM)
        {
            Consumer? consumer;
            (string consumerNo, string prefix, int currentNo) consumerNoData = (null, null, 0);
            bool statusChanged = false;

            if (consumerVM.ConsumerId > default(int))
            {
                consumer = await _consumerRepository.GetOnlyConsumers(consumerVM.ConsumerId);
                if (consumer != null && consumer.ConsumerStatus != consumerVM.ConSupplyInfoVM.ConnectionStatusId)
                {
                    consumer.StatusChangeDate = DateTime.UtcNow;
                    statusChanged = true;
                }
                if (consumer == null)
                {
                    return (null, false);
                }
                consumer.ConsumerStatus = consumerVM.ConSupplyInfoVM.ConnectionStatusId;
                _consumerRepository.Update(consumer);
            }
            else
            {
                consumer = new Consumer();
                if (string.IsNullOrEmpty(consumerVM.ConsumerNo))
                {
                    consumerNoData = await GetNewConsumerNo(consumerVM.Adminhierarchyid);
                    if (consumerNoData.consumerNo == null)
                    {
                        return (null, false);
                    }
                }
                consumer.ConsumerStatus = (int)ConsumerStatusEnum.Active;
                consumer.ConsumerStatus = consumerVM.ConSupplyInfoVM.ConnectionStatusId;
                consumerVM.ConsumerNo = consumerNoData.consumerNo;
                consumerVM.ConsumerNoPrefix = consumerNoData.prefix;
                consumerVM.ConsumerSequenceNo = consumerNoData.currentNo;
                _consumerRepository.Add(consumer);
            }

            consumer = _mapper.Map(consumerVM, consumer);
            if (consumer.ApplicantType == 0)
                consumer.ApplicantType = (int)ApplicantTypeEnum.Owner;

            if (consumerVM.ChangeOverInfo != null && consumerVM.ChangeOverInfo.ConsumerTransferTypeId > 0)
            {
                consumer.ConsumerTransferTypeId = consumerVM.ChangeOverInfo.ConsumerTransferTypeId;
                consumer.ConsumerTransferDate = consumerVM.ChangeOverInfo.TransferEndDate;
            }
            return (consumer, statusChanged);
        }

        private async Task<Person?> CreateOrUpdatePerson(PersonViewModel personVM)
        {
            Person? person;
            if (personVM == null)
                return null;

            if (personVM.PersonId > default(long))
            {
                person = await _personRepository.GetById(personVM.PersonId);
                if (person == null)
                {
                    return null;
                }
            }
            else
            {
                person = new Person();
            }
            person = _mapper.Map(personVM, person);

            return person;
        }

        private async Task<ConsumerMeterInstallationInfo?> CreateOrUpdateConsumerMeterInstallationInfo(ConsumerMeterInstallationInfoViewModel consumerMeterInstallationVM)
        {
            ConsumerMeterInstallationInfo? consumerMeterInstallationInfo;
            if (consumerMeterInstallationVM == null)
                return null;

            if (consumerMeterInstallationVM.ConsumerMeterInstallationInfoId > default(long))
            {
                consumerMeterInstallationInfo = await _consumerMeterInstallationInfoRepository.GetById((int)consumerMeterInstallationVM.ConsumerMeterInstallationInfoId);
                if (consumerMeterInstallationInfo == null)
                {
                    return null;
                }
                _consumerMeterInstallationInfoRepository.Update(consumerMeterInstallationInfo);
            }
            else
            {
                consumerMeterInstallationInfo = new ConsumerMeterInstallationInfo();
                _consumerMeterInstallationInfoRepository.Add(consumerMeterInstallationInfo);
            }
            consumerMeterInstallationInfo = _mapper.Map(consumerMeterInstallationVM, consumerMeterInstallationInfo);

            return consumerMeterInstallationInfo;
        }

        private async Task<ConsumerSupplyInfo?> CreateOrUpdateConsumerSupplyInfo(ConsumerSupplyInfoViewModel consumerSupplyInfoViewModelVM)
        {
            ConsumerSupplyInfo? consumerSupplyInfo;

            if (consumerSupplyInfoViewModelVM.ConsumerSupplyInfoId > default(long))
            {
                consumerSupplyInfo = await _consumerSupplyInfoRepository.GetById(consumerSupplyInfoViewModelVM.ConsumerSupplyInfoId);
                if (consumerSupplyInfo == null)
                {
                    return null;
                }
                _consumerSupplyInfoRepository.Update(consumerSupplyInfo);
            }
            else
            {
                consumerSupplyInfo = new ConsumerSupplyInfo();
                _consumerSupplyInfoRepository.Add(consumerSupplyInfo);
            }
            consumerSupplyInfo = _mapper.Map(consumerSupplyInfoViewModelVM, consumerSupplyInfo);
            consumerSupplyInfo.ServiceStartDate = DateTime.SpecifyKind(consumerSupplyInfo.ServiceStartDate, DateTimeKind.Utc);
            consumerSupplyInfo.TariffApplicableOn = DateTime.SpecifyKind(consumerSupplyInfo.ServiceStartDate, DateTimeKind.Utc);

            return consumerSupplyInfo;
        }

        private async Task<ConsumerWiseMeter?> CreateOrUpdateConsumerConsumerWiseMeter(ConsumerWiseMeterViewModel consumerWiseMeterViewModelVM)
        {
            ConsumerWiseMeter? consumerWiseMeter;
            if (consumerWiseMeterViewModelVM.ConsumerWiseMeterId > default(int))
            {
                consumerWiseMeter = await _consumerWiseMeterRepository.GetById(consumerWiseMeterViewModelVM.ConsumerWiseMeterId);
                if (consumerWiseMeter == null)
                {
                    return null;
                }
                _consumerWiseMeterRepository.Update(consumerWiseMeter);
            }
            else
            {
                consumerWiseMeter = new ConsumerWiseMeter();
                _consumerWiseMeterRepository.Add(consumerWiseMeter);
            }
            consumerWiseMeter = _mapper.Map(consumerWiseMeterViewModelVM, consumerWiseMeter);
            consumerWiseMeter.InitialmMeterunits = consumerWiseMeterViewModelVM.InitialMeterUnit;
            if (consumerWiseMeter.MeterOwnerType == 0)
            {
                consumerWiseMeter.MeterOwnerType = (int)MeterOwnerTypeEnum.Nigam_Discom;
            }
            return consumerWiseMeter;
        }

        /// <summary>
        /// Method for Create or Update Consumer Bank Info
        /// </summary>
        /// <param name="consumerBankViewModel"></param>
        /// <returns></returns>
        private async Task<ConsumerBankInfo?> CreateOrUpdateConsumerBankInfo(ConsumerBankViewModel consumerBankViewModel)
        {
            ConsumerBankInfo? consumerBankInfo;
            if (consumerBankViewModel.Id > default(long))
            {
                consumerBankInfo = await _consumerBankInfoRepository.GetById(consumerBankViewModel.Id);
                if (consumerBankInfo == null)
                {
                    return null;
                }
                _consumerBankInfoRepository.Update(consumerBankInfo);
            }
            else
            {
                consumerBankInfo = new ConsumerBankInfo();
                _consumerBankInfoRepository.Add(consumerBankInfo);
            }
            consumerBankInfo = _mapper.Map(consumerBankViewModel, consumerBankInfo);
            consumerBankInfo.IsPrimary = true;
            return consumerBankInfo;
        }

        /// <summary>
        /// Method for Create or Update Consumer Change Over Info
        /// </summary>
        /// <param name="consumerTransferViewModel"></param>
        /// <returns></returns>
        private async Task<ConsumerTransferInfo?> CreateOrUpdateConsumerChangeOverInfo(ConsumerTransferInfoViewModel consumerTransferViewModel)
        {
            ConsumerTransferInfo? consumerTransferInfo;
            if (consumerTransferViewModel.Id > default(long))
            {
                consumerTransferInfo = await _consumerTransferInfoRepository.GetById(consumerTransferViewModel.Id);
                if (consumerTransferInfo == null)
                {
                    return null;
                }
                _consumerTransferInfoRepository.Update(consumerTransferInfo);
            }
            else
            {
                consumerTransferInfo = new ConsumerTransferInfo();
                _consumerTransferInfoRepository.Add(consumerTransferInfo);
            }
            consumerTransferInfo = _mapper.Map(consumerTransferViewModel, consumerTransferInfo);
            consumerTransferInfo.IsActive = true;
            consumerTransferInfo.IsDeleted = false;
            consumerTransferInfo.TransferFromDate = DateTime.SpecifyKind(consumerTransferViewModel.TransferFromDate, DateTimeKind.Utc);
            return consumerTransferInfo;
        }

        private async Task CreateOrUpdateConsumerTariffCategorySupplyType(long consumerId, int supplyTypeId, int tariffCategoryId)
        {
            Consumertariffcategorysupplytype consumerTariffCategorySupplyType = await _consumerTariffCategorySupplyTypeRepository.GetConsumertariffcategorysupplytypeByConsumerId(consumerId);

            if (consumerTariffCategorySupplyType == null)
            {
                consumerTariffCategorySupplyType = new Consumertariffcategorysupplytype();
                _consumerTariffCategorySupplyTypeRepository.Add(consumerTariffCategorySupplyType);
            }
            else
            {
                _consumerTariffCategorySupplyTypeRepository.Update(consumerTariffCategorySupplyType);
            }

            consumerTariffCategorySupplyType.Consumerid = consumerId;
            consumerTariffCategorySupplyType.Supplytypeid = supplyTypeId;
            consumerTariffCategorySupplyType.Tariffcategoryid = tariffCategoryId;
            await _consumerTariffCategorySupplyTypeRepository.Save();
        }
        private async Task<string> ChangeMeterStatus(int Id)
        {
            var meter = await _context.Meters.FirstOrDefaultAsync(m => m.Id == Id);
            if (meter != null)
            {
                meter.Status = (int)MeterStatus.INSTALLED;
            }
            await _context.SaveChangesAsync();
            return meter?.Meterid ?? "";
        }

        /// <summary>
        /// Method for Generate Automatic Consumer No
        /// </summary>
        /// <param name="adminHierarchyId"></param>
        /// <returns></returns>
        private async Task<(string consumerNo, string prefix, int currentNo)> GetNewConsumerNo(int adminHierarchyId)
        {
            var _lastNo = await _consumerRepository.GetLastConsumerSerialNo();
            return await _consumerNoGenerationService.GenerateConsumerNo(adminHierarchyId, _signedInUserService.CurrentCompanyId(), _signedInUserService.CurrentServiceId(),
                                                                                _signedInUserService.CurrentUtilityId(), _lastNo);
        }

        #endregion

        public async Task<BaseViewModel> SaveConsumerInfoMappingDataAsync(ConsumerInfoNewViewModel vm)
        {
            var model = await _consumerInfoMappingService.MapCustomerInfoAsync(vm);
            return await ConsumerInfoSave(model);
        }
        public async Task<List<ConsumerSupplyTypeViewModel>> GetSupplyTypeByProcessGroupIdAsync(int processGroupId)
        {
            return await _consumerRepository.GetSupplyTypeByProcessGroupIdAsync(processGroupId);
        }
    }
}