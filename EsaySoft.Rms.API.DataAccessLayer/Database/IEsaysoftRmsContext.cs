using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.DataAccessLayer.Database
{
    public interface IEsaysoftRmsContext
    {
        DbSet<Adminhierarchy> Adminhierarchies { get; set; }
        DbSet<Billingcycle> Billingcycles { get; set; }
        DbSet<Billinggroup> Billinggroups { get; set; }
        DbSet<Calendaryearmaster> Calendaryearmasters { get; set; }
        DbSet<Company> Companies { get; set; }
        DbSet<CompanyBank> CompanyBanks { get; set; }
        DbSet<Consumertariffcategorysupplytype> Consumertariffcategorysupplytypes { get; set; }
        DbSet<Hierarchynomenclature> Hierarchynomenclatures { get; set; }
        DbSet<Holidaycalendar> Holidaycalendars { get; set; }
        DbSet<Lookup> Lookups { get; set; }
        DbSet<Meter> Meters { get; set; }
        DbSet<Meterdataparser> Meterdataparsers { get; set; }
        DbSet<Meterreading> Meterreadings { get; set; }
        DbSet<Meterreadingsinglephase> Meterreadingsinglephases { get; set; }
        DbSet<Meterreadingthreephase> Meterreadingthreephases { get; set; }
        DbSet<Processcreation> Processcreations { get; set; }
        DbSet<Processcreationdetail> Processcreationdetails { get; set; }
        DbSet<Processingcycle> Processingcycles { get; set; }
        DbSet<Processtype> Processtypes { get; set; }
        DbSet<Rateslab> Rateslabs { get; set; }
        DbSet<Rateslabdetail> Rateslabdetails { get; set; }
        DbSet<Service> Services { get; set; }
        DbSet<Supplytype> Supplytypes { get; set; }
        DbSet<Tariffarchival> Tariffarchivals { get; set; }
        DbSet<Tariffcategory> Tariffcategories { get; set; }
        DbSet<Tariffcategorytariffcomponent> Tariffcategorytariffcomponents { get; set; }
        DbSet<Tariffcomponent> Tariffcomponents { get; set; }
        DbSet<Tariffcomponentcategoryrateslab> Tariffcomponentcategoryrateslabs { get; set; }
        DbSet<Utility> Utilities { get; set; }
        DbSet<Consumer> Consumers { get; set; }
        DbSet<ErrorLogInfo> ErrorLogInfos { get; set; }
        DbSet<Paymentcollection> Paymentcollections { get; set; }
        DbSet<Temptransbill> Temptransbills { get; set; }
        DbSet<Pfrule> Pfrules { get; set; }
        DbSet<Monthlypaymentprocess> Monthlypaymentprocesses { get; set; }
        DbSet<Monthlypaymentprocessdetail> Monthlypaymentprocessdetails { get; set; }
        DbSet<Paymentprecedence> Paymentprecedences { get; set; }
        DbSet<LoginUser> LoginUsers { get; set; }
        DbSet<AdminhierarchyContact> AdminhierarchyContacts { get; set; }
        DbSet<Ledger> Ledgers { get; set; }
        DbSet<ScheduleLog> ScheduleLogs { get; set; }
        DbSet<TODSetup> TODSetups { get; set; }
        DbSet<TODSetupDetail> TODSetupDetails { get; set; }
        DbSet<BillValidationType> BillValidationTypes { get; set; }
        DbSet<BillValidationTypeDetail> BillValidationTypeDetails { get; set; }
        DbSet<BillValidationSetup> BillValidationSetups { get; set; }
        DbSet<BillValidationSetupDetail> BillValidationSetupDetails { get; set; }
        DbSet<BillingClass> BillingClasses { get; set; }
        DbSet<ConsumerWiseMeter> ConsumerWiseMeters { get; set; }
        DbSet<Role> Roles { get; set; }
        DbSet<UserRole> UserRoles { get; set; }
        DbSet<Module> Modules { get; set; }
        DbSet<UserModule> UserModules { get; set; }
        DbSet<Menu> Menus { get; set; }
        DbSet<UserMenu> UserMenus { get; set; }
        DbSet<PaymentPosting> PaymentPostings { get; set; }
        DbSet<PaymentPostingDetail> PaymentPostingDetails { get; set; }
        DbSet<Meterimportdump> Meterimportdumps { get; set; }
        DbSet<ConsumerImportDump> ConsumerImportDumps { get; set; }
        DbSet<Person> Persons { get; set; }
        DbSet<ConsumerSupplyInfo> ConsumerSupplyInfos { get; set; }
        DbSet<ConsumerMeterInstallationInfo> ConsumerMeterInstallationInfos { get; set; }
        DbSet<ConsumerImportValidationInfo> ConsumerImportValidationInfos { get; set; }
        DbSet<ConsumerBankInfo> ConsumerBankInfos { get; set; }
        DbSet<FinyearSetup> FinyearSetups { get; set; }
        DbSet<FinancialYear> FinancialYears { get; set; }
        DbSet<FinancialYearDetail> FinancialYearDetails { get; set; }
        DbSet<NetworkHierarchynomenclature> NetworkHierarchynomenclatures { get; set; }
        DbSet<NetworkAdminhierarchy> NetworkAdminhierarchies { get; set; }
        DbSet<TemptransbillArchival> TemptransbillArchival { get; set; }
        DbSet<MeterreadingArchival> MeterreadingArchival { get; set; }
        DbSet<BillingGroupMapping> BillingGroupMappings { get; set; }
        DbSet<RebateMaster> RebateMasters { get; set; }
        DbSet<RebateSlab> RebateSlabs { get; set; }
        DbSet<RebateTariffMapping> RebateTariffMappings { get; set; }
        DbSet<RebateConsumerMapping> RebateConsumerMappings { get; set; }
        DbSet<Language> Languages { get; set; }
        DbSet<RebateTariffPlanMapping> RebateTariffPlanMappings { get; set; }
        DbSet<Currency> Currencies { get; set; }
        DbSet<TariffPlanWiseMinPayAmount> TariffPlanWiseMinPayAmounts { get; set; }
        DbSet<TariffPlanComponentWiseMinPayAmount> TariffPlanComponentWiseMinPayAmounts { get; set; }
        DbSet<FileDetail> FileDetails { get; set; }
        DbSet<BillingHeader> BillingHeaders { get; set; }
        DbSet<BillingDetail> BillingDetails { get; set; }
        DbSet<BillingSlabDetail> BillingSlabDetails { get; set; }
        DbSet<BillingRebateDetail> BillingRebateDetails { get; set; }
        DbSet<DataCounter> DataCounters { get; set; }

        //Rajesh: entry new dbset start
        DbSet<Applicant> Applicants { get; set; }
        DbSet<Application> Applications { get; set; }
        DbSet<ApplicantAddress> ApplicantAddresses { get; set; }
        DbSet<ApplicationDocument> ApplicationDocuments { get; set; }
        DbSet<Payment> Payments { get; set; }
        DbSet<ApplicationStatus> ApplicationStatuses { get; set; }
        DbSet<Country> Countrys { get; set; }
        DbSet<State> States { get; set; }
        DbSet<City> Citys { get; set; }
        DbSet<ServiceVerification> t_service_verifications { get; set; }
        DbSet<FieldInspection> t_field_inspections { get; set; }
        DbSet<UploadedFileDetail> UploadedFileDetails { get; set; }
        DbSet<PaymentCollectionImportDump> PaymentCollectionImportDumps { get; set; }
        DbSet<PaymentCollectionImportValidationInfo> PaymentCollectionImportValidationInfos { get; set; }
        DbSet<CRMSPaymentInfo> CRMSPaymentInfos { get; set; }
        DbSet<CRMSPaymentDetail> CRMSPaymentDetails { get; set; }
        DbSet<ScheduleJob> ScheduleJobs { get; set; }
        DbSet<UserWiseAdminHierarchy> UserWiseAdminHierarchies { get; set; }
        DbSet<IntegrationAPIDetail> IntegrationAPIDetails { get; set; }
        DbSet<ConsumerChangeHistory> ConsumerChangeHistories { get; set; }
        DbSet<LocationWiseProcessSummary> LocationWiseProcessSummaries { get; set; }
        DbSet<BatchProcessInfo> BatchProcessInfos { get; set; }
        DbSet<BillingArrearDetail> BillingArrearDetails { get; set; }
        DbSet<Street> Streets { get; set; }
        DbSet<ConsumerConnectionHistory> ConsumerConnectionHistories { get; set; }
        DbSet<MeterReadingFailed> MeterReadingFaileds { get; set; }
        DbSet<ConsumerBillingSummary> ConsumerBillingSummaries { get; set; }
        DbSet<ConsumerAdvanceDetail> ConsumerAdvanceDetails { get; set; }
        DbSet<SecurityDeposit> SecurityDeposits { get; set; }
        DbSet<ConsumerNoSetup> ConsumerNoSetups { get; set; }
        DbSet<ConsumerNoSetupDetail> ConsumerNoSetupDetails { get; set; }
        DbSet<Bank> Banks { get; set; }
        DbSet<ConnectionPurpose> ConnectionPurposes { get; set; }
        DbSet<ConsumerTransferInfo> ConsumerTransferInfos { get; set; }
        DbSet<UtilityCompany> UtilityCompanies { get; set; }
        DbSet<ConfigKeyMaster> ConfigKeyMasters { get; set; }
        DbSet<ConfigKeyValue> ConfigKeyValues { get; set; }
    }
}