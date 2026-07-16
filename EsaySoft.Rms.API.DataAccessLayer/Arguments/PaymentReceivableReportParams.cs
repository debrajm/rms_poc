namespace EsaySoft.Rms.API.DataAccessLayer.Arguments
{
    public class PaymentReceivableReportParams
    {
        public int DivisionId { get; set; }
        public int SubDivisionId { get; set; }
        public int BillGrpId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string? MonthName { get; set; }
    }

    public class BillPaymentSummaryReportParams
    {
        public int DivisionId { get; set; }
        public int SubDivisionId { get; set; }
        public int BillGrpId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string? MonthName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? FinyrId { get; set; }
        public int? FinyrMonthId { get; set; }
    }

}
