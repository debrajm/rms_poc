namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class ConsumerBillInfoViewModel
    {
        public List<TariffComponentViewModel>? TariffComponents { get; set; }

        #region Consumer Generate Bill
        public string? Consumer_Name { get; set; }
        public long Consumer_Id { get; set; }
        public string? ConsumerNo { get; set; }
        public string? Prvconsumerid { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string?  Phone_No { get; set; }
        public string? District { get; set; }
        public int? DistrictId { get; set; }
        public string? State { get; set; }
        public int? StateId { get; set; }
        public int Pincode { get; set; }
        public string? Tariff_Category { get; set; }
        public long? Bill_No { get; set; } = 0;
        public DateTime? Bill_Date { get; set; } = DateTime.Now;
        public DateTime? Bill_Due_Date { get; set; } = DateTime.Now;
        public decimal? Total_Bill_Amount { get; set; } = 0;
        public string? Division_Description { get; set; }
        public int? DivisionId { get; set; }
        public string? Sub_Division_Name { get; set; }
        public int? SubdivisionId { get; set; }
        public string? Billing_Group_Description { get; set; }
        public long BillinggroupId { get; set; }
        public int? BillMonth { get; set; }
        public int? BillYear { get; set; }
        public string? BillMonthName { get; set; }
        public decimal? LastMonth_Due_Amount { get; set; } = 0;
        public string? ReceiptRefNo { get; set; }
        public string? Chequeno { get; set; }

        public DateTime? Chequedate { get; set; }

        public string? Draweebank { get; set; }

        public string? Trasactionno { get; set; }

        public DateTime? Trasactiondate { get; set; }
        public string? Gateway { get; set; }
        #endregion
        public string? ErrorStatus { get; set; }
        public decimal? MinPaymentAmount { get; set; }
        public int? FinyearId { get; set; }
        public int? FinyearMonthId { get; set; }
        public decimal? CurrDueAmount { get; set; } = 0;
        public decimal? PaidAmount { get; set; } = 0;
        public decimal? PayableAmount { get; set; } = 0;
        public DateTime? PaymentDate { get; set; }
        public string? Message { get; set; }
        public List<PaymentCollectionDetailsViewModel>? paymentCollectionDetails { get; set; }
        public int? AdminHierarchyId { get; set; }
        public long? BillingHeaderId { get; set; }
        public string? AdminHierarchyDesc { get; set; }
    }

    public class TariffComponentViewModel
    {
        public string? Tariff_Component_Desc { get; set; }
        public decimal Total_Price { get; set; }
    }

    public class BillingDetailsViewModel
    {
        public string? ConsumerNo { get; set; }
        public string? ConsumerName { get; set; }
        public long? ConsumerId { get; set; }
        public string? Prvconsumerid { get; set; }
        public string? Meterid { get; set; }
        public decimal? MeterPastReading { get; set; }
        public decimal? MeterCurrReading { get; set; }
        public decimal? MeterConsumeUnits { get; set; }
        public decimal? TotalBillAmount { get; set; }
        public DateTime Billdate { get; set; }
        public DateTime? Paymentdate { get; set; }
        public string? PaymentMode { get; set; }
        public decimal? PaidAmount { get; set; }
        public string? ReceiptRefNo { get; set; }
        public long? BillId { get; set; } = 0;
        public string? PaymentStatus { get; set; }
        public DateTime? ScheduledDate { get; set; }
    }

    public class BillingHdrDetailsViewModel
    {
        public long? BillNo { get; set; }
        public int? TariffCategoryId { get; set; }
        public int? TariffComponentId { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? DueAmount { get; set; }
        public decimal? TotalSubsidyAmount { get; set; }
        public long? BillingHeaderId { get; set; }
    }
    public class BillingHdrInfoViewModel
    {
        public long? BillNo { get; set; }
        public long? ConsumerId { get; set; }
        public int? TariffCategoryId { get; set; }
        public int? AdminHierarchyId { get; set; }
        public long? BillingGroupId { get; set; }
        public long? BillingHeaderId { get; set; }
        public decimal? TotalPayableAmount { get; set; }
        public decimal? CurrentDueAmount { get; set; }
        public DateTime? BillDueDate { get; set; }
        public decimal? ConsumerAdvanceAmount { get; set; }
        }
}
