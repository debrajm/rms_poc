namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class AdminHierarchyUserViewModel 
    {
        public int Adminhierarchyid { get; set; }
        public string? Adminhierarchysyscode { get; set; }
        public string? Adminhierarchyshortdesc { get; set; }
        public int? Adminhierarchyparentid { get; set; }
        public int? Adminhierarchyorderno { get; set; }
        public int? Hierarchynomenclatureid { get; set; }
        public int? HierarchynomenclaturLookupid { get; set; }
        public string Hierarchynomenclaturesyscode { get; set; } = string.Empty;
        public string Hierarchynomenclatureshortdesc { get; set; } = string.Empty;
        public List<AdminHierarchyUserViewModel>? AdminHierarchyChilds { get; set; }
    }
}
