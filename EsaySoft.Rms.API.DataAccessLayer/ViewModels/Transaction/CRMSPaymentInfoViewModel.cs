namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class CRMSPaymentInfoViewModel 
    {
        public long Id { get; set; }
        public string? ConsumerApplicationNo { get; set; }
        public long CRMServiceRequestId { get; set; }
        public string? ReferenceNo { get; set; }
        public string? ApplicantName { get; set; }
        public string? ConnectionType { get; set; }
        public string? Office { get; set; }
        public string? SupplyType { get; set; }
        public string? LoadType { get; set; }
        public string? Phase { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? TariffCategory { get; set; }
        public decimal TotalPayableAmount { get; set; }
        public decimal? DueAmount { get; set; }
        public long? ConsumerId { get; set; }

        public List<CRMSPaymentDetailViewModel> PaymentDetails { get; set; } = new List<CRMSPaymentDetailViewModel>();
    }

    public class ServiceRequestDemandStatusUpdateModel
    {
        public long ServiceRequestPaymentId { get; set; }
        public string? ServiceRequestNo { get; set; }
        public string? ReferenceNo { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? PaymentMode { get; set; }
        public string? ReceiptNo { get; set; }
        public string? PaymentReceiptBy { get; set; }
        public long? PaymentReceiptId { get; set; }
    }
}
