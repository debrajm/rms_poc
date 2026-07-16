namespace TaskScheduler.Models
{
    public class CRMSPaymentInfoViewModel
    {
        public long Id { get; set; }

        public string ConsumerApplicationNo { get; set; }

        public long CRMServiceRequestId { get; set; }

        public string? ReferenceNo { get; set; }

        public string ApplicantName { get; set; }

        public string? ConnectionType { get; set; }

        public string? Office { get; set; }

        public string? SupplyType { get; set; }

        public string? LoadType { get; set; }

        public string? Phase { get; set; }

        public string? TariffCategory { get; set; }

        public decimal TotalPayableAmount { get; set; }

        public decimal? DueAmount { get; set; }
    }

    public class DemandNoteDataResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<CRMSPaymentInfoViewModel> Data { get; set; }
    }
}
