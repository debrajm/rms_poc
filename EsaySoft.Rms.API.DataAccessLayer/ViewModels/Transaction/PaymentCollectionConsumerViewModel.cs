namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class PaymentCollectionConsumerViewModel
    {
        public long? Consumerid { get; set; }
        public string? Consumername { get; set; }
        public int? Tariffcategoryid { get; set; }
        public string? Tariffcategoryshortdesc { get; set; }
        public long? Billinggroupid { get; set; }
        public string? Billinggroupdesc { get; set; }
        public decimal? Payableamount { get; set; }
        public DateTime? Paymentcollectiondate { get; set; }
        public string? Paymentcollectionstatus { get; set; }
        public int TotalRowNo { get; set; }
    }

    public class PaymentCollectionStatusViewModel
    {
        public List<PaymentCollectionConsumerViewModel>? PaymentCollectionConsumers { get; set; }
        public int CollectionStatus { get; set; }
    }

    public class PaymentCollectionConsumerWiseViewModel
    {
        public long? Consumerid { get; set; }
        public string? ConsumerNo { get; set; }
        public string? OldConsumerid { get; set; }
        public string? Consumername { get; set; }
        public int? Tariffcategoryid { get; set; }
        public string? Tariffcategoryshortdesc { get; set; }
        public long? Billinggroupid { get; set; }
        public string? Billinggroupdesc { get; set; }
        public decimal? Payableamount { get; set; }
        public decimal? Paidamount { get; set; }
        public decimal? Adjustmentamount { get; set; }
        public DateTime? Processingdate { get; set; }
        public long BillId { get; set; }
    }
}
