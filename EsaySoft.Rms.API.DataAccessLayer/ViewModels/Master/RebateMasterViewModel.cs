using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class RebateMasterViewModel 
    {
        public long RebateMasterId { get; set; }
        public Guid? RebateMasterAltId { get; set; }
        public string? RebateMasterSysCode { get; set; }
        public string? RebateMasterShortDesc { get; set; }
        public string? RebateMasterLongDesc { get; set; }

        /// <summary>
        /// Lookup Value
        /// 691 = Rebate, 692 = Discount
        /// </summary>
        public int RebateType { get; set; }
        public string? RebateTypeDesc { get; set; }

        /// <summary>
        /// Lookup Value
        /// 701 = Tarif Component, 702 = Billing Group, 703 = Billing Amount, 704 = Consumption, 705 = On Timely Payment, 706 = On Payment Method, 707 = Advance Payment, 708 = Prepaid Billing
        /// </summary>
        public int RebateBasedOn { get; set; }
        public string? RebateBasedOnDesc { get; set; }

        /// <summary>
        /// Lookup Value
        /// 711 = Amount, 712 = Slab, 713 = Months
        /// </summary>
        public int RebateValueType { get; set; }
        public string? RebateValueTypeDesc { get; set; }

        /// <summary>
        /// Lookup Value
        /// 721 = Fixed Amount, 722 = Percentage
        /// </summary>
        public int RebateCalculationType { get; set; }
        public string? RebateCalculationTypeDesc { get; set; }


        /// <summary>
        /// Lookup Value --> PAYMENT_TYPE
        /// 301 = Cash, 302 = Cheque, 303 = Credit / Debit Card, 304 = Wallet, 305 = Net Banking, 306 = UPI
        /// </summary>
        public int? PaymentMethodType { get; set; }
        public string? PaymentMethodTypeDesc { get; set; }

        public decimal RebateValue { get; set; }
        public int? RebateConditionValue { get; set; }
        public int? Utilityid { get; set; }
        public string? UtilityDesc { get; set; }
        public int? Serviceid { get; set; }
        public int TotalRowNo { get; set; }
        public List<RebateSlabViewModel>? RebateSlabDetailViewModel { get; set; }
        public bool IsBillGenerated { get; set; }
    }
}
