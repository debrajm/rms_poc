using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
     public class NetworkAdminhierarchy : BaseEntity
    {
        public int NetworkAdminhierarchyid { get; set; }

        public Guid NetworkAdminhierarchyaltid { get; set; }

        public string? NetworkAdminhierarchysyscode { get; set; }

        public string? NetworkAdminhierarchyshortdesc { get; set; }

        public string? NetworkAdminhierarchylongdesc { get; set; }

        public int? NetworkAdminhierarchyparentid { get; set; }

        public int? NetworkAdminhierarchyorderno { get; set; }

        public int? NetworkHierarchyid { get; set; }

        public int? Serviceid { get; set; }

        public string? NetworkAdminhierarchyremark { get; set; }   
        
        public virtual NetworkHierarchynomenclature? NetworkHierarchynomenclature { get; set; }

        public virtual Service? Service { get; set; }
        public virtual ICollection<Consumer>? Consumers { get; set; }


    }
}
