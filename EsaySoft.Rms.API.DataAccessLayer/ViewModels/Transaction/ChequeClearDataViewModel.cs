using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class ChequeClearDataViewModel
    {
        public long PaymentCollectionDetailid { get; set; }
        public long ConsumerId { get; set; }
        public string? ConsumerNo { get; set; }
        public string? ConsumerName { get; set; }
        public string? BillNo { get; set; }
        public string? BillMonth { get; set; }
        public decimal BillAmount { get; set; }
        public string? ReceiptNo { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? ChequeNo { get; set; }
        public DateTime? ChequeDate { get; set; }
        public decimal PaidAmount { get; set; }
        public string? IFSCCode { get; set; }
        public string? BankName { get; set; }
    }

    public class CheueClearSearchParam : BaseSearchShortParams
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? ChequeNo { get; set; }
        public string? IFSCCode { get; set; }
        [JsonIgnore]
        public IList<int> AdminHierarchyIds { get; set; } = new List<int>();
    }
}