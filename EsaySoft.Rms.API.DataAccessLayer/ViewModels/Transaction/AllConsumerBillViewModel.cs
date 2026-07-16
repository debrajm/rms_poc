using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    //arunp git comment

    public class ConsumerBillModel
    {
        public List<AllConsumerBillViewModel>? ConsumerBillViewModels { get; set; }
        public ConsumerMeterInfolViewModel? ConsumerMeterInfolViewModel { get; set; }
    }

    public class AllConsumerBillViewModel
    {
        public long Billno { get; set; }
        public long ConsumerId { get; set; }
        public string? Consumernumber { get; set; }
        public string? Consumername { get; set; }
        public string? Tariffcategorydesc { get; set; }
        public DateTime Createddate { get; set; }
        public decimal Totalbillamount { get; set; }
        public string? Tariffcomponentlongdesc { get; set; }
        public decimal Totalprice { get; set; }
        public string? Divisiondesc { get; set; }
        public string? Subdivisionname { get; set; }
        public string? Billinggroupdesc { get; set; }
        public string? Yearmonth { get; set; }
        public decimal NetArrears { get; set; }
        public decimal Adjustments { get; set; }
        public decimal InterestArrears { get; set; }
        public decimal NetBillAmount { get; set; }
        public string? ConsumerAddress { get; set; }
        public string? OldConsumerId { get; set; }
        public decimal UnitPrice { get; set; }
        public string? UPIId { get; set; }
        public decimal PreviousPaidAmount { get; set; }
    }

    public class ConsumerMeterInfolViewModel
    {
        public string? BillingGrp { get; set; }
        public string? Tariff { get; set; }
        public string? Category { get; set; }
        public decimal ConLoad { get; set; }
        public decimal SancLoad { get; set; }
        public string? MeterNo { get; set; }
        public decimal CurrentReading { get; set; }
        public decimal PreviousReading { get; set; }
        //MF
        public decimal CurrentConsumption { get; set; }
        public decimal Cf { get; set; }
        public DateTime? PreviousReadingDate { get; set; }
        public DateTime? CurrentReadingDate { get; set; }

    }
}
