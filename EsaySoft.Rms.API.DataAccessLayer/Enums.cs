using System.ComponentModel;

namespace EsaySoft.Rms.API.DataAccessLayer
{
    public enum LookupLogType
    {
        Info = 101,
        Debug,
        Error,
        Fatal,
        Warn
    }
    public enum ProcessFlowType
    {
        Upload = 1,
        Error,
        Modify,
        Processed
    }
    public enum MeterPhase
    {
        PH1 = 351,
        PH3 = 352
    }
    public enum MeterStatus
    {
        INSTALLED = 448,
        AVAILABLE = 449,
        DEFECTIVE = 450
    }
    public enum MeterCommunicationType
    {
        GPRS = 521,
        RF = 522,
        NbIoT = 523,
        LoRA = 524,
        Manual = 525,
        AMR = 526
    }
    public enum MeterProtocol
    {
        DLMS = 341,
        NONDLMS = 342
    }

    public enum UserRoleTypeEnum
    {
        SuperAdmin = 1,
        Admin = 2,
        CashCollector = 3,
        MeterReader = 4,
        BillGenerator = 5,
        PaymentReceiver = 6,
        BillProcessor = 7
    }
    public enum ValidationType
    {
        Error = 1,
        Warning
    }

    public enum ConsumerStatusEnum
    {
        Active = 630,
        TemporarilyDisconnected = 631,
        PermanentlyDisconnected = 632
    }

    public enum ProcessTypeEnum
    {
        [Description("Meter Data Reader")]
        METERDATAREADER = 1,

        [Description("Monthly Bill Generation")]
        BILLGENERATION = 2,

        [Description("Bill Print")]
        BILLPRINT = 3,

        [Description("Bill Notification")]
        BILLNOTIFICATION = 4,

        [Description("Payment Processing")]
        PAYMENTPROCESS = 5

        //[Description("Meter Data Validation")]
        //METERDATAVALIDATION = 2,

        //[Description("Bill Generation Verification")]
        //BILLGENERATIONVERIFICATION = 4,

        //[Description("Bill Distribution to Customer")]
        //BILLDISTRIBUTE = 6,
    }

    public enum APIIntegrationDataEnum
    {
        UPDATE_SERVICE_REQUEST_DEMAND_PAYMENT_STATUS,
        UPDATE_NEW_CONNECTION_DEMAND_PAYMENT_STATUS
    }

    public enum SecurityDepositAmountTypeEnum
    {
        FIXED_AMOUNT = 801,
        EXPRESSION = 802
    }

    public enum MeterCategoryTypeEnum
    {
        Smart_Meter = 931,
        Conventional_Meter = 932,
        Non_Smart_Meter = 933
    }

    public enum MeterOwnerTypeEnum
    {
        Nigam_Discom = 841,
        Consumer = 842,
        ThirdParty = 843
    }

    public enum ApplicantTypeEnum
    {
        Owner = 851,
        Tenant = 852,
        Company = 853
    }

    public enum ConsumerTransferTypeEnum
    {
        ChangeOver = 921,
        ReverseCHangeOver = 922,
        SwitchOver = 923,
    }

    public enum ParameterConfigEnum
    {
        Bill_Calculation_BaseDay_Buffer, 
    }
}