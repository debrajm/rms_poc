namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class BillGenerationViewModel
    {
        public int Id { get; set; }
        public List<ConsumerDetail>? ConsumerDetails { get; set; }
    }

    public class ConsumerDetail()
    {
        public int Consumerid { get; set; }
        public int Consumeunit { get; set; }
        public string? Billyear { get; set; }
        public string? Billmonth { get; set; }
        public int Divisionid { get; set; }
        public int Subdivisionid { get; set; }
        public int Billgroupid { get; set; }
    }
    public class ConsumerUnitVM()
    {
        public int ConsumerId { get; set; }
        public string? PrvConsumerId { get; set; }
        public decimal? ConsumeUnit { get; set; }
        public int Divisionid { get; set; }
        public int Subdivisionid { get; set; }
        public int Billgroupid { get; set; }
        public string? MeterId { get; set; }
        public int ConsumerTypeId { get; set; }
        public string? ServiceType { get; set; }
        public int TariffCategoryId { get; set; }
        public int FinYearId { get; set; }
        public int FinYearDetailId { get; set; }
        public bool IsBillExist { get; set; }
    }

    public class ConsumerBillGenerationSummaryViewModel
    {
        public long BillingGroupId { get; set; }
        public string? BillingGroupDesc { get; set; }
        public string? BillingGroupSysCode { get; set; }
        public int TotalConsumer { get; set; }
        public int TotalDisconnectConsumer { get; set; }
        public int TotalToBeBilledConsumer { get; set; }
        public int TotalReadingReceived { get; set; }
        public int TotalValidMeterReading { get; set; }
        public int TotalInvalidMeterReading { get; set; }
        public int TotalBilledConsumer { get; set; }
        public int TotalUnBilledConsumer { get; set; }
    }
}
