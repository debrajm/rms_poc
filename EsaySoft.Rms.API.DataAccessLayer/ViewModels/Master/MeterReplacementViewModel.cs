namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class MeterReplacementViewModel
    {
        public int ConsumerId { get; set; }
        public int MeterId { get; set; }
        public int ConsumerWiseMeterId { get; set; }
        public string? MeterNo { get; set; }
        public decimal OldMeterCurrentReading { get; set; }
        public decimal OldMeterExtraReading { get; set; }
        public DateTime OldMeterReadingDate { get; set; }
        public string? OldMeterSerialNo { get; set; }
        public string? OldMeterTerminalSeralNo { get; set; }
        public string? OldMeterBoxSealNo { get; set; }
        public int OldMeterManufacturerYear { get; set; }
        public string? OrderNo { get; set; }
        public DateTime OrderDate { get; set; }
        public int OrderType { get; set; }
        public DateTime MCODateTime { get; set; }
        public int MeterReplacementReasonId { get; set; }
        public int NewMeterId { get; set; }
        public string NewMeterNo { get; set; }=string.Empty;
        public int NewMeterPhaseId { get; set; }
        public int NewMeterCategoryId { get; set; }
        public decimal NewMeterInitialReading { get; set; }
        public DateTime MeterInstallDate { get; set; }
        public string? NewMeterSerialNo { get; set; }
        public string? NewMeterTerminalSeralNo { get; set; }
        public string? NewMeterBoxSealNo { get; set; }
        public int NewMeterManufacturerYear { get; set; }
        public string? TenderNo { get; set; }
    }
}
