namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class FinancialYearViewModel
    {
        public int Id { get; set; }
        public int Companyid { get; set; }
        public int Serviceid { get; set; }
        public Guid Financialyearaltid { get; set; }
        public string Finyearcode { get; set; } = string.Empty;
        public string Finyearname { get; set; } = string.Empty;
        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }
        public DateTime? Createddate { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Updateddate { get; set; }
        public string? Updatedby { get; set; }
        public bool? Isactive { get; set; }
        public bool? Isdelete { get; set; }
        public int TotalRowNo { get; set; }
        public List<FinancialYearDetailViewModel>? financialYearDetailVM { get; set; }
    }
}
