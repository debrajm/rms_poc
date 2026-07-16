namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class PaymentProcessViewModel
    {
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
        public long Monthlypaymentprocessdetailid { get; set; }

        public long? Tariffcomponentid { get; set; }

        public decimal? Componentamount { get; set; }

        public decimal? Componentpaidamount { get; set; }

        public decimal? Componentdueamount { get; set; }

        public DateTime? Paymentadjustmentdate { get; set; }
    }
}
