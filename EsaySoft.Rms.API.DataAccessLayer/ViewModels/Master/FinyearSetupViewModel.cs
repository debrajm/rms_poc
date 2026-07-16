namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class FinyearSetupViewModel
    {
        public int Id { get; set; }
        public int Companyid { get; set; }
        public int Serviceid { get; set; }
        public string? CompanyName { get; set; }
        public string? ServiceName { get; set; }
        public int Startmonth { get; set; }
        public int Endmonth { get; set; }
        public DateTime? Createddate { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Updateddate { get; set; }
        public string? Updatedby { get; set; }
        public bool? Isactive { get; set; }

        public bool? Isdelete { get; set; }
        public int TotalRowNo { get; set; }
    }
}
