using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Security
{
    public class UserWiseAdminHierarchy : BaseEntityModel
    {
        public long UserWiseAdminHierarchyId { get; set; }

        public int UserId { get; set; }

        public int AdminHierarchyId { get; set; }

        public DateTime EffectiveFrom { get; set; }

        public DateTime? EffectiveTo { get; set; }

        public Adminhierarchy? Adminhierarchy { get; set; }
        public LoginUser? User { get; set; }
    }
}
