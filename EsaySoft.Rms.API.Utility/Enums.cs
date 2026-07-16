using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using System.ComponentModel;
using System.Reflection;

namespace EsaySoft.Rms.API.Utilities
{
    public enum LookupLogType
    {
        Info = 101,
        Debug,
        Error,
        Fatal,
        Warn
    }

    public enum MeterValidationTypeEnum
    {
        Avarage = 357,
        Warning = 356,
        Valid = 355,
        Pending = 358
    }

    public enum BillStatus
    {
        Processed,
        Validated,
        InValid,
        Cancelled,
        NotValidated,
        NotFound,
        New
    }

    public enum ServiceType
    {
        ENERGY,
        GAS
    }

    public enum UOMDescription
    {
        kVA,
        kWh,
        SCM
    }

    public enum ComponentType
    {
        VR,
        FL,
        FX
    }

    public enum PeriodType
    {
        YEARLY = 657,
        MONTHLY = 654,
        DAILY = 651,
        WEEKLY = 652,
        BIMONTHLY = 653,
        QUARTERLY = 655,
        HALFYEARLY = 656
    }

    public enum TODSysCode
    {
        TOD1,
        TOD2,
        TOD3,
        TOD4,
        TOD5
    }

    public enum RateSlabType
    {
        FL,
        FX,
        PX,
        FA,
        PF,
        RR,
        VR,
        MD
    }

    public enum SysCode
    {
        FIXAMT,
        PERC
    }

    //public enum HolidayType
    //{
    //    425
    //}

    public enum MeterReadingStatus
    {
        OK = 320,
        HLK = 322,
        Defective = 324
    }

    public enum EnumApplicationStatus
    {
        Application_Create,
        System_Verification_Accept,
        Field_Inspection_Accept,
        DemandDraft
    }

    public enum EnumApplicationStatusChange
    {
        ApplicationCreated,
        ServiceVerificationAccepted,
        ServiceVerificationRejected,
        FieldInspectionAccepted,
        FieldInspectionRejected

    }

    public enum EnumStatusCategory
    {
        APPLICATION_STATUS
    }

    public enum PaymentCollectionStatus
    {
        [Description("Payment Processed")]
        PaymentProcessed = 1,

        [Description("Cancelled")]
        Cancelled = 2,

        [Description("Completed")]
        Completed = 3,

        [Description("PartPayment")]
        PartPayment = 4,

        [Description("Payment detail not found")]
        PaymentDtlNotFound = 5
    }

    public static class EnumExtensions
    {
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attr = field?.GetCustomAttribute<DescriptionAttribute>();
            return attr?.Description ?? value.ToString();
        }
    }

    public enum CheckMasterPageCode
    {
        [Description("Tariff Category code")]
        TariffCategory,

        [Description("Tariff Component code")]
        TariffComponent,

        [Description("Rate Slab code")]
        RateSlab,

        [Description("Supply Type code")]
        SupplyType,

        [Description("Billing Class code")]
        BillingClass,

        [Description("Billing Cycle code")]
        BillingCycle,

        [Description("Ledger code")]
        Ledger,

        [Description("Admin Hierarchy code")]
        AdminHierarchy,

        [Description("Hierarchy Configuration")]
        HierarchyConfiguration,

        [Description("Hierarchy code")]
        HierarchyNomenclature,

        [Description("Network Hierarchy code")]
        NetworkHierarchy,

        [Description("Payment details")]
        PaymentDetails,

        User, Consumer,

        [Description("Bill details")]
        BillDetail,

        Meter,

        [Description("Bill")]
        Bill,

        [Description("Billing group code")]
        BillingGroup,

        [Description("User Name")]
        UserName,
    }
    public enum Parsestatus
    {
        Inserted,
        InProgress,
        Success
    }
    public enum FileCategory
    {
        MeterData,
        ConsumerData,
        PaymentCollection,
        MeterReading
    }
    public enum ConsumerHeaders
    {
        ConnectionType,
        Category,
        PaymentType,
        ConnectionStatus,
        LoadType,
        MeterLocation,
        AreaType,
        MeterCTRatio,
        MeterPTRatio,
        MF,
        ConnectedCTRatio,
        ConnectedPTRatio
    }
    public enum ApplicationPageName
    {
        CashDesk,
        PaymentCancel

    }

    public enum PaymentMode
    {
        CASH,
        CHEQUE,
        NETBANKING,
        UPI,
        DEBITCARD,
        CREDITCARD,
        WALLET,
        KIOSK

    }
    public enum FileType
    {
        csv,
        pdf,
        xlsx,
        jpeg,
        png
    }
    public static class FileTypeExtensions
    {
        public static string GetExtension(this FileType fileType)
        {
            return fileType switch
            {
                FileType.csv => ".csv",
                FileType.pdf => ".pdf",
                FileType.xlsx => ".xlsx",
                FileType.jpeg => ".jpeg",
                FileType.png => ".png",
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }

    public enum ExportType
    {
        Excel,
        Csv
    }
    public enum PageName
    {
        MeterMaster,
        ConsumerMaster,
        PaymentCollection,
        LedgerMaster
    }

    public enum ImportDataValidationStatus
    {
        All = 100,
        Valid = 101,
        Invalid = 102,
        Approved = 103,
        PendingValidation = 104
    }
    public enum RebateCalculationType
    {
        FIXAMT = 761,
        PERC = 762
    }
    public enum BillBasis
    {
        [Description("Actual")]
        ACT,
        [Description("Average")]
        AVG,
        [Description("House lock")]
        HKL
    }

    public enum ComponentCategoryEnum
    {
        Revenue = 781,
        Tax = 782,
        Rebate = 783,
    }

    public enum MeterReadingObservation
    {
        NO_ACCESS,
        ZERO_CONSUMPTION,
        FAULTY_METER,
        REVERSE_METER,
        METER_DAMAGE,
        NO_READ,
        METER_INSIDE
    }

    public enum JobStatus { Pending, Running, Completed, Failed, Cancelled, CompletedWithErrors }
    public enum JobName
    {
        GasBillGenerationJob,
        GasBillGenerationBulkJob,
        MdmDataCountByDateJob,
        MdmGetDetailsJob,
        MdmGetDetailsByDateJob,
        MdmAuthorizeJob
    }

    public enum RebateType
    {
        Rebate = 701,
        Discount = 702,
        Subsidy = 703,
    }
    public enum FileNamePrefix
    {
        BillGeneration,
        DailyPaymentProcess,
        ConsumerDataImport,
        MeterDataImport,
        PaymentCollectionImport,
        MeterReadingImport,
        AdvancePaymentProcess
    }
    public enum SysCodeType
    {
        AdminHierarchy,
        NetworkHierarchy,
        Division,
        SubDivision,
        BillingGroup,
        BillingCycle,
        ConnectionType,
        Category,
        PaymentType,
        ConnectionStatus,
        LoadType,
        MeterLocation,
        TariffCategory
    }
    public enum DueDateType
    {
        SAMMON = 871,
        FIXDATE = 872,
        RELDATE = 873
    }
}
