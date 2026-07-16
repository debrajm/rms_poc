namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class SubDivisionViewModel
    {
        public int Subdivisionid { get; set; }
        public Guid? Subdivisionaltid { get; set; }
        public string? Subdivisionsyscode { get; set; }
        public string? Subdivisionshortdesc { get; set; }
        public string? Subdivisionlongdesc { get; set; }
        public int? Divisionid { get; set; }
        public bool Isactive { get; set; }
        public DateTime Createddate { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Updateddate { get; set; }
        public string? Updatedby { get; set; }
        public bool Isdeleted { get; set; }
        public int? Serviceid { get; set; }
    }
}
