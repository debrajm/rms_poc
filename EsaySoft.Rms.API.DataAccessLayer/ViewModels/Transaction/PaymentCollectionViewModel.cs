using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class PaymentCollectionViewModel
    {
        public long Paymentcollectionid { get; set; }
        public long? PaymentCollectionDetailId { get; set; }
        public int? Paymentcollectionmonth { get; set; }
        public int? Paymentcollectionyear { get; set; }
        public long? Consumerid { get; set; }
        public int? AdminHierarchyId { get; set; }
        public int? Billinggroupid { get; set; }
        public string? Paymentmode { get; set; }
        public DateTime? Paymentcollectiondate { get; set; }
        public decimal? Payableamount { get; set; }
        public decimal Paidamount { get; set; }
        public decimal? TotalPaidAmount { get; set; }
        public decimal? Dueamount { get; set; }
        public string? Paymentcollectionstatus { get; set; }
        public string? Chequeno { get; set; }
        public DateTime? Chequedate { get; set; }
        public string? IFSCCode { get; set; }
        public string? Trasactionno { get; set; }
        public DateTime? Trasactiondate { get; set; }
        public int? Billrefid { get; set; }
        public long BillingHeaderId { get; set; }
        public string? Prvconsumerid { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public string? Receiptrefno { get; set; }
        public string? Gateway { get; set; }
        public string? Utilitytype { get; set; }
        public string? Draweebank { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? CancelReasonId { get; set; }
        public string? CancelReason { get; set; }
        public List<PaymentCollectionDetailsViewModel>? PaymentCollectionDetailsVM { get; set; }
    }

    public class PaymentCollectionDumpViewModel
    {
        public string? Consumerid { get; set; }
        public string? ConsumerNo { get; set; }
        public DateTime Paymentcollectiondate { get; set; }
        public string? Paymentmode { get; set; }
        public string? ReceiptRefNo { get; set; }
        public decimal Paidamount { get; set; }
        //public string Paymentcollectionstatus { get; set; }
        public string? TnxRefNo { get; set; }
        public string? Bank { get; set; }
        public string? Gateway { get; set; }
        public string? Utilitytype { get; set; }
        public int TotalRowNo { get; set; }
    }

    public class PaymentCollectionDetailsViewModel
    {
        public string? ErrorStatus { get; set; }
        public long Paymentcollectiondetailid { get; set; }
        public long Paymentcollectionid { get; set; }
        public int? Paymentcollectionmonth { get; set; }
        public int? Paymentcollectionyear { get; set; }
        public long? Billrefid { get; set; }
        public long Consumerid { get; set; }
        public string? PaymentReceiptNo { get; set; }
        public DateTime Paymentcollectiondate { get; set; }
        public decimal? Payableamount { get; set; }
        public decimal Paidamount { get; set; }
        public decimal? Dueamount { get; set; }
        public string? Paymentmode { get; set; }
        public string? Paymentcollectionstatus { get; set; }
        public string? Chequeno { get; set; }
        public DateTime? Chequedate { get; set; }
        public string? Draweebank { get; set; }
        public string? Trasactionno { get; set; }
        public DateTime? Trasactiondate { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? CancelReasonId { get; set; }
        public string? CancelReason { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? Createdby { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? Updatedby { get; set; }
        public bool Isactive { get; set; }
        public bool Isdeleted { get; set; }
        public long? BillingHeaderId { get; set; }
        public long? Billinggroupid { get; set; }
        public bool? Isprocessed { get; set; }
        public decimal? ConsumerCredit { get;  set; }
        public bool IsCleared { get; set; }
        public DateTime? ClearedOn { get; set; }
    }

    public class PaymentCancelByBillIdParams
    {
        public IFormFile? File { get; set; }
        public int RefId { get; set; }
        public int CancelReasonId { get; set; }
        public string? CancelReason { get; set; }
        public string? CancelOtherReason { get; set; }
        public string? ReceiptNumber { get; set; }
    }
    public class PaymentCollectionValidationStatusVM
    {
        public int TotalRecord { get; set; }
        public int ValidRecord { get; set; }
        public int InValidRecord { get; set; }
    }
    public class PaymentCollectionValidationInfoViewModel
    {
        public long PaymentCollectionImportDumpId { get; set; }
        public long BillNo { get; set; }
        public int? ValidationType { get; set; }
        public string? PropertyName { get; set; }
        public string? Message { get; set; }
        public DateTime? CreatedOn { get; set; }
    }

    public class PaymentCollectionViewModelv2
    {
        public long Paymentcollectionid { get; set; }
        public long? Consumerid { get; set; }
        public string? Paymentmode { get; set; }
        public DateTime? Paymentcollectiondate { get; set; }
        public decimal? Paidamount { get; set; }
        public decimal? Dueamount { get; set; }
        public long Paymentcollectiondetailid { get; set; }
    }

    
}