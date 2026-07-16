namespace EsaySoft.Rms.API.RequestModel
{
    public class BulkBillCancellationSearchRequest
    {
        public long BillGroupId { get; set; }
        public int FinYearId { get; set; }
        public int FinYearDetailId { get; set; }
        public int[]? AdminHierarchyIds { get; set; }
        public int[]? SupplyType { get; set; }
        public int[]? TarrifCode { get; set; }
    }
}
