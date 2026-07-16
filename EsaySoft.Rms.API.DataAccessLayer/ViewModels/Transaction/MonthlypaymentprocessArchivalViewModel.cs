using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class MonthlypaymentprocessArchivalViewModel : BaseEntity
    {
        public long Id { get; set; }
        public long Monthlypaymentprocessid { get; set; }

        public long? Paymentcollectionid { get; set; }

        public int? Monthlypaymentprocessmonth { get; set; }

        public int? Monthlypaymentprocessyear { get; set; }

        public long? Consumerid { get; set; }

        public int? Divisionid { get; set; }

        public int? Subdivisionid { get; set; }

        public int? Billinggroupid { get; set; }

        public int? Tariffcategoryid { get; set; }

        public decimal? Payableamount { get; set; }

        public decimal? Paidamount { get; set; }

        public decimal? Dueamount { get; set; }

        public string? Paymentprocessstatus { get; set; }

        public decimal? Totaladjustmentamount { get; set; }
        public DateTime? Paymentprocessdate { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public bool IsCancelled { get; set; }
        public int CancelledBy { get; set; }
        public string? CancelReason { get; set; }
        public int CancelReasonId { get; set; }
        public string? CancelOtherReason { get; set; }
        public List<MonthlypaymentprocessdetailArchivalViewModel>? MonthlyPaymentProcessDtlslArchval { get; set; }
    }

    public class MonthlypaymentprocessdetailArchivalViewModel
    {
        public long Id { get; set; }
        public long Monthlypaymentprocessdetailid { get; set; }

        public long? Monthlypaymentprocessid { get; set; }

        public long? Paymentcollectionid { get; set; }

        public int? Tariffcategoryid { get; set; }

        public long? Tariffcomponentid { get; set; }

        public decimal? Componentamount { get; set; }

        public decimal? Componentpaidamount { get; set; }

        public decimal? Componentdueamount { get; set; }

        public decimal? Totaladjustmentamount { get; set; }

        public DateTime? Paymentadjustmentdate { get; set; }
        public bool IsCancelled { get; set; }
        public int CancelledBy { get; set; }
        public string? CancelReason { get; set; }
        public bool IsDeleted { get; set; }
        public int CancelReasonId { get; set; }
        public DateTime CreatedOn { get; set; }

        public int? Createdby { get; set; }

        public DateTime? UpdatedOn { get; set; }

        public int? Updatedby { get; set; }
        public bool IsActive { get; set; }
    }
}
