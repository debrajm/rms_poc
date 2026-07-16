using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class AdminHierarchyViewModel : BaseModel
    {
        public int Adminhierarchyid { get; set; }
        public Guid Adminhierarchyaltid { get; set; }
        public string? Adminhierarchysyscode { get; set; }
        public string? Adminhierarchyshortdesc { get; set; }
        public string? Adminhierarchylongdesc { get; set; }
        public int? Adminhierarchyparentid { get; set; }
        public int? Adminhierarchyorderno { get; set; }
        public int? Hierarchynomenclatureid { get; set; }
        public int? childhierarchynomenclatureid { get; set; }
        public string childadminhierarchylongdesc { get; set; } = string.Empty;
        public int? Serviceid { get; set; }
        public string? Adminhierarchyaddress { get; set; }
        public string? Adminhierarchyphoneno { get; set; }
        public string? AdminhierarchyEmail { get; set; }
        public int? Hierarchynomenclaturelookupid { get; set; }
        public string Hierarchynomenclaturesyscode { get; set; } = string.Empty;
        public string Hierarchynomenclatureshortdesc { get; set; } = string.Empty;
        public string Hierarchynomenclaturelongdesc { get; set; } = string.Empty;
        public List<AdminHierarchyViewModel>? adminHierarchyChilds { get; set; }
        public List<AdminHierarchyContactsViewModel>? adminHierarchyContactsVM { get; set; }
    }


    public class LowestNodeParentsViewModel
    {
        public int LowestNodeId { get; set; }
        public int? Hierarchynomenclatureid { get; set; }
        public string? LowestNodeSysCode { get; set; }
        public int[] ParentNodeIds { get; set; } = Array.Empty<int>();
    }
}
