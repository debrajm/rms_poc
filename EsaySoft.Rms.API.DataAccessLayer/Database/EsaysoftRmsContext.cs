using EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Job;
using EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master;
using EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Security;
using EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.DataAccessLayer.Database;

public partial class EsaysoftRmsContext : DbContext, IEsaysoftRmsContext
{
    public EsaysoftRmsContext(DbContextOptions<EsaysoftRmsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Adminhierarchy> Adminhierarchies { get; set; }
    public virtual DbSet<Billingcycle> Billingcycles { get; set; }
    public virtual DbSet<Billinggroup> Billinggroups { get; set; }
    public virtual DbSet<Calendaryearmaster> Calendaryearmasters { get; set; }
    public virtual DbSet<Company> Companies { get; set; }
    public virtual DbSet<CompanyBank> CompanyBanks { get; set; }
    public virtual DbSet<Consumertariffcategorysupplytype> Consumertariffcategorysupplytypes { get; set; }
    public virtual DbSet<Hierarchynomenclature> Hierarchynomenclatures { get; set; }
    public virtual DbSet<Holidaycalendar> Holidaycalendars { get; set; }
    public virtual DbSet<Lookup> Lookups { get; set; }
    public virtual DbSet<Meter> Meters { get; set; }
    public virtual DbSet<Meterdataparser> Meterdataparsers { get; set; }
    public virtual DbSet<Meterreading> Meterreadings { get; set; }
    public virtual DbSet<Meterreadingsinglephase> Meterreadingsinglephases { get; set; }
    public virtual DbSet<Meterreadingthreephase> Meterreadingthreephases { get; set; }
    public virtual DbSet<Processcreation> Processcreations { get; set; }
    public virtual DbSet<Processcreationdetail> Processcreationdetails { get; set; }
    public virtual DbSet<Processingcycle> Processingcycles { get; set; }
    public virtual DbSet<Processtype> Processtypes { get; set; }
    public virtual DbSet<Rateslab> Rateslabs { get; set; }
    public virtual DbSet<Rateslabdetail> Rateslabdetails { get; set; }
    public virtual DbSet<Service> Services { get; set; }
    public virtual DbSet<Supplytype> Supplytypes { get; set; }
    public virtual DbSet<Tariffarchival> Tariffarchivals { get; set; }
    public virtual DbSet<Tariffcategory> Tariffcategories { get; set; }
    public virtual DbSet<Tariffcategorytariffcomponent> Tariffcategorytariffcomponents { get; set; }
    public virtual DbSet<Tariffcomponent> Tariffcomponents { get; set; }
    public virtual DbSet<Tariffcomponentcategoryrateslab> Tariffcomponentcategoryrateslabs { get; set; }
    public virtual DbSet<Utility> Utilities { get; set; }
    public virtual DbSet<Consumer> Consumers { get; set; }
    public virtual DbSet<ErrorLogInfo> ErrorLogInfos { get; set; }
    public virtual DbSet<Paymentcollection> Paymentcollections { get; set; }
    public virtual DbSet<Temptransbill> Temptransbills { get; set; }
    public virtual DbSet<Pfrule> Pfrules { get; set; }
    public virtual DbSet<Monthlypaymentprocess> Monthlypaymentprocesses { get; set; }
    public virtual DbSet<Monthlypaymentprocessdetail> Monthlypaymentprocessdetails { get; set; }
    public virtual DbSet<Paymentprecedence> Paymentprecedences { get; set; }
    public virtual DbSet<LoginUser> LoginUsers { get; set; }
    public virtual DbSet<AdminhierarchyContact> AdminhierarchyContacts { get; set; }
    public virtual DbSet<Ledger> Ledgers { get; set; }
    public virtual DbSet<ScheduleLog> ScheduleLogs { get; set; }
    public virtual DbSet<TODSetup> TODSetups { get; set; }
    public virtual DbSet<TODSetupDetail> TODSetupDetails { get; set; }
    public virtual DbSet<BillValidationType> BillValidationTypes { get; set; }
    public virtual DbSet<BillValidationTypeDetail> BillValidationTypeDetails { get; set; }
    public virtual DbSet<BillValidationSetup> BillValidationSetups { get; set; }
    public virtual DbSet<BillValidationSetupDetail> BillValidationSetupDetails { get; set; }
    public virtual DbSet<BillingClass> BillingClasses { get; set; }
    public virtual DbSet<ConsumerWiseMeter> ConsumerWiseMeters { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<UserRole> UserRoles { get; set; }
    public virtual DbSet<Module> Modules { get; set; }
    public virtual DbSet<UserModule> UserModules { get; set; }
    public virtual DbSet<Menu> Menus { get; set; }
    public virtual DbSet<UserMenu> UserMenus { get; set; }
    public virtual DbSet<PaymentPosting> PaymentPostings { get; set; }
    public virtual DbSet<PaymentPostingDetail> PaymentPostingDetails { get; set; }
    public virtual DbSet<Meterimportdump> Meterimportdumps { get; set; }
    public virtual DbSet<ConsumerImportDump> ConsumerImportDumps { get; set; }
    public virtual DbSet<Person> Persons { get; set; }
    public virtual DbSet<ConsumerSupplyInfo> ConsumerSupplyInfos { get; set; }
    public virtual DbSet<ConsumerMeterInstallationInfo> ConsumerMeterInstallationInfos { get; set; }
    public virtual DbSet<ConsumerImportValidationInfo> ConsumerImportValidationInfos { get; set; }
    public virtual DbSet<ConsumerBankInfo> ConsumerBankInfos { get; set; }
    public virtual DbSet<FinancialYear> FinancialYears { get; set; }
    public virtual DbSet<FinancialYearDetail> FinancialYearDetails { get; set; }
    public virtual DbSet<FinyearSetup> FinyearSetups { get; set; }
    public virtual DbSet<NetworkHierarchynomenclature> NetworkHierarchynomenclatures { get; set; }
    public virtual DbSet<NetworkAdminhierarchy> NetworkAdminhierarchies { get; set; }
    public virtual DbSet<TemptransbillArchival> TemptransbillArchival { get; set; }
    public virtual DbSet<MeterreadingArchival> MeterreadingArchival { get; set; }
    public virtual DbSet<PaymentcollectionArchival> PaymentcollectionArchivals { get; set; }
    public virtual DbSet<MonthlypaymentprocessArchival> MonthlypaymentprocessArchivals { get; set; }
    public virtual DbSet<MonthlypaymentprocessdetailArchival> MonthlypaymentprocessdetailArchivals { get; set; }
    public virtual DbSet<BillingGroupMapping> BillingGroupMappings { get; set; }
    public virtual DbSet<RebateMaster> RebateMasters { get; set; }
    public virtual DbSet<RebateSlab> RebateSlabs { get; set; }
    public virtual DbSet<RebateTariffMapping> RebateTariffMappings { get; set; }
    public virtual DbSet<RebateConsumerMapping> RebateConsumerMappings { get; set; }
    public virtual DbSet<Language> Languages { get; set; }
    public virtual DbSet<RebateTariffPlanMapping> RebateTariffPlanMappings { get; set; }
    public virtual DbSet<Currency> Currencies { get; set; }
    public virtual DbSet<TariffPlanWiseMinPayAmount> TariffPlanWiseMinPayAmounts { get; set; }
    public virtual DbSet<TariffPlanComponentWiseMinPayAmount> TariffPlanComponentWiseMinPayAmounts { get; set; }
    public virtual DbSet<PaymentcollectionDetail> PaymentcollectionDetails { get; set; }
    public virtual DbSet<PaymentcollectionDetailArchival> PaymentcollectionDetailArchivals { get; set; }
    public virtual DbSet<FileDetail> FileDetails { get; set; }
    public virtual DbSet<BillingHeader> BillingHeaders { get; set; }
    public virtual DbSet<BillingDetail> BillingDetails { get; set; }
    public virtual DbSet<BillingSlabDetail> BillingSlabDetails { get; set; }
    public virtual DbSet<BillingRebateDetail> BillingRebateDetails { get; set; }
    public virtual DbSet<Applicant> Applicants { get; set; }
    public virtual DbSet<Application> Applications { get; set; }
    public virtual DbSet<ApplicantAddress> ApplicantAddresses { get; set; }
    public virtual DbSet<ApplicationDocument> ApplicationDocuments { get; set; }
    public virtual DbSet<Payment> Payments { get; set; }
    public virtual DbSet<ApplicationStatus> ApplicationStatuses { get; set; }
    public virtual DbSet<Country> Countrys { get; set; }
    public virtual DbSet<State> States { get; set; }
    public virtual DbSet<City> Citys { get; set; }
    public virtual DbSet<SecurityDeposit> SecurityDeposits { get; set; }
    public virtual DbSet<DataCounter> DataCounters { get; set; }
    public virtual DbSet<ServiceVerification> t_service_verifications { get; set; }
    public virtual DbSet<FieldInspection> t_field_inspections { get; set; }
    public virtual DbSet<UploadedFileDetail> UploadedFileDetails { get; set; }
    public virtual DbSet<PaymentCollectionImportDump> PaymentCollectionImportDumps { get; set; }
    public virtual DbSet<PaymentCollectionImportValidationInfo> PaymentCollectionImportValidationInfos { get; set; }
    public virtual DbSet<CRMSPaymentInfo> CRMSPaymentInfos { get; set; }
    public virtual DbSet<CRMSPaymentDetail> CRMSPaymentDetails { get; set; }
    public virtual DbSet<ScheduleJob> ScheduleJobs { get; set; }
    public virtual DbSet<UserWiseAdminHierarchy> UserWiseAdminHierarchies { get; set; }
    public virtual DbSet<IntegrationAPIDetail> IntegrationAPIDetails { get; set; }
    public virtual DbSet<ConsumerChangeHistory> ConsumerChangeHistories { get; set; }
    public virtual DbSet<LocationWiseProcessSummary> LocationWiseProcessSummaries { get; set; }
    public virtual DbSet<BatchProcessInfo> BatchProcessInfos { get; set; }
    public virtual DbSet<BillingArrearDetail> BillingArrearDetails { get; set; }
    public virtual DbSet<Street> Streets { get; set; }
    public virtual DbSet<ConsumerConnectionHistory> ConsumerConnectionHistories { get; set; }
    public virtual DbSet<MeterReadingFailed> MeterReadingFaileds { get; set; }
    public virtual DbSet<ConsumerBillingSummary> ConsumerBillingSummaries { get; set; }
    public virtual DbSet<ConsumerAdvanceDetail> ConsumerAdvanceDetails { get; set; }
    public virtual DbSet<ConsumerNoSetup> ConsumerNoSetups { get; set; }
    public virtual DbSet<ConsumerNoSetupDetail> ConsumerNoSetupDetails { get; set; }
    public virtual DbSet<Bank> Banks { get; set; }
    public virtual DbSet<ConnectionPurpose> ConnectionPurposes { get; set; }
    public virtual DbSet<ConsumerTransferInfo> ConsumerTransferInfos { get; set; }
    public virtual DbSet<UtilityCompany> UtilityCompanies { get; set; }
    public virtual DbSet<ConfigKeyMaster> ConfigKeyMasters { get; set; }
    public virtual DbSet<ConfigKeyValue> ConfigKeyValues { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("uuid-ossp");

        modelBuilder.ApplyConfiguration(new AdminhierarchyConfiguration());
        modelBuilder.ApplyConfiguration(new BillingCycleConfiguration());
        modelBuilder.ApplyConfiguration(new BillingGroupConfiguration());
        modelBuilder.ApplyConfiguration(new CalendarYearMasterConfiguration());
        modelBuilder.ApplyConfiguration(new CompanyConfiguration());
        modelBuilder.ApplyConfiguration(new CompanyBankConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerTariffCategorySupplyTypeConfiguration());
        modelBuilder.ApplyConfiguration(new HierarchyNomenclatureConfiguration());
        modelBuilder.ApplyConfiguration(new HolidayCalendarConfiguration());
        modelBuilder.ApplyConfiguration(new LookupConfiguration());
        modelBuilder.ApplyConfiguration(new ProcessCreationConfiguration());
        modelBuilder.ApplyConfiguration(new ProcessCreationDetailConfiguration());
        modelBuilder.ApplyConfiguration(new ProcessingCycleConfiguration());
        modelBuilder.ApplyConfiguration(new ProcessiTypeConfiguration());
        modelBuilder.ApplyConfiguration(new RateSlabConfiguration());
        modelBuilder.ApplyConfiguration(new RateSlabDetailConfiguration());
        modelBuilder.ApplyConfiguration(new ServiceConfiguration());
        modelBuilder.ApplyConfiguration(new SupplyTypeConfiguration());
        modelBuilder.ApplyConfiguration(new TariffArchivalConfiguration());
        modelBuilder.ApplyConfiguration(new TariffCategoryConfiguration());
        modelBuilder.ApplyConfiguration(new TariffCategoryTariffComponentConfiguration());
        modelBuilder.ApplyConfiguration(new TariffComponentConfiguration());
        modelBuilder.ApplyConfiguration(new TariffComponentCategoryRateSlabConfiguration());
        modelBuilder.ApplyConfiguration(new MeterConfiguration());
        modelBuilder.ApplyConfiguration(new MeterDataParserConfiguration());
        modelBuilder.ApplyConfiguration(new MeterReadingConfiguration());
        modelBuilder.ApplyConfiguration(new MeterReadingSinglePhaseConfiguration());
        modelBuilder.ApplyConfiguration(new MeterReadingThreePhaseConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new UtilityConfiguration());
        modelBuilder.ApplyConfiguration(new ErrorLogInfoConfiguration());
        modelBuilder.ApplyConfiguration(new TempTransBillConfiguration());
        modelBuilder.ApplyConfiguration(new PfRuleConfiguration());
        modelBuilder.ApplyConfiguration(new MonthlyPaymentProcessConfiguration());
        modelBuilder.ApplyConfiguration(new MonthlyPaymentProcessDetailsConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentPrecedenceConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentCollectionConfiguration());
        modelBuilder.ApplyConfiguration(new LoginUserConfiguration());
        modelBuilder.ApplyConfiguration(new AdminhierarchyContactConfiguration());
        modelBuilder.ApplyConfiguration(new LedgerConfiguration());
        modelBuilder.ApplyConfiguration(new ScheduleLogConfiguration());
        modelBuilder.ApplyConfiguration(new TODSetupConfigConfiguration());
        modelBuilder.ApplyConfiguration(new TODSetupDetaillConfiguration());
        modelBuilder.ApplyConfiguration(new BillValidationTypeConfiguration());
        modelBuilder.ApplyConfiguration(new BillValidationTypeDetailConfiguration());
        modelBuilder.ApplyConfiguration(new BillValidationSetupConfiguration());
        modelBuilder.ApplyConfiguration(new BillValidationSetupDetailConfiguration());
        modelBuilder.ApplyConfiguration(new BillingClassConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerWiseMeterConfiguration());
        modelBuilder.ApplyConfiguration(new RoleConfiguration());
        modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
        modelBuilder.ApplyConfiguration(new ModuleConfiguration());
        modelBuilder.ApplyConfiguration(new UserModuleConfiguration());
        modelBuilder.ApplyConfiguration(new MenuConfiguration());
        modelBuilder.ApplyConfiguration(new UserMenuConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentPostingConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentPostingDetailConfiguration());
        modelBuilder.ApplyConfiguration(new MeterImportDumpConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerImportDumpConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerBankInfoConfiguration());
        modelBuilder.ApplyConfiguration(new PersonConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerSupplyInfoConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerMeterInstallationInfoConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerImportValidationInfoConfiguration());
        modelBuilder.ApplyConfiguration(new FinyearSetupConfiguration());
        modelBuilder.ApplyConfiguration(new FinancialYearConfiguration());
        modelBuilder.ApplyConfiguration(new FinancialYearDetailConfiguration());
        modelBuilder.ApplyConfiguration(new NetworkHierarchynomenclatureConfiguration());
        modelBuilder.ApplyConfiguration(new NetworkAdminhierarchyConfiguration());
        modelBuilder.ApplyConfiguration(new TempTransBillArchivalConfiguration());
        modelBuilder.ApplyConfiguration(new MeterReadingArchivalConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentcollectionArchivalConfiguration());
        modelBuilder.ApplyConfiguration(new MonthlypaymentprocessArchivalConfiguration());
        modelBuilder.ApplyConfiguration(new MonthlypaymentprocessdetailArchivalConfiguration());
        modelBuilder.ApplyConfiguration(new BillingGroupMappingConfiguration());
        modelBuilder.ApplyConfiguration(new RebateMasterConfiguration());
        modelBuilder.ApplyConfiguration(new RebateSlabConfiguration());
        modelBuilder.ApplyConfiguration(new RebateTariffMappingConfiguration());
        modelBuilder.ApplyConfiguration(new RebateConsumerMappingConfiguration());
        modelBuilder.ApplyConfiguration(new LanguageConfiguration());
        modelBuilder.ApplyConfiguration(new RebateTariffPlanMappingConfiguration());
        modelBuilder.ApplyConfiguration(new CurrencyConfiguration());
        modelBuilder.ApplyConfiguration(new TariffPlanWiseMinPayAmountConfiguration());
        modelBuilder.ApplyConfiguration(new TariffPlanComponentWiseMinPayAmountConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentCollectionDetailConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentcollectionDetailArchivalConfiguration());
        modelBuilder.ApplyConfiguration(new FileInfoConfiguration());

        modelBuilder.ApplyConfiguration(new BillingHeaderConfiguration());
        modelBuilder.ApplyConfiguration(new BillingDetailConfiguration());
        modelBuilder.ApplyConfiguration(new BillingSlabDetailConfiguration());
        modelBuilder.ApplyConfiguration(new BillingRebateDetailConfiguration());

        modelBuilder.ApplyConfiguration(new ApplicantConfiguration());
        modelBuilder.ApplyConfiguration(new ApplicationConfiguration());
        modelBuilder.ApplyConfiguration(new ApplicantAddressConfiguration());
        modelBuilder.ApplyConfiguration(new ApplicationDocumentConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentConfiguration());
        modelBuilder.ApplyConfiguration(new ApplicationStatusConfiguration());
        modelBuilder.ApplyConfiguration(new DataCounterConfiguration());
        modelBuilder.ApplyConfiguration(new CountryConfiguration());
        modelBuilder.ApplyConfiguration(new StateConfiguration());
        modelBuilder.ApplyConfiguration(new CityConfiguration());
        modelBuilder.ApplyConfiguration(new ServiceVerificationConfiguration());
        modelBuilder.ApplyConfiguration(new FieldInspectionConfiguration());

        modelBuilder.ApplyConfiguration(new UploadedFileDetailConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentCollectionImportDumpConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentCollectionImportValidationInfoConfiguration());

        modelBuilder.ApplyConfiguration(new CRMSPaymentInfoConfiguration());
        modelBuilder.ApplyConfiguration(new CRMSPaymentDetailConfiguration());
        modelBuilder.ApplyConfiguration(new ScheduleJobConfiguration());
        modelBuilder.ApplyConfiguration(new UserWiseAdminHierarchyConfiguration());
        modelBuilder.ApplyConfiguration(new IntegrationAPIDetailConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerChangeHistoryConfiguration());
        modelBuilder.ApplyConfiguration(new LocationWiseProcessSummaryConfiguration());
        modelBuilder.ApplyConfiguration(new BatchProcessInfoConfiguration());
        modelBuilder.ApplyConfiguration(new BillingArrearDetailConfiguration());
        modelBuilder.ApplyConfiguration(new StreetConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerConnectionHistoryConfiguration());
        modelBuilder.ApplyConfiguration(new MeterReadingFailedConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerBillingSummaryConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerAdvanceDetailConfiguration());
        modelBuilder.ApplyConfiguration(new SecurityDepositConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerNoSetupConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerNoSetupDetailConfiguration());
        modelBuilder.ApplyConfiguration(new BankConfiguration());
        modelBuilder.ApplyConfiguration(new ConnectionPurposeConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumerTransferInfoConfiguration());
        modelBuilder.ApplyConfiguration(new UtilityCompanyConfiguration());
        modelBuilder.ApplyConfiguration(new ConfigKeyMasterConfiguration());
        modelBuilder.ApplyConfiguration(new ConfigKeyValueConfiguration());

        base.OnModelCreating(modelBuilder);

        foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.NoAction;
        }

        DefaultDataInitializer.Seed(modelBuilder);
        ModuleDataInitializer.Seed(modelBuilder);
    }

    public void MigrateDatabase()
    {
        this.Database.Migrate();
    }

    public async Task<int> SaveChangesAsync()
    {
        var res = await base.SaveChangesAsync();
        return res;

    }
}
