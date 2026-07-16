using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class NetworkHierarchynomenclature : BaseEntity
    {
        public int Networkhierarchyid { get; set; }

        public Guid Networkhierarchyaltid { get; set; }

        public string? Networkhierarchysyscode { get; set; }

        public string? Networkhierarchyshortdesc { get; set; }

        public string? Networkhierarchylongdesc { get; set; }

        public int? Networkhierarchyparentid { get; set; }

        public int? Serviceid { get; set; }

        public string? Networkhierarchytype { get; set; }

        public virtual ICollection<NetworkAdminhierarchy> NetworkAdminhierarchies { get; set; } = new List<NetworkAdminhierarchy>();

        public virtual Service? Service { get; set; }

        public int? Networkhierarchylookupid { get; set; }
    }

}
