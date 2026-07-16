namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class DivisionViewModel
    {
        public int Divisionid { get; set; }
        public Guid? Divisionaltid { get; set; }
        public string? Divisionsyscode { get; set; }
        public string? Divisionshortdesc { get; set; }
        public string? Divisionlongdesc { get; set; }
        public bool Isactive { get; set; }
        public DateTime Createddate { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Updateddate { get; set; }
        public string? Updatedby { get; set; }
        public bool Isdeleted { get; set; }
        public int? Serviceid { get; set; }
    }
}
