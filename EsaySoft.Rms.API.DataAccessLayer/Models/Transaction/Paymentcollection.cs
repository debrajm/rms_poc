using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{
    public class Paymentcollection : BaseEntity
    {
        public long Paymentcollectionid { get; set; }
        public int? Paymentcollectionmonth { get; set; }
        public int? Paymentcollectionyear { get; set; }
        public long BillingHeaderId { get; set; }
        public long Consumerid { get; set; }
        public int? Divisionid { get; set; }
        public int? Subdivisionid { get; set; }
        public int AdminHierarchyId { get; set; }
        public long Billinggroupid { get; set; }
        public decimal? Payableamount { get; set; }
        public decimal Paidamount { get; set; }
        public decimal? Dueamount { get; set; }
        public string Paymentcollectionstatus { get; set; } = string.Empty;
        public long? Billrefid { get; set; }
        public string Prvconsumerid { get; set; } = string.Empty;
        public int Finyearid { get; set; }
        public int Finyeardetailid { get; set; }
        public string? CancelReason { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? CancelReasonId { get; set; }

        //public long? FileId { get; set; }
        public virtual ICollection<PaymentcollectionDetail> PaymentcollectionDetails { get; set; } = new List<PaymentcollectionDetail>();
        public virtual ICollection<Monthlypaymentprocess> Monthlypaymentprocesses { get; set; } = new List<Monthlypaymentprocess>();
        public virtual ICollection<PaymentPosting>? PaymentPostings { get; set; }
        public virtual BillingHeader? BillingHeader { get; set; }
        public virtual Adminhierarchy? AdminHierarchy { get; set; }
        public virtual Billinggroup? Billinggroup { get; set; }
    }
}
