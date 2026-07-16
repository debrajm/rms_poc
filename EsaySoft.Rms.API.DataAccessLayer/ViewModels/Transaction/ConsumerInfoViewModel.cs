using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class ConsumerInfoViewModel
    {
        /// <summary>
        /// Consumer Info with Meter Detail
        /// </summary>
        public long ConsumerId { get; set; }
        public string? PrvConsumerId { get; set; }
        public string? ConsumerName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNo { get; set; }
        public string? BillingGrDesc { get; set; }
        public long? BillingCycleId { get; set; }
        public string? MeterId { get; set; }
        public string? MeterSysCode { get; set; }
        public int MeterType { get; set; }
        public int TotalRowNo { get; set; }
    }

    public class ConsumerInfoValidationStatus
    {
        public int TotalRecord { get; set; }
        public int ValidRecord { get; set; }
        public int InValidRecord { get; set; }

        public static implicit operator ConsumerInfoValidationStatus(int v)
        {
            throw new NotImplementedException();
        }
    }

    public class ConsumerInfoNewViewModel
    {
        /// <summary>
        /// Consumer Info with Meter Detail
        /// </summary>
        public long ConsumerId { get; set; }
        public string? PrvConsumerId { get; set; }
        public string? ConsumerName { get; set; }
        public string? ConsumerNo { get; set; }
        public string? ConsumerCode { get; set; }
        public string? LegacyConsumerCode { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? Fullname { get; set; }
        public string? Email { get; set; }
        public string? Phoneno { get; set; }
        public string? Accountno { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public int? Stateid { get; set; }
        public string? District { get; set; }
        public string? Pincode { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int Adminhierarchyid { get; set; }
        public int? NetworkHierarchyId { get; set; }
        public string? Dtno { get; set; }
        public string? Poleno { get; set; }
        public string? Mruno { get; set; }
        public string? Walkingsequence { get; set; }
        public string? Organizationtype { get; set; }
        public string? Connectiontype { get; set; }
        public string? BillingGroupDesc { get; set; }
        public string? BillingCycle { get; set; }
        public int BillDay { get; set; }
        public string? Meterid { get; set; }
        public decimal? Connectionload { get; set; }
        public decimal? Sanctionload { get; set; }
        public int TotalRowNo { get; set; }
        public long BillingGroupId { get; set; }
        public int BillingCycleId { get; set; }
        public int? AreaTypeid { get; set; }
        public int ConsumerPriority { get; set; }
        public decimal? Initialmeterunits { get; set; }
        public bool? IsPublish { get; set; }
        public decimal? CreditBalence { get; set; }
        public bool IsEbillRequired { get; set; }
        public PersonViewModel? PersonVM { get; set; }
        public ConsumerMeterInstallationInfoViewModel? ConMeterInfoVM { get; set; }
        public ConsumerSupplyInfoViewModel? ConSupplyInfoVM { get; set; }
        public ConsumerWiseMeterViewModel? ConMtrVM { get; set; }
        public ConsumerBankViewModel? ConsumerBank { get; set; }
        public ConsumerTransferInfoViewModel? ChangeOverInfo { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? GuardianName { get; set; }

        public string? DivisionSysCode { get; set; }
        public string? SubDivisionSysCode { get; set; }
        public string? AreaTypeSysCode { get; set; }
        public string? ConsumerPrioritySysCode { get; set; }
        public string? AdminHierarchySysCode { get; set; }
        public string? NetworkHierarchySysCode { get; set; }
        public string? BillingGroupSysCode { get; set; }
        public string? BillingCycleSysCode { get; set; }
        public int ApplicantType { get; set; }
        public string? ApplicantTypeDesc { get; set; }
        public bool IsDiscomEmployee { get; set; }
        public string? DiscomeEmpCode { get; set; }
        public string? DiscomGradeDesignation { get; set; }
        public int? ConnectionPurposeId { get; set; }
        public string? ConnectionPurposeDesc { get; set; }
        public bool? IsChangeOverConsumer { get; set; }
        public string? ConsumerNoPrefix { get; set; }
        public int ConsumerSequenceNo { get; set; }
    }
    public class ConsumerDetails
    {
        public long Consumerid { get; set; }
        public string? ConsumerNo { get; set; }
        public string? Prvconsumerid { get; set; }
        public string? Fullname { get; set; }
        public string? FullAddress { get; set; }
        public string? Email { get; set; }
        public string? Phoneno { get; set; }
        public string? AdminHierarchyCode { get; set; }
        public string? Section { get; set; }
        public string? Poleno { get; set; }
        public string? TariffCategory { get; set; }
        public string? Category { get; set; }
        public string? ConnectionType { get; set; }
        public string? VoltageLevel { get; set; }
        public decimal? ConnectedLoad { get; set; }
        public decimal? SanctionedLoad { get; set; }
        public string? ConnectionStatus { get; set; }
        public DateTime? DateOfConnection { get; set; }
        public string? PaymentType { get; set; }
        public string? LoadType { get; set; }
        public string? BillingGroup { get; set; }
        public string? Billingcycle { get; set; }
        public MeterDetails? MeterDetails { get; set; }
    }

    public class MeterDetails
    {
        public string? Meterid { get; set; }
        public string? FullAddress { get; set; }
        public string? MeterLocation { get; set; }
        public string? Phase { get; set; }
        public long? Displaydigit { get; set; }
        public int? MF { get; set; }
        public decimal? LastMeterReading { get; set; }
        public bool? IsActiveMeter { get; set; }
        public string? Metermanufacturename { get; set; }
        public DateTime? MeterInstallDate { get; set; }
    }
    public class ConsumerSupplyTypeViewModel
    {
        public int? SupplyTypeId { get; set; }
        public string? SupplyTypeCode { get; set; }
        public string? SupplyTypeDesc { get; set; }
    }
    public class ConsumerAdminHierarchyViewModel
    {
        public int AdminHierarchyId { get; set; }
        public string AdminHierarchySyscode { get; set; } = string.Empty;
        public string AdminHierarchyShortDesc { get; set; } = string.Empty;
        public int? AdminHierarchyParentId { get; set; }
        public int? AdminHierarchyOrderNo { get; set; }
        public int HierarchyNomenclatureId { get; set; }
        public int? HierarchyNomenclaturLookupId { get; set; }
        public string HierarchyNomenclatureSyscode { get; set; } = string.Empty;
        public string HierarchyNomenclatureShortDesc { get; set; } = string.Empty;
        public List<ConsumerAdminHierarchyViewModel> AdminHierarchyChilds { get; set; } = new();
    }

    public class ConsumerTransferInfoViewModel
    {
        public long Id { get; set; }
        public long ConsumerId { get; set; }
        public int ConsumerTransferTypeId { get; set; }
        public string? NewConsumerNo { get; set; } 
        public string? PremiseNo { get; set; }
        public string? BusinessPartnetNo { get; set; }
        public int UtilityCompanyId { get; set; }
        public string? UtilityCompanyName { get; set; }
        public DateTime TransferFromDate { get; set; }
        public DateTime? TransferEndDate { get; set; }
        public string? Remarks { get; set; }
        public string? ConsumerTransferTypeDesc { get; set; }
    }
}
