namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class ConsumerBillDetail
    {
        public List<BillComponent>? BillComponents { get; set; }
        public List<BillComponentDetails>? BillComponentDetails { get; set; }
        public string? Consumername { get; set; }
        public string? Tariffcategory { get; set; }
        public long Billno { get; set; }
        public DateTime Billdate { get; set; }
        public decimal Totalbillamount { get; set; }
        public string? Divisiondesc { get; set; }
        public string? Subdivisionname { get; set; }
        public string? Billinggroupdesc { get; set; }
        public string? Yearmonth { get; set; }
        public DateTime? BillDueDate { get; set; }
        public decimal? RebateAmount { get; set; }
        public decimal? PayableAmount { get; set; }
        public string? ConsumerNo { get; set; }
        public string? Msn { get; set; }
        public decimal? SubsidyAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? ArrearAmount { get; set; }
        public decimal? ConsumeUnit {  get; set; }
        public decimal? AdjustAmount { get; set; }
    }

    public class BillComponent
    {
        public string? Tariffcomponentlongdesc { get; set; }
        public decimal Totalprice { get; set; }
    }
    public class BillComponentDetails
    {
        public int Todmeterconfigid { get; set; }
        public string? Todconfigdesc { get; set; }
        public decimal Todprice { get; set; }
        public decimal Todunit { get; set; }
        public decimal Todamount { get; set; }     
    }

    public class BillModel()
    {
        public List<BillDetails>? billdetails { get; set; }
        public bool Iscancellable { get; set; }
        public string? StatusMessage { get; set; }
    }
    public class BillDetails()
    {
        public long? BillNo { get; set; }
        public long? ConsumerID { get; set; }
        public string? ConsumerNo { get; set; }
        public decimal? Totalbillamount { get; set; }
        public string? Tariffcategorydesc { get; set; }

        public string? SupplyType { get; set; }

        public decimal? Paybleamount { get; set; }
        public decimal? Paidamount { get; set; }

    }
}
