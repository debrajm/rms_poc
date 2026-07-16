using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class RebateMaster : BaseEntity
    {
        public long RebateMasterId { get; set; }
        public Guid? RebateMasterAltId { get; set; }
        public string? RebateMasterSysCode { get; set; }
        public string? RebateMasterShortDesc { get; set; }
        public string? RebateMasterLongDesc { get; set; }

        /// <summary>
        /// Lookup Value --> REBATE_TYPE
        /// 701 = Rebate, 702 = Discount
        /// </summary>
        public int RebateType { get; set; }

        /// <summary>
        /// Lookup Value --> REBATE_BASED_TYPE
        /// 721 = Tarif Component, 722 = Billing Group, 723 = Billing Amount, 724 = Consumption, 725 = On Timely Payment, 726 = On Payment Method, 727 = Advance Payment, 728 = Prepaid Billing
        /// </summary>
        public int RebateBasedOn { get; set; }

        /// <summary>
        /// Lookup Value --> REBATE_VALUE_TYPE
        /// 741 = Amount, 742 = Slab, 743 = Months
        /// </summary>
        public int RebateValueType { get; set; }

        /// <summary>
        /// Lookup Value --> REBATE_CALCULATION_TYPE
        /// 761 = Fixed Amount, 762 = Percentage
        /// </summary>
        public int RebateCalculationType { get; set; }

        /// <summary>
        /// Lookup Value --> PAYMENT_TYPE
        /// 301 = Cash, 302 = Cheque, 303 = Credit / Debit Card, 304 = Wallet, 305 = Net Banking, 306 = UPI
        /// </summary>
        public int? PaymentMethodType { get; set; }

        public decimal RebateValue { get; set; }

        public int? RebateConditionValue { get; set; }
        public int? Utilityid { get; set; }
        public int? Serviceid { get; set; }

        public virtual ICollection<RebateSlab>? RebateSlabs { get; set; }
        public virtual ICollection<RebateTariffMapping>? RebateTariffMappings { get; set; }
        public virtual ICollection<RebateConsumerMapping>? RebateConsumerMappings { get; set; }
        public virtual ICollection<RebateTariffPlanMapping>? RebateTariffPlans { get; set; }
        public virtual ICollection<BillingRebateDetail>? BillingRebateDetails { get; set; }
    }
}
