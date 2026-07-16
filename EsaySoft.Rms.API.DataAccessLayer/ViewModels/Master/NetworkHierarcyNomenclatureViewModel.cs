using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class NetworkHierarcyNomenclatureViewModel : BaseModel
    {
        public int Networkhierarchyid { get; set; }
        public Guid Networkhierarchyaltid { get; set; }
        public string? Networkhierarchysyscode { get; set; }
        public string? Networkhierarchyshortdesc { get; set; }
        public string? Networkhierarchylongdesc { get; set; }
        public int? Networkhierarchyparentid { get; set; }
        public string? NetworkHierarchyParentName { get; set; }
        public int? Serviceid { get; set; }
        public string? Networkhierarchytype { get; set; }
        public int? Networkhierarchylookupid { get; set; }              
        public int TotalRowNo { get; set; }
        
    }
}
