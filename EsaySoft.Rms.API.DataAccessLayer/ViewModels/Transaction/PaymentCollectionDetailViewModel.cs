namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class PaymentCollectionDetailViewModel
    {
        public int TotalConsumer { get; set; }
        public int PaymentCollect { get; set; }
        public int DivisionId { get; set; }
        public int SubDivisionId { get; set; }
        public string? Division { get; set; }
        public string? SubDivision { get; set; }
        public long Billinggroupid { get; set; }
        public string? Billinggroupdesc { get; set; }
        public string? Paymentcollectionstatus { get; set; }
    }
}
