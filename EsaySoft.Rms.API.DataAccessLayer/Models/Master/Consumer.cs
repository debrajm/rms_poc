using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Consumer : BaseEntity
{
    public long Consumerid { get; set; }
    public long? PersonId { get; set; }
    public string? ConsumerNo { get; set; }
    public string? LegacyConsumerCode { get; set; }
    public string? Fullname { get; set; }
    public string? Accountno { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int Adminhierarchyid { get; set; }
    public int? NetworkHierarchyId { get; set; }
    public string? Walkingsequence { get; set; }
    public string? Organizationtype { get; set; }
    public string? Connectiontype { get; set; }
    public string? Prvconsumerid { get; set; }
    public long Billinggroupid { get; set; }
    public long Billingcycleid { get; set; }
    public int BillDay { get; set; }
    public string Meterid { get; set; } = string.Empty;
    /// <summary>
    /// value --> High, Medium, Low (from lookup table)
    /// </summary>
    public int ConsumerPriority { get; set; }
    public decimal? Initialmeterunits { get; set; }
    public int? AreaTypeid { get; set; }
    public bool? IsPublish { get; set; }
    public decimal? CreditBalence { get; set; }
    public string? MDMConsumerId { get; set; }
    public string? ConsumerNoPrefix { get; set; }
    public int ConsumerSequenceNo { get; set; }
    public string? ApplicationNo { get; set; }
    public int ConsumerStatus { get; set; }
    public DateTime? StatusChangeDate { get; set; }
    public string? ServiceAccountNo { get; set; }
    public bool BillPrintRequired { get; set; }
    public bool IsEbillRequired { get; set; }
    public int ApplicantType { get; set; }
    public bool IsDiscomEmployee { get; set; }
    public string? DiscomeEmpCode { get; set; }
    public string? DiscomGradeDesignation { get; set; }
    public int? ConnectionPurposeId { get; set; }
    public int? ConsumerTransferTypeId { get; set; }
    public DateTime? ConsumerTransferDate { get; set; }

    public Person? Person { get; set; }
    public Adminhierarchy? Adminhierarchy { get; set; }
    public NetworkAdminhierarchy? NetworkHierarchy { get; set; }
    public Billinggroup? Billinggroup { get; set; }
    public ConnectionPurpose? ConnectionPurpose { get; set; }
    public virtual ICollection<ConsumerWiseMeter>? ConsumerWiseMeters { get; set; }
    public virtual ICollection<PaymentPosting>? PaymentPostings { get; set; }
    public virtual ICollection<ConsumerMeterInstallationInfo>? ConsumerMeterInstallationInfos { get; set; }
    public virtual ICollection<ConsumerSupplyInfo>? ConsumerSupplyInfos { get; set; }
    public virtual ICollection<RebateConsumerMapping>? RebateConsumerMappings { get; set; }
    public virtual ICollection<BillingHeader>? BillingHeaders { get; set; }
    public virtual ICollection<Consumertariffcategorysupplytype>? Consumertariffcategorysupplytypes { get; set; } = new List<Consumertariffcategorysupplytype>();
    public virtual ICollection<CRMSPaymentInfo>? CRMSPaymentInfos { get; set; } = new List<CRMSPaymentInfo>();
    public virtual ICollection<ConsumerChangeHistory>? ConsumerChangeHistories { get; set; }
    public virtual ICollection<ConsumerConnectionHistory>? ConsumerConnectionHistories { get; set; }
    public virtual ICollection<ConsumerBillingSummary>? ConsumerBillingSummaries { get; set; }
    public virtual ICollection<ConsumerAdvanceDetail>? ConsumerAdvanceDetails { get; set; }
    public virtual ICollection<ConsumerBankInfo>? ConsumerBankInfos { get; set; }
    public virtual ICollection<ConsumerTransferInfo> ConsumerTransferInfos { get; set; }
}
