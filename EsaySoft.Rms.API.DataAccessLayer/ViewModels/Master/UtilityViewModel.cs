namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class UtilityViewModel
    {
        public int Utilityid { get; set; }

        public Guid Utilityaltid { get; set; }

        public string? Utilitysyscode { get; set; }

        public string? Utilityshortdesc { get; set; }

        public string? Utilitylongdesc { get; set; }
        public bool Isactive { get; set; }

        public DateTime Createddate { get; set; }

        public string? Createdby { get; set; }

        public DateTime? Updateddate { get; set; }

        public string? Updatedby { get; set; }

        public bool Isdeleted { get; set; }
        public int TotalRowNo { get; set; }
    }
}
