namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class NetworkAdminhierarchyViewModel
    {
        public int NetworkAdminhierarchyid { get; set; }

        public Guid NetworkAdminhierarchyaltid { get; set; }

        public string? NetworkAdminhierarchysyscode { get; set; }

        public string? NetworkAdminhierarchyshortdesc { get; set; }

        public string? NetworkAdminhierarchylongdesc { get; set; }

        public int? NetworkAdminhierarchyparentid { get; set; }

        public int? NetworkAdminhierarchyorderno { get; set; }

        public int? NetworkHierarchyid { get; set; }
        public int? NetworkHierarchyChildId { get; set; }
        public string? NetworkHierarchyChildlongdesc { get; set; }
        public int? Serviceid { get; set; }

        public string? NetworkAdminhierarchyremark { get; set; }

        public int? NetworkHierarchylookupid { get; set; }
        public string? NetworkHierarchysyscode { get; set; }
        public string? NetworkHierarchyshortdesc { get; set; }
        public string? NetworkHierarchylongdesc { get; set; }

        public bool Isactive { get; set; }
        public bool Isdeleted { get; set; }
        public DateTime Createddate { get; set; }
        public DateTime? Updateddate { get; set; }
        public string? Createdby { get; set; }
        public string? Updatedby { get; set; }
        public int TotalRowNo { get; set; }

        public List<NetworkAdminhierarchyViewModel>? networkHierarchyChilds { get; set; }
        public List<NetworkAdminhierarchyViewModel>? networkHierarchyParentIds { get; set; }
        public int? ChildHierarchyNomenclatureId { get; set; }
        public string? ChildNetworkHierarchyLongDesc { get; set; }
    }
}
